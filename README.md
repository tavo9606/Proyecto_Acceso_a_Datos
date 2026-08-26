# Library Management API

API RESTful para la gestión de un sistema de biblioteca, construida con **.NET 8**, **arquitectura Onion**, **patrón Repository**, **Entity Framework Core** y **PostgreSQL**.

Permite gestionar libros e inventario, usuarios con perfiles (administrador y lector), préstamos y devoluciones, reservas, multas por retraso y reportes, con autenticación **JWT** y autorización por roles.

## Tabla de contenido

- [Arquitectura](#arquitectura)
- [Tecnologías](#tecnologías)
- [Puesta en marcha](#puesta-en-marcha)
- [Configuración](#configuración)
- [Credenciales iniciales](#credenciales-iniciales)
- [Endpoints](#endpoints)
- [Reglas de negocio](#reglas-de-negocio)
- [Pruebas con Postman](#pruebas-con-postman)

## Arquitectura

El proyecto implementa arquitectura Onion con cuatro capas; las dependencias siempre apuntan hacia el centro:

```
src/
├── LibraryManagement.Domain           # Núcleo: entidades, enums, excepciones, contratos (interfaces)
├── LibraryManagement.Application      # Casos de uso: servicios, DTOs, reglas de negocio
├── LibraryManagement.Infrastructure   # EF Core + PostgreSQL, repositorios, seguridad, seed
└── LibraryManagement.API              # Controladores REST, JWT, Swagger, middleware de errores
```

El detalle de las decisiones de diseño, el diagrama de arquitectura y el diagrama entidad-relación están en [`docs/DECISIONES-DE-DISENO.md`](docs/DECISIONES-DE-DISENO.md).

## Tecnologías

- .NET 8 (ASP.NET Core Web API)
- Entity Framework Core 8 + Npgsql (PostgreSQL)
- Autenticación JWT (`Microsoft.AspNetCore.Authentication.JwtBearer`)
- BCrypt para hash de contraseñas (`BCrypt.Net-Next`)
- Swagger / OpenAPI (`Swashbuckle.AspNetCore`)

## Puesta en marcha

### 1. Requisitos

- [SDK de .NET 8](https://dotnet.microsoft.com/download/dotnet/8.0)
- PostgreSQL 14+ (o Docker)

### 2. Base de datos

Con Docker (recomendado):

```bash
docker compose up -d
```

O bien cree manualmente una base `library_db` en su PostgreSQL local y ajuste la cadena de conexión en `src/LibraryManagement.API/appsettings.json`.

### 3. Ejecutar la API

```bash
dotnet restore
dotnet run --project src/LibraryManagement.API
```

Al iniciar, la API **aplica las migraciones automáticamente** y carga datos de ejemplo (un administrador y un catálogo inicial). Este comportamiento se controla con `Database:ApplyMigrationsOnStartup`.

Swagger queda disponible en: `http://localhost:5000/swagger` (o el puerto que indique la consola).

### Migraciones manuales (opcional)

```bash
dotnet tool install --global dotnet-ef
dotnet ef database update --project src/LibraryManagement.Infrastructure --startup-project src/LibraryManagement.API
```

## Configuración

Sección relevante de `appsettings.json`:

| Clave | Descripción |
|---|---|
| `ConnectionStrings:DefaultConnection` | Cadena de conexión de PostgreSQL |
| `Jwt:Key` | Clave de firma del token (mínimo 32 caracteres; cámbiela en producción) |
| `Jwt:ExpirationMinutes` | Vigencia del token |
| `LibrarySettings:LoanPeriodDays` | Días de duración del préstamo (14) |
| `LibrarySettings:MaxActiveLoansPerUser` | Máximo de préstamos activos por usuario (3) |
| `LibrarySettings:ReservationPeriodDays` | Vigencia de una reserva (3) |
| `LibrarySettings:FineDailyRate` | Tarifa de multa por día de retraso (1000) |
| `Seed:AdminEmail` / `Seed:AdminPassword` | Credenciales del administrador inicial |

## Credenciales iniciales

| Rol | Correo | Contraseña |
|---|---|---|
| Administrador | `admin@biblioteca.com` | `Admin123*` |

Los lectores pueden autorregistrarse en `POST /api/auth/register`.

## Endpoints

Autenticación: enviar el token en el encabezado `Authorization: Bearer {token}`.

| Método | Ruta | Acceso | Descripción |
|---|---|---|---|
| POST | `/api/auth/register` | Público | Registro de lector |
| POST | `/api/auth/login` | Público | Inicio de sesión (devuelve JWT) |
| GET | `/api/books` | Público | Búsqueda paginada (título, autor, género, ISBN, disponibilidad) |
| GET | `/api/books/{id}` | Público | Detalle de un libro |
| POST | `/api/books` | Admin | Crear libro |
| PUT | `/api/books/{id}` | Admin | Actualizar libro |
| DELETE | `/api/books/{id}` | Admin | Eliminar libro (sin préstamos activos) |
| PATCH | `/api/books/{id}/inventory` | Admin | Ajustar ejemplares totales |
| GET | `/api/users` | Admin | Listar usuarios |
| GET | `/api/users/{id}` | Autenticado | Perfil propio (Admin: cualquiera) |
| POST | `/api/users` | Admin | Crear usuario con rol |
| PUT | `/api/users/{id}` | Admin | Actualizar usuario |
| DELETE | `/api/users/{id}` | Admin | Desactivar usuario (borrado lógico) |
| POST | `/api/loans` | Autenticado | Registrar préstamo |
| POST | `/api/loans/{id}/return` | Autenticado | Registrar devolución (genera multa si hay retraso) |
| GET | `/api/loans` | Autenticado | Admin: todos (filtro `?status=`); lector: propios |
| GET | `/api/loans/{id}` | Autenticado | Detalle de un préstamo |
| POST | `/api/reservations` | Autenticado | Crear reserva (solo libros sin ejemplares) |
| POST | `/api/reservations/{id}/cancel` | Autenticado | Cancelar reserva |
| GET | `/api/reservations` | Autenticado | Admin: todas; lector: propias |
| GET | `/api/fines` | Autenticado | Admin: todas; lector: propias |
| POST | `/api/fines/{id}/pay` | Autenticado | Pagar multa |
| GET | `/api/reports/most-borrowed-by-genre` | Autenticado | Libro más prestado por género |

## Reglas de negocio

- Un préstamo dura **14 días** (configurable). Cada usuario puede tener hasta **3 préstamos activos** y no puede repetir el mismo libro.
- Al prestar se descuenta un ejemplar disponible; al devolver se repone.
- La devolución tardía genera una **multa** = días de retraso (o fracción) × tarifa diaria. Con multas pendientes no se permiten nuevos préstamos.
- Las **reservas** solo se crean para libros sin ejemplares disponibles y vencen a los 3 días. Cuando el libro se libera, el ejemplar queda protegido para el primero en la cola de reservas; al prestárselo, la reserva se marca como cumplida.
- Los usuarios se **desactivan** en lugar de eliminarse, para conservar el historial de préstamos y multas.

## Pruebas con Postman

Importe la colección [`postman/LibraryManagement.postman_collection.json`](postman/LibraryManagement.postman_collection.json). Las peticiones de login guardan el token automáticamente en las variables de la colección, de modo que el resto de peticiones ya quedan autenticadas.
