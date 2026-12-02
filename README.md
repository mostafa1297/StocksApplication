# Stocks Trading Application

## Overview
Stocks Trading Application is an ASP.NET Core MVC web application that allows users to view stock information, monitor real-time stock prices, and perform buy and sell stock orders.

The application uses the Finnhub API to retrieve stock market data and provides an interface for managing stock trading operations.

## Features
- Display stock information, including company name and stock symbol.
- Retrieve current stock prices using the Finnhub API.
- Real-time stock price updates using WebSockets.
- Buy and sell stock orders.
- Customize order quantities.
- View buy and sell orders.
- Display order details, including date, stock, order type, quantity, price, and trade amount.

## Technologies Used
- C#
- ASP.NET Core MVC (.NET 10)
- Entity Framework Core (if configured)
- HTML5
- CSS3
- JavaScript
- Finnhub Stock Market API
- WebSockets
- Dependency Injection
- xUnit (Unit Testing)

## Project Structure

- **Entities:** Contains the application's entity classes.
- **Services:** Contains business logic and service implementations.
- **Services Contracts:** Contains service interfaces and DTOs.
- **StocksApplication:** Main ASP.NET Core MVC web application.
- **Tests:** Contains unit tests.

## Configuration

This application requires a Finnhub API key.

1. Obtain an API key from [Finnhub](https://finnhub.io/).
2. Configure the API key using ASP.NET Core User Secrets.
3. Add the following configuration key:

   `ApiKey`

4. Make sure the API key is not committed to the Git repository.

## Getting Started

1. Clone the repository:

   ```bash
   git clone https://github.com/mostafa1297/StocksApplication.git
   ```

2. Open `StocksApplication.slnx` using Visual Studio.

3. Configure your Finnhub API key using User Secrets.

4. Restore NuGet packages.

5. Build the solution.

6. Run the `StocksApplication` project.

## Testing

Run the unit tests using Visual Studio Test Explorer or:

```bash
dotnet test
```

## Author

Developed as a Stock Trading Application project using ASP.NET Core MVC.
