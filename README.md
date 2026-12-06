[![English](https://img.shields.io/badge/README-English-2ea44f?style=for-the-badge)](README.md)
[![中文](https://img.shields.io/badge/README-中文-ffb703?style=for-the-badge)](README_zh.md)

# Industrial Production Monitoring and Quality Management System(industrial-monitor-and-qms)

Industrial Monitor & QMS is a desktop management system designed for industrial manufacturing scenarios and built with a **C# WPF + Golang Echo + PostgreSQL** architecture. The WPF client provides an intuitive Windows desktop interface for production management, equipment monitoring, quality inspection, material tracking, data analysis, and report export. The Golang Echo backend exposes APIs and manages business data, while PostgreSQL provides reliable data storage and persistence.

---

## Features

### Client

- Home page navigation
- User login
- User dashboard
- Production plan and work order management interface
- Equipment status, operating time, and fault record display
- Real-time equipment monitoring
  - Temperature
  - Pressure
  - Current
  - Voltage
  - Power
  - Load
  - Rotational speed
  - Flow rate
  - Simulated alarms
- Quality inspection data and defect statistics
- Material inventory, inbound, issue, and traceability display
- Production data, OEE, cost, and energy analysis
- CSV export for production trends and quality control reports

### Server

- PostgreSQL database connection
- GORM automatic migration
- User registration
- User login
- BCrypt password encryption
- User enabled/disabled status validation
- API health check
- Demo data initialization

## Technology Stack

### Client

- Windows
- .NET 9
- WPF
- ReactiveUI
- ReactiveUI.WPF
- WPF-UI
- Microsoft.Extensions.DependencyInjection
- Microsoft.Extensions.Http
- System.Reactive

### Server

- Go 1.25.4
- Echo v5
- GORM
- PostgreSQL Driver
- godotenv
- BCrypt

### Database

- PostgreSQL 17.11 or later

---

## Project Structure

```text
industrial-monitor-and-qms/
├── industrial-monitor-and-qms.sln
├── LICENSE
├── myclient/                        # WPF desktop client
│   ├── App.xaml
│   ├── App.xaml.cs                  # Dependency injection, routing, and view registration
│   ├── ViewModels/                  # ReactiveUI ViewModels
│   ├── Views/
│   │   ├── Components/              # Common components such as the header and sidebar
│   │   └── Modules/                 # Business feature pages
│   └── myclient.csproj
└── myserver/                        # Golang backend service
    ├── config/                      # Environment variable configuration
    ├── controllers/                 # HTTP controllers
    ├── db/                          # Database connection and migration
    ├── models/                      # GORM data models
    ├── routes/                      # API routes
    ├── scripts/                     # Database initialization scripts
    ├── main.go
    ├── go.mod
    └── .env

```


## Deployment
1. Clone the project
```shell
git clone <repository-url>
cd industrial-monitor-and-qms
```

2. Create the PostgreSQL database
```shell
CREATE DATABASE industrial_monitor_and_qms_data;
```

3. Configure the server environment variables
Create or modify .env in the myserver directory:
```shell
DB_HOST=localhost
DB_PORT=5432
DB_USER=your_username
DB_PASSWORD=your_password
DB_NAME=industrial_monitor_and_qms_data
DB_SSLMODE=disable

DB_MAX_IDLE_CONNS=10
DB_MAX_OPEN_CONNS=100
DB_CONN_MAX_LIFETIME=3600
```

4. Initialize the database
```shell
cd myserver
go run .\scripts\init_data.go
```

5. Start the Golang server
Run the following command in the myserver directory:
```shell
go run .
```

6. Start the WPF client
```shell
cd my .\myclient
dotnet restore
dotnet build
dotnet run
```
## License
This is an open-source project licensed under the Apache License 2.0.

## Author and Acknowledgments
Author: Junliang Li   
Email: 940747544@qq.com
