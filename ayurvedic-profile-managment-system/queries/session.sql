CREATE TABLE SessionDetails
(
    session_id INT IDENTITY(1,1) PRIMARY KEY,
    patient_name VARCHAR(100),
    therapy_type VARCHAR(100),
    session_date DATE,
    session_time TIME(0)
);