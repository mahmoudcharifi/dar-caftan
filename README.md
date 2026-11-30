# DAR CAFTAN

### Moroccan Elegance, Reimagined.

DAR CAFTAN is a Moroccan fashion e-commerce platform dedicated to showcasing and selling traditional and contemporary Moroccan clothing, including Caftans, Takchitas and Djellabas.

The platform aims to provide an elegant online shopping experience while highlighting Moroccan craftsmanship and offering personalized creations.

---

## Project Overview

DAR CAFTAN is built with a modular architecture separating the frontend, backend and database.

The application uses Angular for the storefront, ASP.NET Core Web API for backend services, PostgreSQL for data persistence and Cloudinary for product image management.

### Main Objectives

- Showcase Moroccan fashion collections.
- Provide a dynamic product catalogue.
- Manage product categories, variants and inventory.
- Display product images stored in Cloudinary.
- Offer a shopping cart and checkout experience.
- Support personalized product requests.
- Provide an administration interface for store management.

---

## Features

### Implemented

- Dynamic product catalogue connected to the backend API.
- Product categories.
- Product details pages.
- Product variants (sizes, colors and stock quantities).
- Product image management with Cloudinary.
- Dynamic product pricing.
- PostgreSQL database integration.
- Angular storefront with responsive layouts.
- Local shopping cart.
- Product filtering by category.

### In Development

- Complete order management.
- Backend-integrated checkout.
- Customer order tracking.
- Administration dashboard and authentication.
- Custom order request and quotation workflow.
- Shipping configuration by Moroccan city.
- Stock synchronization and order validation.

---

## Technology Stack

| Layer | Technology |
|---|---|
| Frontend | Angular 22 |
| Language | TypeScript |
| Styling | SCSS |
| Backend | ASP.NET Core 10 |
| Backend Language | C# |
| API | REST API |
| ORM | Entity Framework Core 10 |
| Database | PostgreSQL 18 |
| Image Storage | Cloudinary |
| Frontend Rendering | Angular SSR |
| Package Manager | npm |
| Version Control | Git & GitHub |

---

## Architecture

```text
DAR-CAFTAN/
│
├── frontend/
│   └── Angular Application
│       ├── src/
│       │   ├── app/
│       │   │   ├── core/
│       │   │   ├── features/
│       │   │   ├── layouts/
│       │   │   └── shared/
│       │   └── environments/
│       │
│       └── public/
│           └── images/
│
├── backend/
│   └── DarCaftan.API/
│       ├── Configurations/
│       ├── Controllers/
│       ├── Data/
│       ├── DTOs/
│       ├── Entities/
│       ├── Migrations/
│       ├── Services/
│       └── Program.cs
│
├── database/
│
├── docs/
│
└── README.md
```

### Backend Architecture

The backend follows a modular organization:

- **Controllers:** Handle HTTP requests and API endpoints.
- **DTOs:** Define data transfer contracts.
- **Entities:** Represent database entities.
- **Data:** Contains Entity Framework Core configuration and database initialization.
- **Services:** Handle application services such as Cloudinary image uploads.
- **Configurations:** Store application configuration models.

---

## Getting Started

### Prerequisites

Install the following tools:

- Node.js and npm.
- Angular CLI 22.
- .NET SDK 10.
- PostgreSQL 18.
- Git.

### 1. Clone the Repository

```bash
git clone https://github.com/mahmoudcharifi/dar-caftan.git

cd dar-caftan
```

### 2. Backend Setup

Navigate to the backend directory:

```bash
cd backend/DarCaftan.API
```

Restore dependencies:

```bash
dotnet restore
```

Install Entity Framework Core CLI if necessary:

```bash
dotnet tool install --global dotnet-ef --version 10.0.15
```

### 3. Database Configuration

Create a PostgreSQL database named:

```text
dar_caftan
```

Configure the database connection using .NET User Secrets.

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=dar_caftan;Username=postgres;Password=YOUR_PASSWORD"
```

Replace `YOUR_PASSWORD` with your local PostgreSQL password.

Apply database migrations:

```bash
dotnet ef database update
```

### 4. Cloudinary Configuration

Create a Cloudinary account and configure the following settings using .NET User Secrets:

```bash
dotnet user-secrets set "CloudinarySettings:CloudName" "YOUR_CLOUD_NAME"

