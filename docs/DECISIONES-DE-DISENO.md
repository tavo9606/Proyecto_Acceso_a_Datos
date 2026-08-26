# Decisiones de diseño

Este documento resume las decisiones de arquitectura y de modelado tomadas en el desarrollo de la Library Management API.

## 1. Arquitectura Onion

La solución se organiza en cuatro proyectos donde **las dependencias siempre apuntan hacia el centro** (el dominio). El dominio no conoce a EF Core, a PostgreSQL ni a ASP.NET Core; son las capas externas las que dependen de las abstracciones definidas en el núcleo.

```mermaid
flowchart TB
    subgraph API["LibraryManagement.API (capa externa)"]
        C[Controladores REST]
        MW[Middleware de errores]
        JWT[JWT / Swagger]
    end
    subgraph INF["LibraryManagement.Infrastructure"]
        DB[(PostgreSQL)]
        CTX[LibraryDbContext - EF Core]
        REPO[Repositorios + UnitOfWork]
        SEC[BCrypt PasswordHasher]
    end
    subgraph APP["LibraryManagement.Application"]
        SVC[Servicios de casos de uso]
        DTO[DTOs y validaciones]
    end
    subgraph DOM["LibraryManagement.Domain (núcleo)"]
        ENT[Entidades y Enums]
        INT[Interfaces IRepository / IUnitOfWork]
        EXC[Excepciones de negocio]
    end

    C --> SVC
    SVC --> INT
    SVC --> ENT
    REPO -. implementa .-> INT
    CTX --> DB
    REPO --> CTX
    MW --> EXC
```

Beneficios buscados: independencia de la infraestructura (se podría cambiar PostgreSQL por otro motor tocando solo Infrastructure), capa de negocio fácil de probar con dobles de los repositorios, y separación clara de responsabilidades (SOLID).

- **Domain**: entidades (`Book`, `User`, `Loan`, `Reservation`, `Fine`), enums de estado, excepciones de negocio y los contratos `IRepository<T>`, repositorios específicos e `IUnitOfWork`. No tiene dependencias externas.
- **Application**: servicios que implementan los casos de uso (préstamos, reservas, multas, reportes, autenticación), DTOs con validaciones de entrada y el mapeo entidad→DTO. Depende solo de Domain.
- **Infrastructure**: implementación del acceso a datos con EF Core + Npgsql (DbContext, configuraciones, repositorios, Unit of Work), hash de contraseñas con BCrypt y datos semilla. Depende de Application y Domain.
- **API**: controladores delgados que delegan en los servicios, autenticación JWT, autorización por roles, Swagger y el middleware global de manejo de errores. Compone todas las capas mediante inyección de dependencias.

## 2. Patrón Repository + Unit of Work

- `IRepository<T>` define las operaciones genéricas (obtener, buscar, agregar, actualizar, eliminar); cada repositorio específico (`IBookRepository`, `ILoanRepository`, …) agrega consultas propias del agregado (búsqueda paginada de libros, conteo de préstamos activos, cola de reservas, etc.).
- `IUnitOfWork` agrupa los repositorios y expone `SaveChangesAsync`, de manera que un caso de uso que toca varias entidades (p. ej. crear préstamo = insertar préstamo + descontar inventario + cumplir reserva) se confirma como **una sola transacción**.
- Los servicios de la capa Application nunca ven el `DbContext`: solo interfaces del dominio. Esto respeta la inversión de dependencias (la "D" de SOLID).

## 3. Modelo de datos

```mermaid
erDiagram
    USERS {
        int Id PK
        string FullName
        string Email UK "único, credencial de acceso"
        string PasswordHash "BCrypt"
        string Role "Admin | Reader"
        bool IsActive "borrado lógico"
        timestamptz CreatedAt
        timestamptz UpdatedAt
    }
    BOOKS {
        int Id PK
        string Title
        string Author
        string Isbn UK "único"
        string Genre
        int PublicationYear
        string Description
        int TotalCopies
        int AvailableCopies
        timestamptz CreatedAt
        timestamptz UpdatedAt
    }
    LOANS {
        int Id PK
        int BookId FK
        int UserId FK
        timestamptz LoanDate
        timestamptz DueDate
        timestamptz ReturnDate "null mientras activo"
        string Status "Active | Returned | Overdue"
    }
    RESERVATIONS {
        int Id PK
        int BookId FK
        int UserId FK
        timestamptz ReservationDate
        timestamptz ExpirationDate
        string Status "Active | Fulfilled | Cancelled | Expired"
    }
    FINES {
        int Id PK
        int LoanId FK "único: 1 multa por préstamo"
        int UserId FK
        decimal Amount
        int OverdueDays
        string Status "Pending | Paid"
        timestamptz PaidAt
    }

    USERS ||--o{ LOANS : "toma"
    BOOKS ||--o{ LOANS : "se presta en"
    USERS ||--o{ RESERVATIONS : "crea"
    BOOKS ||--o{ RESERVATIONS : "es reservado en"
    USERS ||--o{ FINES : "debe"
    LOANS |o--|| FINES : "genera (0..1)"
```

