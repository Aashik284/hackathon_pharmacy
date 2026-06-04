# 💊 PharmaCare — Pharmacy Ordering Website
### Full-Stack .NET | Case 2

---

## Tech Stack

| Layer    | Technology                        |
|----------|-----------------------------------|
| Frontend | Angular 17, HTML, CSS             |
| Backend  | ASP.NET Core 8 Web API            |
| ORM      | Entity Framework Core 8           |
| Database | SQL Server                        |
| API Docs | Swagger (auto-generated)          |

---

## Complete Folder Structure

```
PharmacyApp/
│
├── Database/
│   └── pharmacy_db.sql              ← Run this first in SSMS
│
├── Backend/
│   └── PharmacyAPI/
│       ├── PharmacyAPI.csproj
│       ├── Program.cs               ← App startup, CORS, Swagger
│       ├── appsettings.json         ← DB connection string
│       │
│       ├── Models/                  ← EF Core entity classes (1 per file)
│       │   ├── Category.cs
│       │   ├── Medicine.cs
│       │   ├── Customer.cs
│       │   ├── Order.cs
│       │   ├── OrderItem.cs
│       │   └── Prescription.cs
│       │
│       ├── DTOs/                    ← Request/Response DTOs (1 per file)
│       │   ├── CategoryDto.cs
│       │   ├── MedicineDto.cs
│       │   ├── CustomerDto.cs
│       │   ├── OrderDto.cs
│       │   └── PrescriptionDto.cs
│       │
│       ├── Data/
│       │   └── PharmacyDbContext.cs ← EF Core DbContext + relationships
│       │
│       ├── Controllers/             ← API controllers (1 per file)
│       │   ├── CategoriesController.cs
│       │   ├── MedicinesController.cs
│       │   ├── CustomersController.cs
│       │   ├── OrdersController.cs
│       │   └── PrescriptionsController.cs
│       │
│       └── wwwroot/
│           └── prescriptions/       ← Uploaded prescription files stored here
│
└── Frontend/
    ├── package.json
    ├── angular.json
    ├── tsconfig.json
    ├── tsconfig.app.json
    │
    └── src/
        ├── index.html
        ├── main.ts
        │
        └── app/
            ├── app.component.ts         ← Root component
            ├── app.module.ts            ← Declares all components
            ├── app-routing.module.ts    ← All routes
            │
            ├── models/
            │   └── models.ts            ← TypeScript interfaces
            │
            ├── services/
            │   ├── api.service.ts       ← All HTTP calls to backend
            │   └── cart.service.ts      ← Cart state (BehaviorSubject)
            │
            └── components/
                ├── navbar/
                │   ├── navbar.component.ts
                │   ├── navbar.component.html
                │   └── navbar.component.css
                │
                ├── home/
                │   ├── home.component.ts
                │   ├── home.component.html
                │   └── home.component.css
                │
                ├── medicine-list/
                │   ├── medicine-list.component.ts
                │   ├── medicine-list.component.html
                │   └── medicine-list.component.css
                │
                ├── cart/
                │   ├── cart.component.ts
                │   ├── cart.component.html
                │   └── cart.component.css
                │
                ├── order-history/
                │   ├── order-history.component.ts
                │   ├── order-history.component.html
                │   └── order-history.component.css
                │
                ├── prescription-upload/
                │   ├── prescription-upload.component.ts
                │   ├── prescription-upload.component.html
                │   └── prescription-upload.component.css
                │
                └── admin/
                    ├── admin.component.ts
                    ├── admin.component.html
                    └── admin.component.css
```

---

## Step-by-Step: How to Run

### ✅ STEP 1 — Setup the Database

1. Open **SQL Server Management Studio (SSMS)**
2. Click **New Query**
3. Open the file: `Database/pharmacy_db.sql`
4. Click **Execute (F5)**
5. You should see: `PharmacyDB` created with 6 tables and sample data

> **Verify:** In Object Explorer → Databases → PharmacyDB → Tables
> You should see: Categories, Medicines, Customers, Orders, OrderItems, Prescriptions

---

### ✅ STEP 2 — Configure & Run the Backend

**2a. Update connection string (if needed)**

Open `Backend/PharmacyAPI/appsettings.json`:

```json
"DefaultConnection": "Server=localhost;Database=PharmacyDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

- If SQL Server is on a named instance (e.g. `SQLEXPRESS`), change to:
  `"Server=localhost\\SQLEXPRESS;..."`
- If using SQL Auth instead of Windows Auth:
  `"Server=localhost;Database=PharmacyDB;User Id=sa;Password=yourpassword;TrustServerCertificate=True;"`

**2b. Run the API**

Open a terminal and run:

```bash
cd Backend/PharmacyAPI
dotnet restore
dotnet run
```

You should see:
```
Now listening on: http://localhost:5000
```

**2c. Verify API is working**

Open browser: `http://localhost:5000/swagger`

