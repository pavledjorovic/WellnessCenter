# Wellness Center Reservation System

Client-server desktop application for managing a wellness center: clients, services, employee certificates and reservations. University project; messages in the application are in Serbian.

## Features

- Employee login
- Adding, searching, editing and deleting clients with their medical profiles
- Creating and editing reservations with multiple services, with a check for overlapping time slots
- Searching reservations by client, employee, service and status
- Adding certificates

## Technologies

- C#, .NET 8, Windows Forms
- TCP sockets with JSON messages
- SQL Server (LocalDB), ADO.NET (Microsoft.Data.SqlClient)

## Architecture

- `Client` - Windows Forms user interface and GUI controllers
- `ServerApp` - multithreaded TCP server, one thread per connected client
- `Common` - shared request and response messages and the JSON serializer
- `SystemOperations` - one class per business operation, based on the Template Method pattern: open connection, begin transaction, execute, commit or roll back
- `DBBroker` - generic database access
- `Domain` - domain classes

## Getting started

Requirements: Windows, .NET 8 SDK and SQL Server LocalDB.

1. Create the demo database:

```
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i Database/setup.sql
```

2. Start the server and click Start:

```
dotnet run --project ServerApp
```

3. Start the client in another terminal:

```
dotnet run --project Client
```

Demo logins (fictional): `ana` / `Demo123` and `marko` / `Demo123`.

The connection string is in `ServerApp/App.config`. The server listens on `127.0.0.1:9999`.

## Security

- All values are sent to the database as SQL parameters
- Passwords are stored as salted PBKDF2-SHA256 hashes and never sent to the client
- The server rejects every operation except login until the client is logged in

Client and server run on the same machine, so the TCP traffic is not encrypted. A network deployment would need TLS.
