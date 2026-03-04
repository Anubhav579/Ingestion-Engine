# Ingestion Engine 🚀

A CSV file upload and ingestion system built with ASP.NET Core and PostgreSQL.

## Project Structure

```
IngestionEngine/
├── IngestionEngine.Api/          <- Web API (ASP.NET Core)
│   ├── Controllers/              
│   │   └── UploadController.cs   <- CSV upload endpoint
│   ├── Services/
│   │   ├── IFileStorage.cs       <- File storage interface
│   │   ├── LocalFileStorage.cs   <- File storage implementation
│   │   ├── CsvParserService.cs   <- CSV parsing service
│   │   └── ScribanService.cs     <- Template rendering service
│   ├── Models/
│   │   └── FileUpload.cs         <- File upload model
│   ├── Program.cs                <- API configuration
│   └── IngestionEngine.Api.csproj
├── IngestionEngine.Data/         <- Data layer (EF Core)
│   ├── IngestionDbContext.cs     <- PostgreSQL DbContext
│   ├── Entities/
│   │   ├── FileMetadata.cs       <- File metadata entity
│   │   ├── StagingSale.cs        <- Staging sales entity
│   │   └── SalesTransaction.cs   <- Sales transaction entity
│   └── IngestionEngine.Data.csproj
├── uploads/                      <- Uploaded CSV files
├── IngestionEngine.sln
├── README.md
└── .gitignore
```

## Prerequisites

- **.NET 8.0** or later
- **PostgreSQL** (local or remote)
- **dotnet CLI**

Install .NET: https://dotnet.microsoft.com/download

## Setup & Installation

### 1. Clone/Setup Project
```bash
cd /Users/anubhavregmi/Desktop/ULM/Builds/Ingestion\ engine
```

### 2. Configure API Key

Edit `IngestionEngine.Api/appsettings.json`:

```json
{
  "ApiKey": "your-secret-api-key-here",
  "Logging": { ... }
}
```

**For production:** Move API key to environment variable:
```bash
export ASPNETCORE_ApiKey=your-production-key
```

Then in code, inject from configuration.

### 3. Restore Dependencies
```bash
dotnet restore
```

### 4. Build Project
```bash
dotnet build
```

### 5. Run Database Migrations (Optional)
```bash
cd IngestionEngine.Data
dotnet ef migrations add InitialCreate
dotnet ef database update
cd ..
```

## Running the Application

### Start the API
```bash
cd IngestionEngine.Api
dotnet run --urls "http://localhost:5001"
```

**Output:**
```
Now listening on: http://localhost:5001
```

### Access Swagger UI
Open your browser:
```
http://localhost:5001/swagger
```

## API Endpoints

### Authentication

All API endpoints require an **API Key** header:

```
X-API-Key: test-api-key-change-in-production
```

**Note:** Swagger UI does not require authentication. API Key is only for programmatic access.

### POST `/api/upload/upload`

**Upload a CSV file**

**Request:**
- Method: `POST`
- Content-Type: `multipart/form-data`
- Headers:
  - `X-API-Key: your-api-key` (required for programmatic access)
- Body:
  - `file` (required): CSV file
  - `description` (optional): File description

**Example with curl:**
```bash
curl -X POST \
  -H "X-API-Key: test-api-key-change-in-production" \
  -F "file=@grocery_sales.csv" \
  http://localhost:5001/api/upload/upload
```

**Response:**
```json
{
  "success": true,
  "filePath": "/path/to/uploads/20260303_233150_grocery_sales_shift_01.csv",
  "fileName": "grocery_sales_shift_01.csv",
  "message": "File uploaded successfully"
}
```

**File Storage:**
Uploaded files are saved in: `./uploads/`

Files are timestamped to prevent overwrites: `YYYYMMDD_HHmmss_filename.csv`

## Testing with Sample Data

A sample CSV file is provided at:
```
/Users/anubhavregmi/Desktop/grocery_sales_shift_01.csv
```

This contains 30 grocery store transactions with columns:
- TransactionID
- Timestamp
- ProductName
- Category
- Quantity
- UnitPrice
- TotalAmount
- PaymentMethod
- CashierID
- StoreLocation

**Test via Swagger:**
1. Go to http://localhost:5001/swagger
2. Click POST `/api/upload/upload`
3. Click "Try it out"
4. Select your CSV file
5. Click "Execute"

## Troubleshooting

### Port Already in Use
```bash
# Kill process using port 5001
lsof -i :5001 | grep LISTEN | awk '{print $2}' | xargs kill -9

# Or use different port
dotnet run --urls "http://localhost:5002"
```

### Database Connection Error
- Verify PostgreSQL is running
- Check connection string in `appsettings.json`
- Ensure database exists

### File Upload Path Error
- Ensure `uploads/` folder exists
- Check file permissions: `chmod 755 uploads/`

## Environment Variables

Create a `.env` file (excluded from git):

```env
DB_HOST=localhost
DB_PORT=5432
DB_NAME=ingestion_db
DB_USER=postgres
DB_PASSWORD=your_secure_password
UPLOAD_PATH=./uploads
```

Load in Program.cs using a configuration provider.

## Development

### Hot Reload
```bash
dotnet watch run
```

### Database Migrations
```bash
# Add migration
dotnet ef migrations add MigrationName -p IngestionEngine.Data

# Update database
dotnet ef database update -p IngestionEngine.Data
```

## Technologies Used

- **ASP.NET Core 8.0** - Web API framework
- **Entity Framework Core** - ORM
- **PostgreSQL** - Database
- **Swashbuckle** - Swagger/OpenAPI
- **CsvHelper** - CSV parsing
- **Scriban** - Template engine

## Next Steps

- [ ] Implement CSV parsing to database
- [ ] Add transaction processing
- [ ] Add data validation
- [ ] Implement error handling/logging
- [ ] Add authentication/authorization
- [ ] Create front-end UI
- [ ] Add unit tests
- [ ] Docker containerization

## License

MIT License - See LICENSE file

## Support

For issues or questions, contact the development team.
