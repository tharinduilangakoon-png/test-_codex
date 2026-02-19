# Hotel Booking CRUD (.NET Core)

This project is a starter ASP.NET Core MVC app for hotel booking administration with:
- Entity Framework Core configuration
- Dependency Injection
- Multithreading primitives
- LINQ-based filtering and aggregation
- One page that supports CRUD operations

## Configuration explained

### 1) Program startup (`Program.cs`)
- `AddControllersWithViews()` enables MVC.
- `AddDbContext<ApplicationDbContext>(...)` wires Entity Framework to SQL Server using `ConnectionStrings:HotelDb`.
- `AddScoped<IHotelService, HotelService>()` registers the service in the DI container.
- The default route sends users directly to `Hotels/Index`.

### 2) Database configuration (`appsettings.json`)
- `ConnectionStrings:HotelDb` stores the SQL Server connection string in one place.
- DB initialization/migrations are intentionally not executed now.

### 3) EF Core model mapping (`Data/Configurations/HotelConfiguration.cs`)
- Configures table name, keys, max lengths, and decimal precision.
- Keeps entity mapping clean and separate from business logic.

### 4) Service layer (`Services/HotelService.cs`)
- Uses `ConcurrentDictionary` + `SemaphoreSlim` + `Interlocked` for thread-safe in-memory CRUD.
- Uses `Task.WhenAll` and `Task.Run` for concurrent stats calculations.
- Uses LINQ for filter/sort/aggregations.
- Loads from DB if available; otherwise seeds fallback in-memory sample data.

## Run locally

```bash
dotnet restore
dotnet run
```

Open `https://localhost:xxxx/Hotels`.
