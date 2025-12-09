# Books Management API

API RESTful para gestión de libros y autores con autenticación JWT, integración con servicios externos (REST y SOAP), y dockerización.

## 📋 Características

- ✅ Autenticación y autorización JWT
- ✅ CRUD completo de libros y autores
- ✅ Validación de ISBN mediante servicio SOAP
- ✅ Obtención automática de portadas de libros desde Open Library API
- ✅ Normalización automática de textos (mayúsculas, sin números, sin tildes)
- ✅ Carga masiva de libros mediante archivo CSV
- ✅ Paginación y búsqueda en listados
- ✅ Eliminación en cascada (Author → Books)
- ✅ Documentación Swagger/OpenAPI
- ✅ Manejo centralizado de excepciones
- ✅ Pruebas unitarias
- ✅ Dockerizado (Linux, Mac, Windows 11)

## 🛠️ Stack Tecnológico

- **Framework**: ASP.NET Core 8.0
- **Base de datos**: Entity Framework Core con SQLite In-Memory
- **Autenticación**: JWT Bearer
- **Documentación**: Swagger/Swashbuckle
- **Tests**: xUnit, Moq
- **Otros**: CsvHelper, System.ServiceModel (SOAP)

## 📁 Estructura del Proyecto

```
BooksManagementApi/
├── Controllers/          # Controladores API
│   ├── AuthController.cs
│   ├── AuthorsController.cs
│   └── BooksController.cs
├── Data/                 # DbContext y configuración de BD
│   └── ApplicationDbContext.cs
├── DTOs/                 # Data Transfer Objects
│   ├── AuthorDtos.cs
│   ├── BookDtos.cs
│   └── CommonDtos.cs
├── Middleware/           # Middleware personalizado
│   └── ExceptionHandlingMiddleware.cs
├── Models/               # Modelos de dominio
│   ├── Author.cs
│   ├── Book.cs
│   └── User.cs
├── Repositories/         # Capa de acceso a datos
│   ├── IAuthorRepository.cs
│   ├── AuthorRepository.cs
│   ├── IBookRepository.cs
│   └── BookRepository.cs
├── Services/             # Lógica de negocio
│   ├── IAuthService.cs
│   ├── AuthService.cs
│   ├── IAuthorService.cs
│   ├── AuthorService.cs
│   ├── IBookService.cs
│   ├── BookService.cs
│   ├── IOpenLibraryService.cs
│   ├── OpenLibraryService.cs
│   ├── IIsbnValidationService.cs
│   ├── IsbnValidationService.cs
│   ├── IStringNormalizationService.cs
│   └── StringNormalizationService.cs
├── Program.cs            # Punto de entrada
├── appsettings.json      # Configuración
└── Dockerfile            # Configuración Docker
```

## 🚀 Inicio Rápido

### Requisitos Previos

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) (opcional)

### Ejecución Local (sin Docker)

1. **Clonar el repositorio**:
   ```bash
   git clone <repository-url>
   cd BooksManagementApi
   ```

2. **Restaurar dependencias**:
   ```bash
   dotnet restore
   ```

3. **Ejecutar la aplicación**:
   ```bash
   dotnet run --project BooksManagementApi/BooksManagementApi.csproj
   ```

4. **Acceder a la API**:
   - Swagger UI: `https://localhost:5001/swagger`
   - API Base URL: `https://localhost:5001`

### Ejecución con Docker

#### 1. Construir la Imagen de Docker

Desde la raíz del proyecto, ejecuta:

```bash
docker build -t books-management-api:latest .
```

Este comando construye la imagen Docker con el nombre `books-management-api:latest`.

#### 2. Ejecutar el Contenedor de Docker

##### En Linux (Docker nativo)

```bash
docker run -d -p 8080:8080 --name books-api books-management-api:latest
```

##### En Mac (Docker Desktop)

```bash
docker run -d -p 8080:8080 --name books-api books-management-api:latest
```

##### En Windows 11 (Docker Desktop)

**Requisito previo**: Asegúrate de que Docker Desktop esté instalado y configurado para contenedores Linux.

En PowerShell o CMD:

```powershell
docker run -d -p 8080:8080 --name books-api books-management-api:latest
```

#### Acceder a la API

Una vez que el contenedor esté en ejecución:

- **Swagger UI**: `http://localhost:8080/swagger`
- **API Base URL**: `http://localhost:8080`

#### Comandos Docker Útiles

```bash
# Ver contenedores en ejecución
docker ps

# Ver logs del contenedor
docker logs books-api

# Detener el contenedor
docker stop books-api

# Iniciar el contenedor detenido
docker start books-api

# Eliminar el contenedor
docker rm books-api

# Eliminar la imagen
docker rmi books-management-api:latest
```

## 🔐 Autenticación

La API utiliza JWT (JSON Web Tokens) para autenticación. Todos los endpoints excepto `/auth/login` requieren un token válido.

### Obtener Token

**Endpoint**: `GET /auth/login`

**Parámetros de consulta**:
- `username`: admin
- `password`: admin123

**Ejemplo**:
```bash
curl -X GET "http://localhost:8080/auth/login?username=admin&password=admin123"
```

**Respuesta**:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiration": "2024-01-01T13:00:00Z"
}
```

### Usar Token en Requests

**En Swagger**:
1. Haz clic en el botón "Authorize" (candado)
2. Ingresa: `Bearer <tu-token>`
3. Haz clic en "Authorize"

**En curl**:
```bash
curl -X GET "http://localhost:8080/books" \
  -H "Authorization: Bearer <tu-token>"