Decisiones de modelado:

- **Inventario en el libro** (`TotalCopies` / `AvailableCopies`): evita una tabla de ejemplares físicos, suficiente para el alcance del reto, y hace atómica la regla "hay disponibilidad".
- **Enums persistidos como texto** (`Role`, `Status`): legibilidad directa en la base de datos y en las respuestas JSON, sin costo relevante para estos volúmenes.
- **Multa 1:1 con el préstamo** (índice único sobre `LoanId`): una devolución tardía genera exactamente una multa; la multa conoce también al usuario para consultarla sin joins profundos.
- **Borrado lógico de usuarios** (`IsActive`) y `DeleteBehavior.Restrict` en préstamos: nunca se pierde el historial.
- **Índices**: únicos en `Email` e `Isbn`; compuestos en (`UserId`,`Status`) y (`BookId`,`Status`) para las consultas frecuentes de préstamos/reservas activos.
- **Fechas en UTC** (`timestamp with time zone`), comportamiento por defecto de Npgsql.

## 4. Reglas de negocio principales

- Préstamo: requiere ejemplares disponibles, usuario activo, sin multas pendientes, menos de 3 préstamos activos y no tener ya ese libro. Duración de 14 días. Todo es configurable en `LibrarySettings`.
- Devolución: repone el ejemplar; si `ahora > DueDate`, se crea una multa por `techo(días de retraso) × tarifa diaria` (cualquier fracción de día cuenta como día completo).
- Reservas: solo para libros sin ejemplares, vigencia de 3 días, una reserva activa por usuario y libro. Cuando se libera un ejemplar, la cola de reservas tiene prioridad: solo el usuario con la reserva activa más antigua puede llevarse ese ejemplar, y al hacerlo la reserva pasa a `Fulfilled`.
- Reporte "libro más prestado por categoría": agrupa los préstamos históricos por libro (GROUP BY en SQL) y elige el máximo por género.

## 5. Seguridad (bonus)

- **Autenticación** con correo y contraseña; las contraseñas se almacenan con **BCrypt** (sal incluida, resistente a fuerza bruta).
- **JWT** firmado con clave simétrica (HMAC-SHA256) con claims de identidad y rol, expiración configurable y validación completa (emisor, audiencia, firma, vigencia).
- **Autorización por roles**: los endpoints de administración (`/api/users`, escritura de `/api/books`) exigen el rol `Admin` mediante `[Authorize(Roles = "Admin")]`; los recursos personales (préstamos, reservas, multas, perfil) validan además que el lector solo acceda a lo suyo.
- En el login no se revela si el correo existe (mensaje genérico de credenciales inválidas).

## 6. Manejo de errores

Un middleware global captura las excepciones de negocio y las convierte en respuestas `ProblemDetails` (RFC 7807) con el código HTTP correcto:

| Excepción | HTTP |
|---|---|
| `NotFoundException` | 404 |
| `ConflictException` (ISBN o correo duplicado) | 409 |
| `BusinessRuleException` (reglas de negocio) | 400 |
| Cualquier otra | 500 (sin filtrar detalles internos) |

Las validaciones de entrada usan Data Annotations y devuelven 400 automáticamente gracias a `[ApiController]`.

## 7. Otras decisiones

- **Mapeo manual** entidad→DTO en lugar de AutoMapper: menos dependencias y mapeos explícitos y verificables para un modelo pequeño.
- **Migraciones de EF Core** incluidas en el repositorio y aplicadas automáticamente al arrancar (configurable), para que el proyecto funcione con un solo comando.
- **Datos semilla idempotentes**: administrador inicial y catálogo de ejemplo, pensados para facilitar la demo y las pruebas.
- **Swagger** documenta todos los endpoints (con los comentarios XML de los controladores) e incluye el esquema Bearer para probar la API autenticada desde el navegador.
