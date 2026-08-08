# HelpDeskManagement - Help Desk Ticket Management System

An enterprise-grade, clean architecture **Help Desk Ticket Management System** built with **ASP.NET Core Web API**, **Entity Framework Core**, **SQL Server**, **Repository Pattern**, **ASP.NET Core MVC**, **HttpClient Service Layer**, and **xUnit + Moq** unit testing.

---

## 🚀 Key Features & Architectural Highlights

- **Decoupled 3-Tier Architecture**: Clean separation between Web API backend, MVC presentation frontend, and unit testing layer.
- **Repository Pattern**: Abstracted database access in `HelpDesk.Api` using `ITicketRepository` and `TicketRepository`.
- **EF Core & SQL Server**: Entity Framework Core code-first approach with initial database seeding and EF migrations.
- **HttpClient Service Layer**: MVC application communicates exclusively with the RESTful API using `ITicketService` and `TicketService`.
- **Modern Responsive Dashboard UI**: Custom design system featuring glassmorphic metric cards, status badges, priority pills, real-time status filtering, and live search.
- **xUnit & Moq Unit Test Suite**: 100% mocked unit tests verifying API controller responses without database dependencies.

---

## 🛠️ Solution Structure

The Visual Studio Solution (`HelpDeskManagement.sln`) contains the following three projects:

```
HelpDeskManagement/
├── HelpDesk.Api/                # ASP.NET Core REST API
│   ├── Controllers/             # TicketController (/api/Ticket)
│   ├── Data/                    # HelpDeskDbContext & Entity Seeding
│   ├── Migrations/              # EF Core SQL Server Migrations
│   ├── Models/                  # Ticket Entity Model
│   ├── Repositories/            # ITicketRepository & TicketRepository
│   └── Program.cs               # DI Configuration & Swagger UI
│
├── HelpDesk.Mvc/                # ASP.NET Core MVC Presentation App
│   ├── Controllers/             # TicketController & HomeController
│   ├── Models/                  # Ticket DTO Model
│   ├── Services/                # ITicketService & TicketService (HttpClient)
│   ├── Views/                   # Dashboard, Create, Edit, Details, Delete
│   └── wwwroot/css/site.css     # Custom Enterprise CSS Design System
│
├── HelpDesk.Tests/              # xUnit Test Project
│   └── TicketControllerTests.cs # 12 Moq-based Unit Tests
│
├── HelpDeskManagement.sln       # Visual Studio Solution File
├── .gitignore                   # Excludes bin, obj, .VS, and build artifacts
└── README.md                    # Project Documentation
```

---

## 📋 Ticket Entity Model

The `Ticket` entity serves as the core data transfer model across all projects:

```csharp
public class Ticket
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty; // Low, Medium, High, Critical
    public string Status { get; set; } = string.Empty;   // Open, In Progress, Closed
    public string RaisedBy { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; } = DateTime.Now;
}
```

---

## 📡 Part 1: ASP.NET Core Web API (`HelpDesk.Api`)

### Repository Pattern Interface (`ITicketRepository`)

```csharp
public interface ITicketRepository
{
    Task<List<Ticket>> GetAllTicketsAsync();
    Task<Ticket?> GetTicketByIdAsync(int id);
    Task<int> CreateTicketAsync(Ticket ticket);
    Task UpdateTicketAsync(Ticket ticket);
    Task DeleteTicketAsync(int id);
    Task<List<Ticket>> GetTicketsByStatusAsync(string status);
}
```

### Web API REST Endpoints (`TicketController`)

| HTTP Method | API Endpoint URL | Description |
| :--- | :--- | :--- |
| `GET` | `/api/Ticket/All` | Fetch all support tickets |
| `GET` | `/api/Ticket/{id}` | Fetch a specific ticket by ID |
| `POST` | `/api/Ticket` | Create a new support ticket |
| `PUT` | `/api/Ticket/{id}` | Update an existing ticket |
| `DELETE` | `/api/Ticket/{id}` | Delete a ticket by ID |
| `GET` | `/api/Ticket/Status/{status}` | Filter tickets by status (`Open`, `In Progress`, `Closed`) |

---

## 🖥️ Part 2: ASP.NET Core MVC Application (`HelpDesk.Mvc`)

