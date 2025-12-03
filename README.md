# Expense Tracker API

A RESTful API for tracking personal expenses with user authentication using JWT tokens.

## Features

- **User Authentication**
  - Sign up as a new user
  - Log in with username/email and password
  - JWT token-based authentication

- **Expense Management**
  - Create new expenses
  - Read/list expenses with filtering options
  - Update existing expenses
  - Delete expenses
  - Each user has their own isolated set of expenses

- **Expense Filtering**
  - Past week
  - Past month
  - Last 3 months
  - Custom date range

- **Expense Categories**
  - Groceries
  - Leisure
  - Electronics
  - Utilities
  - Clothing
  - Health
  - Others

## Technologies Used

- **.NET 9.0** - Framework
- **ASP.NET Core Web API** - API framework
- **Entity Framework Core** - ORM
- **SQLite** - Database
- **JWT (JSON Web Tokens)** - Authentication
- **BCrypt.Net** - Password hashing
- **Swagger/OpenAPI** - API documentation

## Getting Started

### Prerequisites

- .NET 9.0 SDK or later
- Visual Studio Code, Visual Studio, or any other code editor

### Installation

1. Clone the repository
2. Navigate to the project directory:
   ```bash
   cd ExpenseTrackerAPI
   ```

3. Restore dependencies:
   ```bash
   dotnet restore
   ```

4. Apply database migrations:
   ```bash
   dotnet ef database update
   ```

5. Run the application:
   ```bash
   dotnet run
   ```

The API will be available at `https://localhost:5001` (or check the console output for the exact URL).

## API Endpoints

### Authentication

#### Sign Up
```http
POST /api/auth/signup
Content-Type: application/json

{
  "username": "johndoe",
  "email": "john@example.com",
  "password": "SecurePassword123"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "userId": 1,
  "username": "johndoe",
  "email": "john@example.com"
}
```

#### Log In
```http
POST /api/auth/login
Content-Type: application/json

{
  "usernameOrEmail": "johndoe",
  "password": "SecurePassword123"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "userId": 1,
  "username": "johndoe",
  "email": "john@example.com"
}
```

### Expenses

All expense endpoints require authentication. Include the JWT token in the Authorization header:
```
Authorization: Bearer <your-jwt-token>
```

#### Create Expense
```http
POST /api/expenses
Authorization: Bearer <token>
Content-Type: application/json

{
  "description": "Weekly groceries",
  "amount": 125.50,
  "category": "Groceries",
  "date": "2025-12-03T10:00:00Z"
}
```

**Response:**
```json
{
  "id": 1,
  "description": "Weekly groceries",
  "amount": 125.50,
  "category": "Groceries",
  "date": "2025-12-03T10:00:00Z",
  "createdAt": "2025-12-03T10:15:00Z",
  "updatedAt": null
}
```

#### Get All Expenses (with optional filters)
```http
GET /api/expenses
Authorization: Bearer <token>

# Filter by past week
GET /api/expenses?filter=PastWeek

# Filter by past month
GET /api/expenses?filter=PastMonth

# Filter by past 3 months
GET /api/expenses?filter=Past3Months

# Custom date range
GET /api/expenses?filter=Custom&startDate=2025-01-01&endDate=2025-12-31
```

#### Get Single Expense
```http
GET /api/expenses/{id}
Authorization: Bearer <token>
```

#### Update Expense
```http
PUT /api/expenses/{id}
Authorization: Bearer <token>
Content-Type: application/json

{
  "description": "Updated description",
  "amount": 150.00,
  "category": "Electronics",
  "date": "2025-12-03T10:00:00Z"
}
```

Note: All fields are optional in the update request. Only include fields you want to update.

#### Delete Expense
```http
DELETE /api/expenses/{id}
Authorization: Bearer <token>
```

## Configuration

### appsettings.json

You can modify the following settings:

- **ConnectionStrings:DefaultConnection** - Database connection string
- **JwtSettings:SecretKey** - JWT secret key (change this in production!)
- **JwtSettings:Issuer** - JWT issuer
- **JwtSettings:Audience** - JWT audience
- **JwtSettings:ExpirationHours** - Token expiration time in hours

**⚠️ Important for Production:**
- Change the JWT SecretKey to a secure, randomly generated string
- Use a proper database (SQL Server, PostgreSQL, etc.)
- Enable HTTPS
- Configure CORS appropriately
- Set up proper logging

## Database

The application uses SQLite by default for cross-platform compatibility. The database file (`ExpenseTracker.db`) will be created in the project root directory.

### Migrations

To create a new migration after modifying models:
```bash
dotnet ef migrations add MigrationName
```

To apply migrations:
```bash
dotnet ef database update
```

To remove the last migration:
```bash
dotnet ef migrations remove
```

## API Documentation

When running in Development mode, Swagger UI is available at:
```
https://localhost:5001/swagger
```

This provides an interactive interface to test all API endpoints.

## Security

- Passwords are hashed using BCrypt before storage
- JWT tokens are used for stateless authentication
- User data is isolated - users can only access their own expenses
- All expense endpoints require authentication
- Database includes unique constraints on username and email

## Project Structure

```
ExpenseTrackerAPI/
├── Controllers/
│   ├── AuthController.cs       # Authentication endpoints
│   └── ExpensesController.cs   # Expense CRUD endpoints
├── Data/
│   └── ApplicationDbContext.cs # EF Core database context
├── DTOs/
│   ├── AuthDTOs.cs            # Authentication data transfer objects
│   └── ExpenseDTOs.cs         # Expense data transfer objects
├── Models/
│   ├── User.cs                # User entity
│   ├── Expense.cs             # Expense entity
│   └── ExpenseCategory.cs     # Expense category enum
├── Services/
│   └── AuthService.cs         # JWT token and password handling
├── Migrations/                # EF Core migrations
├── appsettings.json          # Configuration
└── Program.cs                # Application entry point
```

## Testing with cURL

### Sign Up
```bash
curl -X POST https://localhost:5001/api/auth/signup \
  -H "Content-Type: application/json" \
  -d '{"username":"testuser","email":"test@example.com","password":"Test123456"}' \
  -k
```

### Log In
```bash
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"usernameOrEmail":"testuser","password":"Test123456"}' \
  -k
```

### Create Expense
```bash
curl -X POST https://localhost:5001/api/expenses \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -H "Content-Type: application/json" \
  -d '{"description":"Coffee","amount":4.50,"category":"Leisure","date":"2025-12-03T10:00:00Z"}' \
  -k
```

### Get All Expenses
```bash
curl -X GET https://localhost:5001/api/expenses \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -k
```

## License

This project is for educational purposes.

## Contributing

Feel free to submit issues and enhancement requests!

https://roadmap.sh/projects/expense-tracker-api