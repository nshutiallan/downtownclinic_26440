-- DowntownHospital Database Schema
-- Database: downtownclinic_26440
-- Step 1: Create the database in SSMS, then Step 2: run this script inside it

-- 1. PATIENT Table
CREATE TABLE PATIENT (
    patient_ID  INT          PRIMARY KEY IDENTITY(1,1),
    fullname    NVARCHAR(100) NOT NULL,
    age         INT           NOT NULL,
    sex         NVARCHAR(10)  NOT NULL,
    telephone   NVARCHAR(20)  NOT NULL DEFAULT '',
    email       NVARCHAR(100) UNIQUE NOT NULL,
    password    NVARCHAR(255) NOT NULL
);

-- 2. DOCTOR Table
CREATE TABLE DOCTOR (
    doctor_ID  INT           PRIMARY KEY IDENTITY(1,1),
    fullname   NVARCHAR(100) NOT NULL,
    email      NVARCHAR(100) UNIQUE NOT NULL,
    password   NVARCHAR(255) NOT NULL
);

-- 3. SERVICE Table
CREATE TABLE SERVICE (
    service_ID   INT           PRIMARY KEY IDENTITY(1,1),
    service_Name NVARCHAR(100) NOT NULL,
    doctor_id    INT           NOT NULL,
    CONSTRAINT FK_Service_Doctor FOREIGN KEY (doctor_id) REFERENCES DOCTOR(doctor_ID) ON DELETE CASCADE
);

-- 4. APPOINTMENT Table
CREATE TABLE APPOINTMENT (
    appointment_ID       INT           PRIMARY KEY IDENTITY(1,1),
    patient_id           INT           NOT NULL,
    doctor_id            INT           NOT NULL,
    service_id           INT           NOT NULL,
    appointment_datetime DATETIME      NOT NULL,
    status               NVARCHAR(20)  NOT NULL DEFAULT 'Pending',   -- Pending | Approved | Denied
    CONSTRAINT FK_App_Patient FOREIGN KEY (patient_id) REFERENCES PATIENT(patient_ID),
    CONSTRAINT FK_App_Doctor  FOREIGN KEY (doctor_id)  REFERENCES DOCTOR(doctor_ID),
    CONSTRAINT FK_App_Service FOREIGN KEY (service_id) REFERENCES SERVICE(service_ID)
);
