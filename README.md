# StudentApi

StudentApi is a .NET 9 Web API for managing students and user authentication with JWT tokens. It uses MySQL via Entity Framework Core, FluentValidation for request validation, and Swagger for API documentation.

## Features

- CRUD operations for student records
- JWT-based authentication and authorization
- Role-based access control (`Admin` role required for create/update/delete student operations)
- Public endpoints for top student and average grade
- EF Core migrations and MySQL support
- Swagger UI for interactive API exploration

## Prerequisites

- .NET 9 SDK
- MySQL 8+ or the included Docker Compose service
- Optional: Docker for running MySQL in a container

## Configuration

The project reads settings from `appsettings.json`.

### Important configuration values

- `ConnectionStrings:DefaultConnection` - MySQL connection string
- `JwtSettings:SecretKey` - JWT signing secret (must be strong and kept private)
- `JwtSettings:Issuer` and `JwtSettings:Audience` - JWT issuer/audience values

### Example `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=test_db;User=test;Password=password"
  },
  "JwtSettings": {
    "SecretKey": "my-super-secret-key-that-is-long-enough-32chars",
    "Issuer": "StudentApi",
    "Audience": "StudentApi",
    "ExpirationHours": 24
  }
}
```

## Running Locally

### Option 1: Local MySQL

1. Ensure MySQL is running and accessible
2. Update `appsettings.json` or `appsettings.Development.json` with your database connection string
3. Run the API:

```bash
dotnet restore
dotnet build
dotnet run
```

### Option 2: Docker Compose

If you want to use the provided MySQL service, create a `.env` file with the following values and start Docker Compose:

```env
DB_USERNAME=test
DB_PASSWORD=password
DB_DATABASE=test_db
DB_ROOT_PASSWORD=rootpassword
```

Then run:

```bash
docker compose up -d
```

After the database is available, run the API normally.

## Database Migrations

This project uses EF Core migrations located in the `Migrations/` folder.

To apply migrations:

```bash
dotnet ef database update
```

To add a migration:

```bash
dotnet ef migrations add <MigrationName>
```

## API Endpoints

### Authentication

- `POST /api/auth/register` - register a new user
- `POST /api/auth/login` - authenticate and receive a JWT token
- `GET /api/auth/me` - get current authenticated user profile

### Students

- `GET /api/students` - list all students (requires authentication)
- `GET /api/students/{id}` - get a student by ID (requires authentication)
- `POST /api/students` - create a new student (requires `Admin` role)
- `PUT /api/students/{id}` - update a student (requires `Admin` role)
- `DELETE /api/students/{id}` - delete a student (requires `Admin` role)
- `GET /api/students/top` - get the top student (public)
- `GET /api/students/average` - get the average grade (public)

## Authentication

For authorized endpoints, include the JWT token in the `Authorization` header:

```http
Authorization: Bearer <token>
```

### Example login request

```json
POST /api/auth/login
{
  "username": "user",
  "password": "password"
}
```

### Example protected request

```http
GET /api/students
Authorization: Bearer eyJhbGciOi..."
```

## Swagger

Swagger is enabled in the Development environment. Once the app is running, open:

```
https://localhost:5001/swagger
```

## Project Structure

- `Program.cs` - application startup and service registration
- `Domains/Student` - student models, controllers, services, validators
- `Domains/User` - authentication models, controllers, services
- `Data/AppDbContext.cs` - EF Core database context
- `Middlewares/ExceptionMiddleware.cs` - global exception handling
- `Migrations/` - Entity Framework migration history

## Notes

- `Student` CRUD operations are protected by JWT and role-based authorization
- Public endpoints are available for retrieving the top student and average grade
- Use strong `JwtSettings:SecretKey` values in production

---

Enjoy building with StudentApi!
