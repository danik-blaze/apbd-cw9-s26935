-- Skrypt tworzy baze danych university.db dla SQLite
-- To jest odpowiednik zadanie_1_db_first_university_tasks_setup.sql,
-- przepisany na SQLite, zeby nie trzeba bylo instalowac Dockera ani SQL Servera.
-- Logika Database First zostaje taka sama: najpierw baza, potem scaffolding.

PRAGMA foreign_keys = ON;

DROP TABLE IF EXISTS Submissions;
DROP TABLE IF EXISTS Assignments;
DROP TABLE IF EXISTS Enrollments;
DROP TABLE IF EXISTS Courses;
DROP TABLE IF EXISTS Students;

CREATE TABLE Students
(
    StudentId INTEGER PRIMARY KEY AUTOINCREMENT,
    IndexNumber TEXT NOT NULL UNIQUE,
    FirstName TEXT NOT NULL,
    LastName TEXT NOT NULL,
    Email TEXT NOT NULL UNIQUE,
    EnrollmentDate TEXT NOT NULL,
    IsActive INTEGER NOT NULL DEFAULT 1
);

CREATE TABLE Courses
(
    CourseId INTEGER PRIMARY KEY AUTOINCREMENT,
    Code TEXT NOT NULL UNIQUE,
    Name TEXT NOT NULL,
    Credits INTEGER NOT NULL CHECK (Credits BETWEEN 1 AND 10),
    IsActive INTEGER NOT NULL DEFAULT 1
);

CREATE TABLE Enrollments
(
    EnrollmentId INTEGER PRIMARY KEY AUTOINCREMENT,
    StudentId INTEGER NOT NULL,
    CourseId INTEGER NOT NULL,
    EnrolledAt TEXT NOT NULL,
    Status TEXT NOT NULL CHECK (Status IN ('Active', 'Completed', 'Dropped')),
    UNIQUE (StudentId, CourseId),
    FOREIGN KEY (StudentId) REFERENCES Students(StudentId),
    FOREIGN KEY (CourseId) REFERENCES Courses(CourseId)
);

CREATE TABLE Assignments
(
    AssignmentId INTEGER PRIMARY KEY AUTOINCREMENT,
    CourseId INTEGER NOT NULL,
    Title TEXT NOT NULL,
    Description TEXT NULL,
    DueDate TEXT NOT NULL,
    MaxPoints INTEGER NOT NULL CHECK (MaxPoints > 0),
    IsPublished INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (CourseId) REFERENCES Courses(CourseId)
);

CREATE TABLE Submissions
(
    SubmissionId INTEGER PRIMARY KEY AUTOINCREMENT,
    AssignmentId INTEGER NOT NULL,
    StudentId INTEGER NOT NULL,
    RepositoryUrl TEXT NOT NULL,
    SubmittedAt TEXT NOT NULL,
    Score INTEGER NULL CHECK (Score IS NULL OR Score >= 0),
    Feedback TEXT NULL,
    Status TEXT NOT NULL CHECK (Status IN ('Submitted', 'Late', 'Graded')),
    UNIQUE (AssignmentId, StudentId),
    FOREIGN KEY (AssignmentId) REFERENCES Assignments(AssignmentId),
    FOREIGN KEY (StudentId) REFERENCES Students(StudentId)
);

CREATE INDEX IX_Enrollments_CourseId ON Enrollments(CourseId);
CREATE INDEX IX_Assignments_CourseId ON Assignments(CourseId);
CREATE INDEX IX_Assignments_DueDate ON Assignments(DueDate);
CREATE INDEX IX_Submissions_StudentId ON Submissions(StudentId);
CREATE INDEX IX_Submissions_AssignmentId ON Submissions(AssignmentId);
CREATE INDEX IX_Submissions_Status ON Submissions(Status);

INSERT INTO Students (IndexNumber, FirstName, LastName, Email, EnrollmentDate, IsActive) VALUES
('s30001', 'Anna', 'Kowalska', 'anna.kowalska@students.example.edu', '2023-10-01', 1),
('s30002', 'Jan', 'Nowak', 'jan.nowak@students.example.edu', '2023-10-01', 1),
('s30003', 'Maria', 'Zielinska', 'maria.zielinska@students.example.edu', '2023-10-01', 1),
('s30004', 'Piotr', 'Wisniewski', 'piotr.wisniewski@students.example.edu', '2023-10-01', 1),
('s30005', 'Katarzyna', 'Lewandowska', 'katarzyna.lewandowska@students.example.edu', '2024-02-15', 1),
('s30006', 'Tomasz', 'Kaminski', 'tomasz.kaminski@students.example.edu', '2024-02-15', 1),
('s30007', 'Ewa', 'Wojcik', 'ewa.wojcik@students.example.edu', '2024-02-15', 1),
('s30008', 'Adam', 'Kaczmarek', 'adam.kaczmarek@students.example.edu', '2024-02-15', 0);

