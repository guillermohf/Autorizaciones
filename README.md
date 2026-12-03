API de Autorizaciones de Servicios de Salud
API REST en .NET 10 para registrar, consultar, modificar e inactivar autorizaciones médicas
y calcular la distribución del monto entre la ARS (70 %) y el afiliado (30 %).
Estructura
```
src/
  Autorizaciones.Domain          Entidades y reglas de negocio (sin dependencias)
  Autorizaciones.Application     CQRS con MediatR, validaciones, DTOs, Mapster
  Autorizaciones.Infrastructure  EF Core + SQL Server, Outbox, caché
  Autorizaciones.Api             Controllers, JWT, middleware, OpenAPI (Scalar)
tests/Autorizaciones.Tests       Pruebas unitarias y de handlers
```
Migraciones
Si hay migraciones, la app las aplica al iniciar; si no, crea el esquema con `EnsureCreated`.
Para generarlas:
```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add Inicial -p src/Autorizaciones.Infrastructure -s src/Autorizaciones.Api -o Persistencia/Migrations
```
Probar la API
Obtener token (usuarios de demo: `admin / Admin123\*` y `lector / Lector123\*`; solo `admin` puede escribir):
Crear una autorización (el header `Idempotency-Key` es obligatorio):

Método	Ruta	Descripción
POST	`/api/autorizaciones`	Crear (201; 200 si es repetición de la misma llave)
GET	`/api/autorizaciones`	Listado paginado con filtros
GET	`/api/autorizaciones/{id}`	Detalle
PUT	`/api/autorizaciones/{id}`	Actualizar
DELETE	`/api/autorizaciones/{id}`	Inactivar (borrado lógico)
GET	`/api/catalogos/{tipo}`	Catálogos
Filtros del listado: `afiliadoId`, `prestadorId`, `contratanteId`, `intermediarioId`, `estado`, `desde`, `hasta`, `pagina`, `tamanoPagina`.
