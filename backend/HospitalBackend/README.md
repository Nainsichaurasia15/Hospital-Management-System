# Hospital Management System API

A complete backend for a Hospital Management System built with .NET 8 Web API and PostgreSQL.

## Features

- **Doctor Management**: Add, update, delete, and retrieve doctors
- **Patient Management**: Register patients and retrieve by phone/email
- **Appointment Management**: Book appointments, update status, prevent double booking
- **Admin Authentication**: Simple admin login system

## Tech Stack

- .NET 8 Web API
- Entity Framework Core
- PostgreSQL
- Swagger/OpenAPI for documentation

## Setup Instructions

### 1. Prerequisites

- .NET 8 SDK
- PostgreSQL Server
- Visual Studio 2022 or VS Code

### 2. Database Setup

1. Install PostgreSQL on your machine
2. Create a database named `HospitalManagementDB`
3. Update the connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=HospitalManagementDB;Username=postgres;Password=your_actual_password"
  }
}
```

### 3. Run the Application

1. Open the project in Visual Studio or run from command line:

```bash
cd backend/HospitalBackend
dotnet restore
dotnet run
```

2. The API will be available at `https://localhost:7123` (or similar port)

3. Access Swagger UI at `https://localhost:7123/swagger`

## API Endpoints

### Doctors
- `POST /api/doctors` - Add a new doctor
- `GET /api/doctors` - Get all doctors
- `GET /api/doctors/{id}` - Get doctor by ID
- `PUT /api/doctors/{id}` - Update doctor
- `DELETE /api/doctors/{id}` - Delete doctor

### Patients
- `POST /api/patients/register` - Register a new patient
- `GET /api/patients/by-phone/{phone}` - Get patient by phone
- `GET /api/patients/by-email/{email}` - Get patient by email
- `GET /api/patients/{id}` - Get patient by ID

### Appointments
- `POST /api/appointments/book` - Book a new appointment
- `GET /api/appointments` - Get all appointments
- `GET /api/appointments/{id}` - Get appointment by ID
- `GET /api/appointments/doctor/{doctorId}` - Get appointments by doctor
- `GET /api/appointments/patient/{patientId}` - Get appointments by patient
- `PUT /api/appointments/{id}/status` - Update appointment status

### Admin
- `POST /api/admins/login` - Admin login
- `POST /api/admins/create` - Create admin user

## Sample Data

### Create Admin
```json
POST /api/admins/create
{
  "username": "admin",
  "password": "admin123"
}
```

### Add Doctor
```json
POST /api/doctors
{
  "name": "Dr. John Smith",
  "specialization": "Cardiology",
  "availableDays": "Monday, Wednesday, Friday",
  "startTime": "09:00:00",
  "endTime": "17:00:00"
}
```

### Register Patient
```json
POST /api/patients/register
{
  "name": "Jane Doe",
  "email": "jane.doe@email.com",
  "phone": "+1234567890"
}
```

### Book Appointment
```json
POST /api/appointments/book
{
  "patientId": 1,
  "doctorId": 1,
  "appointmentDate": "2024-01-15",
  "timeSlot": "10:00"
}
```

## Business Logic

- **Double Booking Prevention**: The system prevents booking the same doctor at the same date and time slot
- **Validation**: All required fields are validated
- **Default Status**: New appointments are created with "Pending" status
- **Unique Constraints**: Email and phone numbers must be unique for patients

## Database Schema

### Patients Table
- Id (PK)
- Name
- Email (Unique)
- Phone (Unique)
- CreatedAt

### Doctors Table
- Id (PK)
- Name
- Specialization
- AvailableDays
- StartTime
- EndTime

### Appointments Table
- Id (PK)
- PatientId (FK)
- DoctorId (FK)
- AppointmentDate
- TimeSlot
- Status (Pending, Approved, Rejected)
- CreatedAt
- Unique constraint on (DoctorId, AppointmentDate, TimeSlot)

### Admins Table
- Id (PK)
- Username (Unique)
- Password

## Error Handling

The API returns appropriate HTTP status codes:
- `200` - Success
- `201` - Created
- `400` - Bad Request (validation errors)
- `401` - Unauthorized
- `404` - Not Found
- `500` - Internal Server Error

## Security Notes

- In production, always hash passwords using a proper hashing algorithm (BCrypt, Argon2, etc.)
- Implement proper authentication and authorization (JWT, etc.)
- Use HTTPS in production
- Validate all input data
- Implement rate limiting

## Development

The project includes:
- Entity Framework Core migrations setup
- DTOs for clean API contracts
- Proper error handling
- Async/await patterns
- Dependency injection
- CORS configuration
