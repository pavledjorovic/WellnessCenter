-- Creates the WellnessCenterDemo database with fictional demo data.
-- Run once:  sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i Database/setup.sql
-- Demo logins: ana / Demo123 and marko / Demo123 (stored as PBKDF2 hashes)

IF DB_ID('WellnessCenterDemo') IS NOT NULL
BEGIN
    RAISERROR('Database WellnessCenterDemo already exists. Nothing was changed.', 16, 1);
    SET NOEXEC ON;
END
GO
CREATE DATABASE WellnessCenterDemo;
GO
USE WellnessCenterDemo;
GO
CREATE TABLE MedicalProfile (
    MedicalProfileId INT IDENTITY(1,1) PRIMARY KEY,
    HealthCondition NVARCHAR(100) NOT NULL,
    RecommendedTreatment NVARCHAR(100) NOT NULL
);
CREATE TABLE [User] (
    IdUser BIGINT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    MedicalProfileId INT NOT NULL REFERENCES MedicalProfile(MedicalProfileId)
);
CREATE TABLE Employee (
    IdEmployee INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(200) NOT NULL,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Position NVARCHAR(50) NOT NULL
);
CREATE TABLE Certificate (
    IdCertificate BIGINT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    CertificateType NVARCHAR(50) NOT NULL
);
CREATE TABLE EmployeeCertificate (
    IdEmployee INT NOT NULL REFERENCES Employee(IdEmployee),
    IdCertificate BIGINT NOT NULL REFERENCES Certificate(IdCertificate),
    StartDate DATE NOT NULL,
    Grade INT NOT NULL,
    PRIMARY KEY (IdEmployee, IdCertificate)
);
CREATE TABLE Service (
    IdService INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Category NVARCHAR(50) NOT NULL,
    TypeService NVARCHAR(50) NOT NULL,
    Price DECIMAL(10,2) NOT NULL
);
CREATE TABLE Reservation (
    IdReservation BIGINT IDENTITY(1,1) PRIMARY KEY,
    Status NVARCHAR(50) NOT NULL,
    AppointmentTime DATETIME NOT NULL,
    CreatedAt DATETIME NOT NULL,
    TotalAmount DECIMAL(10,2) NOT NULL,
    IdEmployee INT NOT NULL REFERENCES Employee(IdEmployee),
    IdUser BIGINT NOT NULL REFERENCES [User](IdUser) ON DELETE CASCADE,
    Notes NVARCHAR(500) NULL
);
CREATE TABLE ReservationItem (
    ItemNumber BIGINT IDENTITY(1,1) PRIMARY KEY,
    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,
    DayOfWeek NVARCHAR(20) NOT NULL,
    TotalPrice DECIMAL(10,2) NOT NULL,
    IdReservation BIGINT NOT NULL REFERENCES Reservation(IdReservation) ON DELETE CASCADE,
    IdService INT NOT NULL REFERENCES Service(IdService)
);
GO
INSERT INTO MedicalProfile (HealthCondition, RecommendedTreatment) VALUES
    ('All good', 'Sauna'), ('Injury', 'Therapy massage'), ('Back pain', 'Electro therapy'), ('Skin problem', 'Facial treatment');
INSERT INTO [User] (FirstName, LastName, Email, MedicalProfileId) VALUES
    ('Petar', 'Petrovic', 'petar@example.com', 1), ('Milica', 'Milic', 'milica@example.com', 3);
INSERT INTO Employee (Username, Password, FirstName, LastName, Position) VALUES
    ('ana', '600000.qou6lPYoUzKzbUBK6+3Tiw==.gLM8eSN3vexKyzpXLwHXyio7hXYfe5XksBdcY/mk0uI=', 'Ana', 'Anic', 'Receptionist'),
    ('marko', '600000.bnNu4CLdDX11nymyoiROTQ==.RDtZPhreGjYFGlE3NtpceUvt8yIlzULJmO6NAgWg4wY=', 'Marko', 'Markovic', 'Therapist');
INSERT INTO Certificate (Name, CertificateType) VALUES
    ('Wellness certificate', 'Relaxation'), ('Medical massage', 'Medical'), ('Facial care', 'Beauty');
INSERT INTO EmployeeCertificate (IdEmployee, IdCertificate, StartDate, Grade) VALUES (2, 2, '2025-03-01', 9);
INSERT INTO Service (Name, Category, TypeService, Price) VALUES
    ('Relaxing Massage', 'Relaxation', 'RelaxMassage', 50.00),
    ('Pool', 'Relaxation', 'Pool', 30.00),
    ('Sauna', 'Relaxation', 'Sauna', 25.00),
    ('Electro Therapy', 'Medical', 'ElectroTherapy', 60.00),
    ('Therapy Massage', 'Medical', 'TherapyMassage', 50.00),
    ('Facial Treatment', 'Beauty', 'FacialTreatment', 40.00);
GO
