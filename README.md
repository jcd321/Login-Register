# Login-Register

Sistema de autenticación full-stack con arquitectura limpia (Clean Architecture). Incluye registro e inicio de sesión con JWT, listado paginado de usuarios con búsqueda y filtros, y una interfaz Angular conectada a una API REST.

## Stack

- **Backend:** ASP.NET Core 9 + Entity Framework Core (SQLite)
- **Patrones:** CQRS con MediatR, validación con FluentValidation, AutoMapper
- **Seguridad:** JWT Bearer, hash de contraseñas con salt
- **Frontend:** Angular 21 (standalone components, guards, interceptors)
- **Documentación API:** Swagger / OpenAPI

## Estructura

```
Login-Register/
├── Api/
│   ├── Controllers/       # Endpoints REST (auth, users)
│   ├── Middlewares/       # Manejo global de excepciones
│   ├── Properties/        # Perfiles de ejecución (puerto 5012)
│   └── Program.cs         # Configuración JWT, CORS, Swagger y seed
├── Application/
│   ├── Common/            # Behaviors, interfaces, mappings
│   └── Users/             # Commands (login, register) y queries (paginación)
├── Domain/
│   ├── Common/            # Entidades base y resultados paginados
│   └── Entities/          # Modelo de dominio (User)
├── Infrastructure/
│   ├── Data/              # DbContext, migraciones e interceptores de auditoría
│   ├── Security/          # Generación de tokens JWT
│   └── Services/          # Hash de contraseñas y usuario actual
├── login-register-ui/
│   └── src/app/
│       ├── core/          # Servicios, guards, interceptors y modelos
│       └── features/      # Login, registro, dashboard y panel de usuarios
├── tests.http             # Colección de peticiones para probar la API
└── LoginRegisterSystem.sln
```

## Requisitos

- [.NET SDK 9](https://dotnet.microsoft.com/download) o superior
- [Node.js](https://nodejs.org/) LTS (v18 o superior) y npm
- [Angular CLI](https://angular.dev/tools/cli) (`npm install -g @angular/cli`) — opcional si usas `npx ng`

## Inicio rápido

### 1. Backend (API)

```bash
cd Api
dotnet restore
dotnet run
```

La API arranca en `http://localhost:5012`. Al iniciar, aplica migraciones y crea datos de prueba si la base de datos está vacía.

### 2. Frontend (Angular)

En otra terminal:

```bash
cd login-register-ui
npm install
npm start
```

La aplicación se abre en `http://localhost:4200`.

## URLs locales

| Servicio | URL |
|----------|-----|
| App (UI) | http://localhost:4200 |
| API | http://localhost:5012 |
| Swagger | http://localhost:5012/swagger |
| Registro | `POST http://localhost:5012/api/auth/register` |
| Login | `POST http://localhost:5012/api/auth/login` |
| Usuarios (paginado) | `GET http://localhost:5012/api/users` |

## Usuarios de prueba (seed automático)

| Usuario | Contraseña | Rol | Notas |
|---------|------------|-----|-------|
| `admin` | `Admin123!` | Administrator | Creado al arrancar la API |
| `usuario1` … `usuario20` | `Pass1234!` | User | 20 usuarios para probar paginación y filtros |

Algunos usuarios de prueba se crean como inactivos (`usuario4`, `usuario8`, etc.) para probar filtros de estado.

## API de ejemplo

**Login:**

```bash
curl -X POST http://localhost:5012/api/auth/login \
  -H "Content-Type: application/json" \
  -d "{\"username\":\"admin\",\"password\":\"Admin123!\"}"
```

**Registrar usuario:**

```bash
curl -X POST http://localhost:5012/api/auth/register \
  -H "Content-Type: application/json" \
  -d "{\"username\":\"empleado1\",\"email\":\"empleado1@sistema.com\",\"password\":\"Password123!\",\"fullName\":\"Empleado de Prueba\",\"role\":\"User\"}"
```

**Listar usuarios (requiere token JWT):**

```bash
curl "http://localhost:5012/api/users?pageNumber=1&pageSize=10&searchTerm=usuario&sortBy=username&sortOrder=asc" \
  -H "Authorization: Bearer <tu_token>"
```

También puedes usar el archivo `tests.http` desde VS Code con la extensión REST Client.

## Configuración

Los ajustes de JWT y la cadena de conexión SQLite están en `Api/appsettings.json`:

- **Base de datos:** `LoginRegisterDb.db` (se genera automáticamente en la carpeta `Api/`)
- **JWT Issuer:** `LoginRegisterApi`
- **JWT Audience:** `LoginRegisterClient`
- **Expiración del token:** 120 minutos

Para producción, cambia `JwtSettings:SecretKey` por un valor seguro y no lo subas al repositorio.
