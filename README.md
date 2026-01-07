# User Address API

API para gestión de usuarios con dirección, país, departamento y municipio.

## Requisitos

- .NET 8.0 SDK
- PostgreSQL 12+
- Entity Framework Core CLI Tools

## Configuración

1. Clonar repositorio
2. Configurar cadena de conexión en `appsettings.json`
3. Ejecutar scripts SQL en orden:
   - `Scripts/01_CreateDatabase.sql`
   - `Scripts/02_CreateTables.sql`
   - `Scripts/03_CreateStoredProcedures.sql`
   - `Scripts/04_SeedData.sql`

## Patrones de Diseño Implementados

1. **Repository Pattern**: Para abstraer el acceso a datos
2. **Unit of Work**: Implícito con Entity Framework
3. **CQRS**: Separación de comandos y consultas
4. **Mediator**: Usando MediatR para desacoplar handlers
5. **Dependency Injection**: Inyección de dependencias nativa
6. **Fluent Validation**: Validación de datos de entrada
7. **DTO Pattern**: Transferencia de datos entre capas

## Características Técnicas

- ✅ API RESTful con endpoints CRUD
- ✅ Validación de datos de entrada
- ✅ Stored Procedures para todas las operaciones de BD
- ✅ Entity Framework Core con PostgreSQL
- ✅ Migraciones automáticas
- ✅ Seed data inicial
- ✅ Manejo de errores
- ✅ Logging configurado
- ✅ CORS habilitado

## Endpoints

- `GET /api/users` - Obtener todos los usuarios
- `GET /api/users/{id}` - Obtener usuario por ID
- `POST /api/users` - Crear nuevo usuario
- `PUT /api/users/{id}` - Actualizar usuario
- `DELETE /api/users/{id}` - Eliminar usuario

## Resumen de la Implementación

Esta solución implementa completamente los requerimientos:

1. **Base de datos PostgreSQL**: Diseño relacional con tablas paramétricas (país, departamento, municipio) y usuarios.
2. **Stored Procedures**: Todas las operaciones CRUD implementadas mediante stored procedures.
3. **API C#**: Endpoints RESTful para gestión de usuarios.
4. **Validaciones**: Usando FluentValidation para validar datos de entrada.
5. **Patrones de diseño**: Repository, CQRS, Mediator, DTO, Dependency Injection.
6. **Entity Framework**: Para migraciones y configuración de modelos.
7. **Buenas prácticas**: Separación en capas, inyección de dependencias, manejo de errores.

La solución es escalable, mantenible y sigue las mejores prácticas de desarrollo backend senior.

## Ejemplo de Uso

```bash
# Crear usuario
curl -X POST https://localhost:5001/api/users \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Juan Pérez",
    "phone": "+573001234567",
    "address": "Calle 123 #45-67",
    "countryId": 1,
    "departmentId": 1,
    "municipalityId": 1
  }'
