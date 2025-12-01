# API Project

This is a .NET 9 API project with a clean, minimal setup.

## Prerequisites

- **.NET 9 SDK** installed

## Running the Application

```bash
cd api
dotnet run
```

The application will start on `http://localhost:5113` and automatically open the Scalar API documentation in your browser.

## API Documentation

Once running, access the API documentation at:
- **Scalar UI**: http://localhost:5113/scalar/v1
- **OpenAPI JSON**: http://localhost:5113/openapi/v1.json

## Available Endpoints

### Weather Forecast
- `GET /WeatherForecast` - Get 5-day weather forecast (cached for 1 minute)
- `DELETE /WeatherForecast/cache` - Clear the weather forecast cache

### Test Endpoints
- `GET /api/test` - Simple test endpoint
- `GET /api/test/greet/{name}` - Get a personalized greeting
- `POST /api/test/echo` - Echo back the posted JSON data

## Features

- **OpenAPI/Swagger** documentation via Scalar
- **In-memory distributed cache** for weather forecast data
- **RESTful API** endpoints
- **Clean architecture** with controllers

## Development

The API uses:
- Scalar for beautiful API documentation
- In-memory caching for demonstration
- Minimal dependencies for simplicity

## Testing the API

You can test the endpoints using:
1. The Scalar UI at http://localhost:5113/scalar/v1
2. curl commands
3. Postman or any HTTP client

Example curl command:
```bash
curl http://localhost:5113/WeatherForecast
