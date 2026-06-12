# Hotel Management System (C# & MongoDB)

A C# console application demonstrating integration with MongoDB for managing hotel-related data.

The project showcases how a document-oriented database can be accessed and manipulated through a .NET application using the official MongoDB C# Driver.

---

## Technologies

### Development

- C#
- .NET Framework
- Visual Studio 2022

### Database

- MongoDB
- MongoDB.Driver
- MongoDB Shell (mongosh)
- NoSQLBooster

### Concepts

- Object-Oriented Programming (OOP)
- CRUD Operations
- LINQ
- Data Modeling
- Document Databases
- Collections and References

### Version Control

- Git
- GitHub

---

## Project Overview

The application uses a hotel management database stored in MongoDB and demonstrates how to perform common database operations from a C# application.

The system manages:

* Hotels
* Employees
* Guests
* Reservations
* Rooms
* Additional Facilities
* Services
* Phone Records
* Billing Information

---

## Features

### MongoDB Connection

Connects to a MongoDB database using the official MongoDB Driver for .NET.

### Collection Access

The application works with multiple MongoDB collections, including:

* Hotel
* Employee
* Guest
* Reservation
* Room
* Phone
* Service
* Invoice
* Additional Facility

### CRUD Operations

Implemented operations include:

* Create documents
* Read documents
* Update documents
* Delete documents

### Reference Handling

The application demonstrates working with references between collections and retrieving related data.

Examples:

* Reservation → Service
* Guest → Reservation
* Room → Reservation

---

## Application Screenshots

### MongoDB Connection

![MongoDB Connection](screenshots/csharp-mongodb-connection.png)

### Collection Access

![Collection Access](screenshots/collection-access.png)

### Domain Model Example

![Domain Model](screenshots/create-documents.png)

### Read Operations

![Read Operations](screenshots/read-documents.png)

### Update Operations

![Update Operations](screenshots/update-documents.png)

### Working with References

![References](screenshots/reservation-service-reference.png)

---

## Repository Structure

```text
hotel-management-csharp-mongodb
│
├── README.md
├── .gitignore
│
├── screenshots
│   ├── csharp-mongodb-connection.png
│   ├── collection-access.png
│   ├── create-documents.png
│   ├── read-documents.png
│   ├── update-documents.png
│   └── reservation-service-reference.png
│
└── src
    │
    ├── Projekt_MongoDB.sln
    │
    └── Projekt_MongoDB
        ├── Projekt_MongoDB.csproj
        ├── Program.cs
        ├── Hotel.cs
        ├── Gost.cs
        ├── Rezervacija.cs
        ├── Soba.cs
        ├── Telefon.cs
        ├── Racun.cs
        ├── Usluga.cs
        ├── Zaposlenik.cs
        └── DodatnaProstorija.cs
```

---

## Author

Kristina Dujmovic
