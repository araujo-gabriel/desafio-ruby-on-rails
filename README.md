# ByCoders CNAB Challenge

ASP.NET Core MVC application for importing and managing CNAB financial transactions with PostgreSQL and Docker.

## 🚀 Technologies

- **ASP.NET Core 9.0** - MVC Web Framework
- **Dapper** - Micro ORM for database access
- **PostgreSQL 16** - Relational database
- **Docker & Docker Compose** - Containerization

## 📋 Features

- ✅ Upload CNAB files through modern web interface (no popular CSS frameworks)
- ✅ Positional CNAB file parsing according to specification
- ✅ Normalized storage in PostgreSQL database
- ✅ View transactions grouped by store with balance calculation
- ✅ Docker Compose support for simplified setup
- ✅ Lazy loading of transaction details via AJAX

## 🛠️ Prerequisites

### Option 1: Docker (Recommended)
- Docker Desktop installed
- Docker Compose

### Option 2: Local Installation
- .NET SDK 9.0 or higher
- PostgreSQL 16 or higher
- IDE (Visual Studio, VS Code, Rider)

## 🚀 Quick Start

### Using Docker Compose (Recommended)

```bash
# Build the Docker image
docker-compose build

# Start all services
docker-compose up -d

# View logs
docker-compose logs -f

# Stop services
docker-compose down
```

## 📊 Database Structure

### Tables

#### stores
- `id` (SERIAL PRIMARY KEY)
- `name` (VARCHAR(100))
- `owner` (VARCHAR(100))
- `created_at` (TIMESTAMP)

#### transaction_types
- `id` (SERIAL PRIMARY KEY)
- `type_code` (INT) - 1 to 9
- `description` (VARCHAR(100))
- `nature` (VARCHAR(20)) - "Credit" or "Debit"
- `sign` (CHAR(1)) - '+' or '-'

#### transactions
- `id` (SERIAL PRIMARY KEY)
- `type_id` (INT FK → transaction_types)
- `store_id` (INT FK → stores)
- `transaction_date` (DATE)
- `transaction_time` (TIME)
- `value` (DECIMAL(15,2))
- `cpf` (VARCHAR(11))
- `card` (VARCHAR(12))
- `created_at` (TIMESTAMP)

## 📄 CNAB File Format

### Positional Structure

| Field | Start | End | Size | Description |
|-------|-------|-----|------|-------------|
| Type | 1 | 1 | 1 | Transaction type (1-9) |
| Date | 2 | 9 | 8 | Date in YYYYMMDD format |
| Value | 10 | 19 | 10 | Value in cents (divide by 100) |
| CPF | 20 | 30 | 11 | Beneficiary CPF |
| Card | 31 | 42 | 12 | Card number |
| Time | 43 | 48 | 6 | Time in HHMMSS format |
| Store owner | 49 | 62 | 14 | Owner name |
| Store name | 63 | 81 | 19 | Store name |

### Transaction Types

| Type | Description | Nature | Sign |
|------|-------------|--------|------|
| 1 | Debit | Credit | + |
| 2 | Bank Slip | Debit | - |
| 3 | Financing | Debit | - |
| 4 | Credit | Credit | + |
| 5 | Loan Receipt | Credit | + |
| 6 | Sales | Credit | + |
| 7 | TED Receipt | Credit | + |
| 8 | DOC Receipt | Debit | + |
| 9 | Rent | Debit | - |

## 🎨 User Interface

### Available Pages

1.  **Transactions** (`/`, `/Transactions`) - View transactions grouped by store
2. **Upload** (`/Transactions/Upload`) - CNAB file upload form

## 🧪 Testing the Application

### 1. Test Upload via Web Interface

1. Access http://localhost:8080/Transactions/Upload
2. Upload the `CNAB.txt` file
3. Verify import confirmation
4. Access http://localhost:8080/Transactions to see results

### 2. Running Unit Tests

The project includes comprehensive unit tests for CNAB parsing functionality.

**Quick test execution:**

Linux/Mac:
```bash
chmod +x run-tests.sh
./run-tests.sh
```

Windows:
```cmd
run-tests.bat
```

**Manual test execution:**
```bash
cd ByCoders.Challenge.Tests
dotnet test
```

