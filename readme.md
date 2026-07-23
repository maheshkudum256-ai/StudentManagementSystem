# 🎓 Student Management System

## Project Overview

The Student Management System is a RESTful Web API developed using **ASP.NET Core 8** following a **Layered Architecture**. The application provides a secure and efficient way to manage student information using CRUD operations (Create, Read, Update, Delete).

The system demonstrates enterprise-level development practices including **JWT Authentication, Repository Pattern, Service Layer, Entity Framework Core, Global Exception Handling, Structured Logging (Serilog), Dependency Injection, and Swagger API Documentation**.

This project was developed as a technical assessment to showcase backend development skills, clean architecture principles, database integration, and API security.

---

# Business Problem

Many educational institutions still maintain student information manually or across multiple disconnected systems. This results in:

- Duplicate student records
- Data inconsistency
- Slow search and update operations
- Security concerns
- Lack of centralized management
- Difficulty maintaining student information

A centralized Student Management System addresses these challenges by providing a secure and scalable platform for managing student data.

---

# Business Objectives

The primary objectives of this application are:

- Digitize student record management.
- Eliminate manual paperwork.
- Maintain accurate student information.
- Provide secure access to authorized users.
- Improve operational efficiency.
- Support future enhancements such as attendance, marks, and course management.

---

# Business Benefits

- Centralized student data management
- Improved productivity
- Better data integrity
- Reduced administrative effort
- Faster access to student records
- Secure access using JWT authentication
- Easy scalability for future modules

---

# Technical Objectives

This project demonstrates:

- RESTful API development
- ASP.NET Core 8
- SQL Server Integration
- Entity Framework Core
- Layered Architecture
- Repository Pattern
- Service Layer
- JWT Authentication
- Dependency Injection
- Middleware
- Logging
- Swagger Documentation

---

# Technology Stack

## Backend

- ASP.NET Core 8 Web API
- C#
- .NET 8

## Database

- Microsoft SQL Server
- Entity Framework Core 8

## Authentication

- JWT (JSON Web Token)

## Logging

- Serilog

## API Documentation

- Swagger (OpenAPI)

## IDE

- Visual Studio 2022

## Version Control

- Git
- GitHub

---

# Software Architecture

The application follows a Layered Architecture.

```
                Client
                   │
                   ▼
           Student Controller
                   │
                   ▼
            Service Layer
                   │
                   ▼
          Repository Layer
                   │
                   ▼
       Entity Framework Core
                   │
                   ▼
             SQL Server
```

---

# Architecture Explanation

## Controller Layer

Receives HTTP requests from the client.

Responsibilities:

- Receive requests
- Validate request
- Return HTTP responses
- Call Service Layer

---

## Service Layer

Contains business logic.

Responsibilities:

- Business validations
- Data processing
- Calling repository methods

---

## Repository Layer

Responsible for database communication.

Responsibilities:

- CRUD operations
- SQL Server interaction
- Entity Framework Core implementation

---

## Data Layer

Contains

- DbContext
- Entity Models
- Database Migrations

---

# Design Patterns Used

## Repository Pattern

Purpose

Separates database logic from business logic.

Advantages

- Loose coupling
- Easy testing
- Easy maintenance

---

## Dependency Injection

Purpose

Provides objects automatically.

Advantages

- Better code organization
- Loose coupling
- Testability

---

## Layered Architecture

Purpose

Separates application into multiple independent layers.

Advantages

- Easy maintenance
- Better readability
- Reusable components

---

# Project Structure

```
StudentManagementSystem

Controllers
    AuthController
    StudentController

Models
    Student
    LoginModel

DTOs

Repository
    IStudentRepository
    StudentRepository

Services
    IStudentService
    StudentService

Helpers
    JwtHelper

Middleware
    ExceptionMiddleware

Data
    AppDbContext

Migrations

Program.cs

appsettings.json

README.md
```

---

# Database Design

Database Name

```
StudentDB
```

Table

```
Student
```

| Column | Data Type |
|---------|-----------|
| Id | int |
| Name | nvarchar(100) |
| Email | nvarchar(100) |
| Age | int |
| Course | nvarchar(100) |
| CreatedDate | datetime |

---

# API Modules

## Authentication Module

### Login

```
POST /api/Auth/login
```

Generates JWT Token.

---

## Student Module

### Get All Students

```
GET /api/Student
```

Returns all students.

---

### Get Student By Id

```
GET /api/Student/{id}
```

Returns a single student.

---

### Add Student

```
POST /api/Student
```

Creates a new student.

---

### Update Student

```
PUT /api/Student/{id}
```

Updates student information.

---

### Delete Student

```
DELETE /api/Student/{id}
```

Deletes a student.

---

# Authentication Flow

```
User Login
      │
      ▼
Username + Password
      │
      ▼
Generate JWT Token
      │
      ▼
Client Stores Token
      │
      ▼
Authorization Header

Bearer <JWT Token>

      │
      ▼
Protected APIs
```

---

# Exception Handling

The application uses Global Exception Middleware.

Responsibilities

- Capture unhandled exceptions
- Return standard JSON error response
- Prevent application crashes

---

# Logging

Logging is implemented using Serilog.

Logs include

- API requests
- Application errors
- Exceptions
- Runtime information

Log files are stored under

```
Logs/
```

---

# Security

Implemented security features

- JWT Authentication
- Protected Endpoints
- Authorization Middleware
- Secure Password Validation (demo implementation)
- HTTPS Support

---

# Entity Framework Core

Entity Framework Core is used as the ORM.

Advantages

- No manual SQL required
- LINQ support
- Automatic migrations
- Better maintainability

---

# Swagger

Swagger is integrated for

- API Documentation
- API Testing
- JWT Authorization
- Request/Response visualization

---

# Error Handling

The application returns appropriate HTTP status codes.

| Status Code | Description |
|-------------|-------------|
| 200 | Success |
| 201 | Created |
| 400 | Bad Request |
| 401 | Unauthorized |
| 404 | Not Found |
| 500 | Internal Server Error |

---

# Installation Guide

Clone repository

```bash
git clone https://github.com/maheshkudum256-ai/StudentManagementSystem.git
```

Open solution

```
StudentManagementSystem.slnx
```

Restore packages

```bash
dotnet restore
```

Apply migrations

```bash
dotnet ef database update
```

Run

```bash
dotnet run
```

---

# Swagger URL

```
https://localhost:5001/swagger
```

Replace the port with your local port if different.

---

# Login Credentials

```
Username : admin

Password : admin123
```

---

# Future Enhancements

- Role Based Authorization
- Student Photo Upload
- Email Notifications
- Pagination
- Search
- Filtering
- Sorting
- Course Management
- Attendance Management
- Result Management
- Dashboard
- Docker Deployment
- Azure Deployment
- CI/CD Pipeline
- Unit Testing
- Integration Testing

---

# Author

**Mahesh**

ASP.NET Core Developer

GitHub

https://github.com/maheshkudum256-ai

---

# Conclusion

The Student Management System demonstrates enterprise-grade backend development using ASP.NET Core 8, SQL Server, Entity Framework Core, JWT Authentication, Repository Pattern, Service Layer, and Layered Architecture. The project follows industry best practices, making it secure, scalable, maintainable, and suitable for real-world business applications.