INSERT INTO Courses (Code, Name, Credits, IsActive) VALUES
('APBD', 'Database Applications', 5, 1),
('PGO', 'Object-Oriented Programming', 5, 1),
('ABD', 'Advanced Databases', 4, 1),
('IDH', 'Data Warehousing and Analytics', 4, 1),
('LEGACY', 'Legacy Systems Integration', 3, 0);

INSERT INTO Enrollments (StudentId, CourseId, EnrolledAt, Status) VALUES
(1, 1, '2024-10-01', 'Active'),
(1, 2, '2024-10-01', 'Active'),
(2, 1, '2024-10-01', 'Active'),
(2, 3, '2024-10-01', 'Active'),
(3, 1, '2024-10-01', 'Active'),
(3, 4, '2024-10-01', 'Active'),
(4, 1, '2024-10-01', 'Active'),
(4, 2, '2024-10-01', 'Completed'),
(5, 1, '2025-02-20', 'Active'),
(5, 3, '2025-02-20', 'Active'),
(6, 1, '2025-02-20', 'Active'),
(6, 4, '2025-02-20', 'Active'),
(7, 2, '2025-02-20', 'Active'),
(8, 1, '2025-02-20', 'Dropped');

INSERT INTO Assignments (CourseId, Title, Description, DueDate, MaxPoints, IsPublished) VALUES
(1, 'EF Core Database First', 'Create a SQL Server database, scaffold EF Core classes, and implement selected endpoints.', '2026-06-15 23:59:00', 20, 1),
(1, 'CRUD REST API', 'Implement CRUD endpoints using EF Core and DTOs.', '2026-06-22 23:59:00', 30, 1),
(1, 'Performance Review', 'Find N+1 query issues and fix them with Include or projections.', '2026-06-29 23:59:00', 25, 1),
(2, 'Interfaces and Abstract Classes', 'Prepare a Java application using interfaces and abstract classes.', '2026-06-18 23:59:00', 20, 1),
(3, 'Indexes and Query Plans', 'Analyze query plans and propose useful indexes.', '2026-06-25 23:59:00', 25, 1),
(4, 'Star Schema Design', 'Design a star schema from OLTP data sources.', '2026-07-02 23:59:00', 30, 1),
(1, 'Final API Project', 'Build a small API using EF Core and DTOs.', '2026-07-10 23:59:00', 40, 0);

INSERT INTO Submissions (AssignmentId, StudentId, RepositoryUrl, SubmittedAt, Score, Feedback, Status) VALUES
(1, 1, 'https://github.com/example/s30001-db-first', '2026-06-10 18:20:00', 18, 'Good scaffold command and clear model structure.', 'Graded'),
(1, 2, 'https://github.com/example/s30002-db-first', '2026-06-11 12:10:00', 15, 'Missing partial class explanation.', 'Graded'),
(1, 3, 'https://github.com/example/s30003-db-first', '2026-06-09 09:45:00', 19, 'Very clean solution.', 'Graded'),
(1, 4, 'https://github.com/example/s30004-db-first', '2026-06-16 10:30:00', 12, 'Late, but mostly correct.', 'Graded'),
(1, 5, 'https://github.com/example/s30005-db-first', '2026-06-12 21:00:00', NULL, NULL, 'Submitted'),
(2, 1, 'https://github.com/example/s30001-crud-api', '2026-06-20 15:30:00', 27, 'Good use of DTOs.', 'Graded'),
(2, 2, 'https://github.com/example/s30002-crud-api', '2026-06-21 11:00:00', 21, 'Repository layer needs cleanup.', 'Graded'),
(2, 3, 'https://github.com/example/s30003-crud-api', '2026-06-19 19:15:00', 29, 'Excellent service layer.', 'Graded'),
(2, 6, 'https://github.com/example/s30006-crud-api', '2026-06-23 08:40:00', NULL, NULL, 'Late'),
(5, 2, 'https://github.com/example/s30002-indexes', '2026-06-24 17:00:00', 22, 'Correct indexes.', 'Graded'),
(5, 5, 'https://github.com/example/s30005-indexes', '2026-06-25 20:00:00', NULL, NULL, 'Submitted'),
(6, 3, 'https://github.com/example/s30003-star-schema', '2026-06-28 14:00:00', 26, 'Good dimensional model.', 'Graded'),
(6, 6, 'https://github.com/example/s30006-star-schema', '2026-06-29 16:10:00', NULL, NULL, 'Submitted');