You will see all API endpoints listed. Try:
- `GET /api/medicines` → should return the 8 seeded medicines
- `GET /api/categories` → should return 5 categories

---

### ✅ STEP 3 — Run the Frontend (Angular)

Open a **second terminal**:

```bash
cd Frontend
npm install
ng serve
```

You should see:
```
** Angular Live Development Server is listening on localhost:4200 **
```

Open browser: `http://localhost:4200`

---

## Feature Walkthrough — What to Test

### 1. Browse Medicines → `/medicines`
- All 8 medicines load from the database
- Type in search box → filters live
- Pick a category from dropdown → filters list
- Click **Add to Cart** → badge on navbar updates

### 2. Upload Prescription → `/prescription`
- Enter Customer ID (use `1` for demo)
- Click file picker → choose a JPG/PNG/PDF
- Click Upload → prescription saved, status shows "Pending Review"
- Admin must verify it before Rx-medicines can be ordered

### 3. Shopping Cart → `/cart`
- See all added items
- Change quantity using input
- Remove items with ✕
- If cart has Rx medicines → yellow warning shown
- Enter delivery address → click **Place Order**
- On success → Order ID shown, cart cleared

### 4. My Orders → `/orders`
- Enter Customer ID → click Load Orders
- Click any order row → expands to show items
- Click 🔄 Reorder to reorder a past order

### 5. Admin Panel → `/admin`

| Tab | What you can do |
|-----|----------------|
| 💊 Medicines | See all medicines, stock levels, remove medicines |
| ➕ Add Medicine | Fill form → adds new medicine to DB |
| 📦 Orders | See all orders, change status (Confirmed → Dispatched → Delivered) |
| 📋 Prescriptions | See uploaded prescriptions, click Verify to approve |

---

## API Endpoints Reference

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/categories` | Get all categories |
| GET | `/api/medicines` | Get all medicines (filter: `?categoryId=1&search=para`) |
| GET | `/api/medicines/{id}` | Get one medicine |
| POST | `/api/medicines` | Add new medicine |
| PUT | `/api/medicines/{id}/stock` | Update stock quantity |
| DELETE | `/api/medicines/{id}` | Soft-delete medicine |
| GET | `/api/customers` | Get all customers |
| GET | `/api/customers/{id}` | Get one customer |
| POST | `/api/customers` | Register new customer |
| PUT | `/api/customers/{id}` | Update customer |
| POST | `/api/orders` | Place order (validates Rx + stock) |
| GET | `/api/orders/{id}` | Get order details |
| GET | `/api/orders/customer/{id}` | Get order history for a customer |
| PUT | `/api/orders/{id}/status` | Update order status |
| POST | `/api/prescriptions/upload` | Upload prescription file |
| GET | `/api/prescriptions/customer/{id}` | Get customer's prescriptions |
| PUT | `/api/prescriptions/{id}/verify` | Admin: verify prescription |

---

## Key Business Rules (already implemented)

| Rule | Where |
|------|-------|
| Prescription medicines blocked if no verified Rx | `OrdersController.cs` |
| Stock auto-decremented on order confirmed | `OrdersController.cs` |
| Oversell prevented (stock check before order) | `OrdersController.cs` |
| Duplicate email check on customer register | `CustomersController.cs` |
| File type + size validation on Rx upload | `PrescriptionsController.cs` |
| Soft delete (IsActive=false) for medicines | `MedicinesController.cs` |

---

## Common Errors & Fixes

| Error | Fix |
|-------|-----|
| `Cannot connect to SQL Server` | Check connection string in `appsettings.json` |
| `CORS error in browser` | Make sure API is running on port 5000 |
| `ng: command not found` | Run `npm install -g @angular/cli` |
| `dotnet: command not found` | Install .NET 8 SDK from https://dotnet.microsoft.com |
| Port 5000 already in use | Change port in `launchSettings.json` and update `api.service.ts` |

---

## Notes

- No authentication in this version (by design). Customer ID is entered manually.
- To add JWT auth later: add `Microsoft.AspNetCore.Authentication.JwtBearer` package and `[Authorize]` on controllers.
- Prescription files are stored in `Backend/PharmacyAPI/wwwroot/prescriptions/`.
- The `wwwroot/prescriptions/` folder is created automatically on first upload.