The MVC web application consumes the Web API REST endpoints via a typed `HttpClient` service (`TicketService`).

### Key UI Features

1. **Executive Dashboard**: Displays real-time metric cards for Total Tickets, Open Tickets, In Progress, and Closed Tickets.
2. **Raise New Ticket**:
   - Status is hardcoded and automatically set to **`Open`**.
   - Priority selection via dropdown (`Low`, `Medium`, `High`, `Critical`).
3. **Filter Tickets by Status**: Status filter dropdown (`All`, `Open`, `In Progress`, `Closed`) displaying matching tickets in an interactive data table.
4. **Edit Ticket**: Allows updating Title, Description, Priority dropdown, and Status dropdown.
5. **View Details**: Complete ticket view with timeline timestamps and reporter info.
6. **Delete Ticket**: Secure deletion workflow with confirmation prompt.

---

## 🧪 Part 3: Unit Testing (`HelpDesk.Tests`)

Unit tests are written using **xUnit** and **Moq** to isolate controller behavior without requiring a live SQL Server connection.

### Test Suite Execution Summary (12 Passed Tests)

```
Test run for HelpDesk.Tests.dll (.NETCoreApp,Version=v8.0)
Passed! - Failed: 0, Passed: 12, Skipped: 0, Total: 12, Duration: 772 ms
```

### Implemented Test Cases

| S.No | Test Case Name | Status |
| :---: | :--- | :---: |
| 1 | `GetAllTickets_ReturnsOkResult_WhenTicketsExist` | ✅ PASSED |
| 2 | `GetTicketById_ReturnsOkResult_WhenTicketExists` | ✅ PASSED |
| 3 | `GetTicketById_ReturnsNotFound_WhenTicketDoesNotExist` | ✅ PASSED |
| 4 | `CreateTicket_ReturnsOkResult_WhenTicketIsCreatedSuccessfully` | ✅ PASSED |
| 5 | `CreateTicket_ReturnsBadRequest_WhenTicketIsNull` | ✅ PASSED |
| 6 | `GetTicketsByStatus_ReturnsOkResult_WhenMatchingTicketsExist` | ✅ PASSED |
| 7 | `UpdateTicket_ReturnsOkResult_WhenUpdateIsSuccessful` | ✅ PASSED |
| 8 | `UpdateTicket_ReturnsNotFound_WhenTicketDoesNotExist` | ✅ PASSED |
| 9 | `DeleteTicket_ReturnsOkResult_WhenTicketIsDeletedSuccessfully` | ✅ PASSED |
| 10 | `DeleteTicket_ReturnsNotFound_WhenTicketDoesNotExist` | ✅ PASSED |
| 11 | `GetAllTickets_ReturnsEmptyList_WhenNoTicketsExist` | ✅ PASSED |
| 12 | `GetTicketsByStatus_ReturnsEmptyList_WhenNoMatchingTicketsExist` | ✅ PASSED |

---

## ⚙️ Local Setup & Running Instructions

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download) or higher
- SQL Server LocalDB or SQL Server Management Studio

### 1. Database Setup & Migrations
```bash
# Navigate to solution root
cd HelpDeskManagement

# Apply EF Core migrations to create SQL Server database
dotnet ef database update --project HelpDesk.Api/HelpDesk.Api.csproj
```

### 2. Run the Web API (`HelpDesk.Api`)
```bash
dotnet run --project HelpDesk.Api/HelpDesk.Api.csproj
```
*API Swagger documentation will be accessible at `https://localhost:7000/swagger`.*

### 3. Run the MVC Application (`HelpDesk.Mvc`)
In a separate terminal:
```bash
dotnet run --project HelpDesk.Mvc/HelpDesk.Mvc.csproj
```
*Access the Web UI at `https://localhost:7001` or `http://localhost:5001`.*

### 4. Run Unit Tests
```bash
dotnet test HelpDesk.Tests/HelpDesk.Tests.csproj
```

---

## 📦 Part 4: Git Submission Details

- **GitHub Repository**: [https://github.com/TANISHQDAS/HelpDeskManagement](https://github.com/TANISHQDAS/HelpDeskManagement)
- **Branch**: `main`
- **Solution Name**: `HelpDeskManagement.sln`
