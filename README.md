# Financial Tracker - Secure Financial Tracking Web Application

A lightweight accounting system built with ASP.NET Core MVC to manage financial balances between individuals participating in various investment projects.

## Features

### User Roles
- **Regular User**: Can log in, view their balance, see projects they are involved in, and view their percentage share in each project.
- **Admin**: Can create, update, and delete users, assign shares, and manage project participants.

### Core Functionality
- **User Management**: Secure registration and authentication using ASP.NET Identity
- **Project Management**: Create and manage investment projects with total capital tracking
- **Participation Tracking**: Assign users to projects with percentage shares
- **Financial Dashboard**: View current balances and investment values
- **Role-based Access Control**: Secure authorization for different user roles

## Technology Stack

- **Framework**: ASP.NET Core 8.0 MVC
- **Database**: SQL Server with Entity Framework Core
- **Authentication**: ASP.NET Identity with Role-based Authorization
- **UI**: Bootstrap 5 with responsive design
- **Security**: CSRF protection, XSS prevention, SQL injection protection

## Architecture

The application follows clean architecture principles with:

- **Models**: Entity models with data annotations and validation
- **ViewModels**: DTOs for view-specific data
- **Repositories**: Data access layer with repository pattern
- **Services**: Business logic layer with dependency injection
- **Controllers**: MVC controllers with proper authorization
- **Views**: Razor views with Bootstrap styling

## Setup Instructions

### Prerequisites
- .NET 8.0 SDK
- SQL Server (LocalDB or full instance)
- Visual Studio 2022 or VS Code

### Installation Steps

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd accounting-project
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Update database connection string** (if needed)
   - Open `appsettings.json`
   - Modify the `DefaultConnection` string to match your SQL Server instance

4. **Run database migrations**
   ```bash
   dotnet ef database update
   ```

5. **Run the application**
   ```bash
   dotnet run
   ```

6. **Access the application**
   - Navigate to `https://localhost:5001` or `http://localhost:5000`
   - The database will be automatically seeded with sample data

### Default Credentials

The application is pre-seeded with the following users:

**Admin User:**
- Email: `admin@financialtracker.com`
- Password: `Admin123!`

**Sample Users:**
- Email: `john.doe@example.com` / Password: `User123!`
- Email: `jane.smith@example.com` / Password: `User123!`
- Email: `bob.wilson@example.com` / Password: `User123!`

## Security Features

### Authentication & Authorization
- ASP.NET Identity for user management
- Role-based access control (Admin/User roles)
- Secure password hashing
- Account lockout protection
- CSRF token validation

### Data Protection
- Input validation and sanitization
- SQL injection prevention through Entity Framework
- XSS protection through Razor view encoding
- Secure cookie configuration

### Security Headers
- HTTPS enforcement in production
- Secure cookie settings
- Anti-forgery token validation

## Database Schema

### Entities
- **ApplicationUser**: Extended Identity user with financial properties
- **Project**: Investment projects with total capital
- **Participation**: Many-to-many relationship with percentage shares

### Relationships
- Users can participate in multiple projects
- Projects can have multiple participants
- Participation includes percentage share allocation

## API Endpoints

### Authentication
- `GET /Account/Login` - Login page
- `POST /Account/Login` - Login form submission
- `GET /Account/Register` - Registration page
- `POST /Account/Register` - Registration form submission
- `POST /Account/Logout` - Logout

### Dashboard
- `GET /Home/Dashboard` - User dashboard (authenticated)
- `GET /Home/AdminDashboard` - Admin dashboard (admin role)

### Projects
- `GET /Projects` - List all projects
- `GET /Projects/Details/{id}` - Project details
- `GET /Projects/Create` - Create project form (admin)
- `POST /Projects/Create` - Create project (admin)
- `GET /Projects/Edit/{id}` - Edit project form (admin)
- `POST /Projects/Edit/{id}` - Update project (admin)
- `GET /Projects/Delete/{id}` - Delete confirmation (admin)
- `POST /Projects/Delete/{id}` - Delete project (admin)
- `GET /Projects/ManageParticipants/{id}` - Manage participants (admin)

## Development Guidelines

### Code Organization
- Follow SOLID principles
- Use dependency injection
- Implement repository pattern
- Separate business logic from controllers
- Use async/await for database operations

### Security Best Practices
- Always validate user input
- Use parameterized queries (EF Core handles this)
- Implement proper authorization checks
- Sanitize user input before display
- Use HTTPS in production

### Testing
- Unit tests for services and repositories
- Integration tests for controllers
- Security testing for authentication flows

## Deployment

### Production Considerations
1. **Database**: Use a production SQL Server instance
2. **HTTPS**: Configure SSL certificates
3. **Environment Variables**: Store sensitive configuration in environment variables
4. **Logging**: Configure application logging
5. **Monitoring**: Set up application monitoring

### Configuration
- Update connection strings for production database
- Configure email settings for password reset (if needed)
- Set up proper logging configuration
- Configure CORS policies if needed

## Troubleshooting

### Common Issues

1. **Database Connection Error**
   - Verify SQL Server is running
   - Check connection string in `appsettings.json`
   - Ensure LocalDB is installed (for development)

2. **Migration Errors**
   - Delete existing database and recreate
   - Run `dotnet ef database update --force`

3. **Authentication Issues**
   - Clear browser cookies
   - Verify user exists in database
   - Check password complexity requirements

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests for new functionality
5. Submit a pull request

## License

This project is licensed under the MIT License.

## Support

For support and questions, please create an issue in the repository. 