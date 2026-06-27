# StockMarket - ASP.NET MVC Web Application

StockMarket is a web application developed with **ASP.NET MVC**, **C#**, **Entity Framework**, and **SQL Server**. The project provides a stock market dashboard with user authentication, stock data handling, API endpoints, and integration services for AI and email features.

## 📌 Project Overview

The purpose of this project is to demonstrate the development of a stock market web platform using the ASP.NET MVC architecture. The application includes a structured backend, user management, dashboard pages, and service-based logic for handling stock data and external integrations.

## 🚀 Main Features

- User registration and login system
- ASP.NET Identity authentication
- Admin area for user management
- Stock market dashboard
- Stock data service layer
- API controller for stock-related data
- Email service integration
- AI service integration using Groq
- Responsive frontend using Bootstrap
- MVC structure with Controllers, Models, and Views

## 🛠 Technologies Used

- ASP.NET MVC 5
- C#
- .NET Framework 4.8
- Entity Framework 6
- SQL Server
- ASP.NET Identity
- ASP.NET Web API
- Bootstrap 5
- HTML5
- CSS3
- JavaScript
- jQuery
- OWIN Authentication

## 📂 Project Structure

```text
StockMarket/
│
├── Controllers/
│   ├── AccountController.cs
│   ├── AdminController.cs
│   ├── HomeController.cs
│   ├── ManageController.cs
│   └── Api/
│       └── StocksController.cs
│
├── Models/
│   ├── AccountViewModels.cs
│   ├── IdentityModels.cs
│   ├── ManageViewModels.cs
│   ├── User.cs
│   ├── UserManagementViewModel.cs
│   └── Stock/
│       └── StockDailyPoint.cs
│
├── Services/
│   ├── StockDataService.cs
│   ├── GroqService.cs
│   └── ResendEmailService.cs
│
├── Views/
│   ├── Account/
│   ├── Admin/
│   ├── Home/
│   ├── Manage/
│   └── Shared/
│
├── DTO/
│   └── StockChartResponseDto.cs
│
├── Migrations/
├── Content/
├── Scripts/
├── Web.config
└── StockMarket.csproj
```

## 📊 Dashboard

The application includes a dashboard page where stock market information can be displayed and managed. The stock-related logic is separated into services and API controllers, making the application easier to maintain and extend.

## 🔐 Authentication and User Management

The project uses **ASP.NET Identity** for authentication and account management. It includes pages for:

- Register
- Login
- Forgot password
- Reset password
- Email confirmation
- Manage account
- Admin user management

## 🤖 AI and Email Services

The project contains service classes for external integrations:

- `GroqService.cs` for AI-based functionality
- `ResendEmailService.cs` for email-related functionality
- `StockDataService.cs` for stock market data processing

> Note: API keys and sensitive credentials should not be uploaded publicly to GitHub. Use placeholders or environment variables instead.

## ⚙️ How to Run the Project

1. Clone the repository:

```bash
git clone https://github.com/your-username/StockMarket.git
```

2. Open the project in **Visual Studio**.

3. Open the `.sln` file.

4. Restore NuGet packages.

5. Update the database connection string in `Web.config` if needed.

6. Run Entity Framework migrations if required:

```powershell
Update-Database
```

7. Start the application using IIS Express.

## 🗄 Database

The application uses **Entity Framework** and includes migrations. Before running the project, make sure SQL Server is installed and the connection string is correctly configured in `Web.config`.

## 📸 Screenshots

You can add screenshots of the application here:

```text
/screenshots/home.png
/screenshots/dashboard.png
/screenshots/login.png
```

Example:

```markdown
![Dashboard Screenshot](screenshots/dashboard.png)
```

## 📈 Future Improvements

- Add real-time stock price updates
- Improve dashboard charts and visual analytics
- Add more financial indicators
- Add portfolio tracking functionality
- Add user watchlist for selected stocks
- Improve admin panel features
- Add deployment configuration

## 👨‍💻 Author

Developed by **Luis Agalliu** as a practical web development project using ASP.NET MVC, C#, SQL Server, and modern web technologies.

## 📄 License

This project is for educational and portfolio purposes.
