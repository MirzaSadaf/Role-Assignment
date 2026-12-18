# Role-Assignment
Role Based Access Control
# ShopEase

ShopEase is a Windows Forms based shopping application made using C# and .NET Framework.

The project has different user roles, and each role has access to different parts of the system.

## User Roles

- **Super Admin** – Manages users and has access to the main administration features.
- **Shop Owner** – Can manage products and shop-related information.
- **Customer** – Can browse products and use the shopping features.

## Main Features

- User login and registration
- Role-based access
- Product management
- Customer management
- Shop owner features
- Product browsing
- Database connectivity
- Password hashing
- SQL database scripts

## Technologies Used

- C#
- Windows Forms
- .NET Framework 4.8
- SQL Server / LocalDB
- Visual Studio

## Project Structure

The project files are kept in one folder to make the project easier to open and manage.

Some of the main files include:

- `LoginForm.cs` – Login page
- `RegisterForm.cs` – User registration
- `CustomerForm.cs` – Customer interface
- `ShopOwnerForm.cs` – Shop owner interface
- `SuperAdminForm.cs` – Admin interface
- `UserRepository.cs` – User-related database operations
- `ProductRepository.cs` – Product-related database operations
- `CustomerRepository.cs` – Customer database operations
- `DbHelper.cs` – Database connection/helper
- `PasswordHasher.cs` – Password hashing
- `Session.cs` – Stores the current user session

## How to Run

1. Download or clone the repository.
2. Open `ShopEase.csproj` using Visual Studio.
3. Make sure .NET Framework 4.8 is installed.
4. Set up the required database using the included SQL files.
5. Build the project.
6. Run the application.

## Database

The SQL files included in the project can be used to create and set up the required database tables.

## Note

This project was created as part of an OOP / software development lab assignment.