```

## 📚 Endpoints de la API

### Autenticación

| Método | Endpoint | Descripción | Autenticación |
|--------|----------|-------------|---------------|
| GET | `/auth/login` | Generar JWT token | No |

### Authors (Autores)

| Método | Endpoint | Descripción | Autenticación |
|--------|----------|-------------|---------------|
| GET | `/authors` | Listar autores (paginado) | Sí |
| GET | `/authors/{id}` | Obtener autor por ID | Sí |
| POST | `/authors` | Crear autor | Sí |
| PATCH | `/authors/{id}` | Actualizar autor | Sí |
| DELETE | `/authors/{id}` | Eliminar autor | Sí |

### Books (Libros)

| Método | Endpoint | Descripción | Autenticación |
|--------|----------|-------------|---------------|
| GET | `/books` | Listar libros (paginado, con filtros) | Sí |
| GET | `/books/{id}` | Obtener libro por ID | Sí |
| GET | `/books/validation/{isbn}` | Validar ISBN | Sí |
| POST | `/books` | Crear libro | Sí |
| PATCH | `/books/{id}` | Actualizar libro | Sí |
| DELETE | `/books/{id}` | Eliminar libro | Sí |
| POST | `/books/masive` | Carga masiva desde CSV | Sí |

## 📖 Ejemplos de Uso

### Crear un Autor

```bash
curl -X POST "http://localhost:8080/authors" \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Gabriel García Márquez",
    "birthDate": "1927-03-06"
  }'
```

### Crear un Libro

```bash
curl -X POST "http://localhost:8080/books" \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{
    "isbn": "9780307474728",
    "title": "Cien Años de Soledad",
    "publicationYear": 1967,
    "authorId": "<author-guid>"
  }'
```

### Listar Libros con Filtros

```bash
curl -X GET "http://localhost:8080/books?pageNumber=1&pageSize=10&title=soledad&authorName=garcia" \
  -H "Authorization: Bearer <token>"
```

### Carga Masiva desde CSV

**Formato del archivo CSV**:

El archivo CSV debe contener las siguientes columnas con encabezados:
- `isbn`: ISBN del libro (10 o 13 dígitos)
- `title`: Título del libro
- `publicationYear`: Año de publicación (número)
- `authorName`: Nombre del autor

**Ejemplo de archivo CSV** (`books_example_valid_isbn.csv`):

```csv
isbn,title,publicationYear,authorName
9780307474728,Cien Años de Soledad,1967,Gabriel García Márquez
9788420412146,El Amor en los Tiempos del Cólera,1985,Gabriel García Márquez
9780062316110,The Alchemist,1988,Paulo Coelho
9780684801223,The Old Man and the Sea,1952,Ernest Hemingway
9780143127741,1984,1949,George Orwell
9780061120084,To Kill a Mockingbird,1960,Harper Lee
9780141187761,One Hundred Years of Solitude,1967,Gabriel García Márquez
9780316769488,The Catcher in the Rye,1951,J.D. Salinger
```

**Request**:
```bash
curl -X POST "http://localhost:8080/books/masive" \
  -H "Authorization: Bearer <token>" \
  -F "file=@books_example_valid_isbn.csv"
```

**Notas importantes**:
- El archivo debe tener extensión `.csv`
- Debe incluir la fila de encabezados
- Si el autor no existe, se creará automáticamente
- Los ISBN inválidos se omitirán (con un warning en los logs)
- Los títulos y nombres de autores se normalizan automáticamente

## 🧪 Ejecutar Pruebas

```bash
# Ejecutar todas las pruebas
dotnet test

# Ejecutar pruebas con detalles
dotnet test --logger "console;verbosity=detailed"

# Ejecutar pruebas con cobertura
dotnet test /p:CollectCoverage=true
```

## 🔧 Configuración

### appsettings.json

```json
{
  "Jwt": {
    "Key": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
    "Issuer": "BooksManagementApi",
    "Audience": "BooksManagementApiUsers"
  }
}
```

## 📝 Notas Importantes

1. **Base de Datos**: La aplicación utiliza SQLite In-Memory, por lo que los datos se pierden al reiniciar la aplicación.

2. **Usuario por Defecto**:
   - Username: `admin`
   - Password: `admin123`

3. **Normalización de Textos**: Los títulos de libros y nombres de autores se normalizan automáticamente:
   - Convertidos a mayúsculas
   - Números eliminados
   - Tildes y caracteres especiales reemplazados
   - Espacios múltiples reemplazados por uno solo

4. **Validación ISBN**: Se integra con un servicio SOAP externo. Si el servicio falla, se utiliza un algoritmo de validación local como fallback.

5. **Portadas de Libros**: Se obtienen automáticamente desde Open Library API al crear un libro.

## 🐛 Troubleshooting

### Error: "Failed to bind to address"
- Asegúrate de que el puerto 8080 no esté en uso
- En Docker, cambia el puerto: `docker run -p 9000:8080 ...`

### Error: "Unauthorized"
- Verifica que el token JWT no haya expirado (1 hora de validez)
- Asegúrate de incluir "Bearer " antes del token

### Docker: "No space left on device"
- Limpia imágenes no usadas: `docker system prune -a`

## 📄 Licencia

Este proyecto fue desarrollado como parte de una prueba técnica.

## 👤 Autor

Desarrollado para Nubelity LLC - Proceso de Reclutamiento