dotnet user-secrets set "CloudinarySettings:ApiKey" "YOUR_API_KEY"

dotnet user-secrets set "CloudinarySettings:ApiSecret" "YOUR_API_SECRET"
```

Never commit API secrets or database credentials to GitHub.

### 5. Run the Backend

```bash
dotnet run --urls http://localhost:5182
```

The API will be available at:

```text
http://localhost:5182
```

OpenAPI documentation is available in Development mode at:

```text
http://localhost:5182/openapi/v1.json
```

---

## Frontend Setup

Open another terminal and navigate to the frontend directory:

```bash
cd frontend
```

Install dependencies:

```bash
npm install
```

Configure the development API URL in:

```text
src/environments/environment.ts
```

```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5182/api'
};
```

Run the Angular development server:

```bash
npm start
```

The frontend will be available at:

```text
http://localhost:4200
```

---

## API Endpoints

Base URL:

```text
http://localhost:5182/api
```

### Products

| Method | Endpoint | Description |
|---|---|---|
| GET | `/products` | Retrieve published products |
| GET | `/products/{id}` | Retrieve a product by ID |
| POST | `/products` | Create a product |
| PUT | `/products/{id}` | Update a product |
| DELETE | `/products/{id}` | Delete a product |

### Categories

| Method | Endpoint | Description |
|---|---|---|
| GET | `/categories` | Retrieve categories |
| GET | `/categories/{id}` | Retrieve a category |
| POST | `/categories` | Create a category |
| PUT | `/categories/{id}` | Update a category |
| DELETE | `/categories/{id}` | Delete a category |

### Product Variants

| Method | Endpoint | Description |
|---|---|---|
| GET | `/products/{productId}/variants` | Retrieve product variants |
| GET | `/product-variants/{id}` | Retrieve a variant |
| POST | `/products/{productId}/variants` | Create a variant |
| PUT | `/product-variants/{id}` | Update a variant |
| DELETE | `/product-variants/{id}` | Delete a variant |

### Product Images

| Method | Endpoint | Description |
|---|---|---|
| GET | `/products/{productId}/images` | Retrieve product images |
| POST | `/products/{productId}/images` | Upload a product image |

---

## Database

The project uses PostgreSQL with Entity Framework Core.

The database includes entities for:

- Products
- Categories
- Product variants
- Product images
- Customers
- Orders
- Order items
- Shipping addresses
- Shipping zones
- Custom order requests
- Custom order quotes
- Administration users
- Order status history

Database schema changes are managed through Entity Framework Core migrations.

---

## Environment Variables and Secrets

Sensitive configuration must be stored outside the source code.

Backend secrets are managed using .NET User Secrets during development.

Frontend environment files contain API configuration, not private credentials.

Never expose:

- PostgreSQL passwords.
- Cloudinary API secrets.
- Authentication signing keys.
- Private API credentials.

---

## Development Status

DAR CAFTAN is currently under active development.

The product catalogue is connected to the backend and PostgreSQL database. Product information, prices, variants and images are retrieved dynamically through the API.

Order processing, administration security and the complete checkout workflow remain under development.

---

## Roadmap

- [x] Angular storefront foundation.
- [x] ASP.NET Core Web API foundation.
- [x] PostgreSQL integration.
- [x] Entity Framework Core migrations.
- [x] Cloudinary integration.
- [x] Categories API.
- [x] Products API.
- [x] Product variants API.
- [x] Product images API.
- [x] Angular product catalogue integration.
- [x] Dynamic product pricing.
- [ ] Complete inventory management.
- [ ] Backend-integrated shopping cart and checkout.
- [ ] Order management.
- [ ] Secure administration authentication.
- [ ] Shipping management.
- [ ] Customer order tracking.
- [ ] Custom order workflow.
- [ ] Production deployment.

---

## Security Notice

The current project is intended for development.

API mutation endpoints must be protected with proper authentication and authorization before production deployment.

Production CORS origins, API URLs, credentials and hosting configuration must also be updated before release.

---

## Author

**DAR CAFTAN**

Moroccan fashion e-commerce platform.

GitHub Repository:

https://github.com/mahmoudcharifi/dar-caftan

---

*Built to bring Moroccan elegance and craftsmanship into the digital world.*