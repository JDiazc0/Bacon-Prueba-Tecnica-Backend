# Prueba Técnica Backend - Bacon Games

Backend para el registro, autenticación y gestión de inventario de pokémon de un usuario.

Se desarrolló una API REST con las siguientes funcionalidades:

- Registro de usuario
- Login de usuario que devuelve un token de autenticación
- Añadir un pokémon al usuario (ruta protegida)
- Obtener el inventario de pokémon del usuario (ruta protegida)
- Logout del usuario

## Decisiones Técnicas

### Tecnologías y Paquetes Utilizados

**Backend (.NET 8.0 ASP.NET Web Core API)**

- **AspNetCore.Identity.MongoDbCore**: Gestión de identidad con MongoDB
- **MongoDB.Bson**: Manejo del formato BSON (Binary JSON)
- **MongoDB.Driver**: Conexión y operaciones con MongoDB
- **Microsoft.AspNetCore.Authentication.JwtBearer**: Validación de JWT
- **BCrypt.Net.Next**: Hash de contraseñas
- **DotNetEnv**: Manejo de variables de entorno

**Testing (xUnit)**

- **Microsoft.AspNetCore.Mvc.Testing**: Manejo de ciclo de vida e inyección de dependencias
- **Moq**: Simulación de comportamientos de dependencias reales

**Base de datos**

- **MongoDB**: Base de datos NoSQL para almacenar datos en formato flexible y escalable

**API Externa**

- **PokeAPI**: API pública que proporciona información detallada sobre Pokémon (https://pokeapi.co/)

## Arquitectura de Separación por Capas

Se utilizó esta arquitectura por su facilidad de mantenimiento, escalabilidad para agregar nuevos módulos, aislamiento de lógica para pruebas y cumplimiento de principios SOLID.

### Capas implementadas:

**Controllers**

- Encargados de recibir peticiones HTTP, validar entradas y manejar el contexto
  - `UserController`
  - `PokemonController`

**Services**

- Contienen la lógica de negocio y manejan las operaciones entre controladores y repositorios
  - `UserService`
  - `PokemonService`

**Repositories e Interfaces**

- Abstracción para acceder a datos en la base de datos (MongoDB)
  - `IUserRepository`
  - `IPokemonRepository`
  - `UserRepository`
  - `PokemonRepository`

**DTOs (Data Transfer Objects)**

- Definen contratos claros entre capas evitando acoplamientos internos y simplificando la interacción
  - `InventoryResponse`
  - `LoginResponse`
  - `PokemonResponse`
  - `RegisterResponse`
  - `ServiceResult`
  - `AddPokemonRequest`
  - `LoginRequest`
  - `RegisterRequest`

**Models**

- Definen la estructura de los datos y la lógica de negocio
  - `User`
  - `Pokemon`

## Justificación de Decisiones Técnicas

- **JWT para autenticación**: Se eligió JWT en lugar de cookies/sesiones tradicionales por su funcionamiento stateless que permite la gestión de autorización por medio de tokens, delegando al cliente la gestión del token. Se añade el token a cookies para manejar el logout desde el backend.

- **MongoDB como almacenamiento**: Se prefirió una base NoSQL para mayor flexibilidad y manejo de datos no estructurados como el JSON completo que retorna la PokeAPI.

- **Mocks en pruebas unitarias**: Se escogió Moq para simular las dependencias como los repositorios y respuestas de la PokeAPI, evitando depender de recursos externos.

- **Seguridad**: Se utilizó BCrypt para el hash de contraseñas y almacenar datos sensibles de forma segura.

- **Modularidad**: La estructura modular facilita el mantenimiento y la escalabilidad del proyecto. Cada componente tiene una responsabilidad clara y definida.

- **Separación de responsabilidades**: La lógica de negocio, controladores, repositorios y servicios están separados, lo que mejora la organización del código.

## Pruebas Implementadas

Se cubrieron los siguientes casos de prueba:

- Registro exitoso de usuario
- Registro de usuario con datos inválidos
- Éxito en login y generación de token
- Intentos de login inválidos
- Logout de usuario conectado
- Agregar Pokémon con usuario autenticado
- Intentar agregar Pokémon sin autenticación
- Obtener inventario correctamente
- Obtener inventario sin autenticación

## Cómo utilizar el proyecto

### 1. Clonar el repositorio

```bash
git clone https://github.com/JDiazc0/Bacon-Prueba-Tecnica-Backend.git
```

### 2. Abrir el proyecto

- Abrir Visual Studio
- Navegar a la carpeta `Bacon-Prueba-Tecnica`
- Abrir la solución `Bacon-Prueba-Tecnica.sln`

Esto abrirá tanto el proyecto API como el proyecto de testing.

### 3. Configurar variables de entorno

**IMPORTANTE:** En la carpeta `Bacon-Prueba-Tecnica` debe crear un archivo `.env` basado en el archivo de ejemplo [`.env.example`](/Bacon-Prueba-Tecnica/.env.example)

Variables de entorno requeridas:

```
JWT_KEY=your_super_secret_jwt_key_here_123456789
JWT_ISSUER=your_issuer
JWT_AUDIENCE=your_audience
MONGO_CONNECTION_STRING=mongodb+srv://username:password@cluster.mongodb.net/?retryWrites=true&w=majority&appName=app-name
MONGO_DB_NAME=bd-name
```

## Endpoints disponibles

- **POST** `/api/user/register` - Registro de usuario
- **POST** `/api/user/login` - Login de usuario
- **POST** `/api/user/logout` - Logout de usuario
- **POST** `/api/pokemon/add` - Agregar pokémon (requiere autenticación)
- **GET** `/api/pokemon/inventory` - Obtener inventario (requiere autenticación)
