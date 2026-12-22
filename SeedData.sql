-- Run this once after Update-Database, on the Hospital538 database.
-- It adds the specializations and doctors so the doctors page is not empty.

USE Hospital538;
GO

IF NOT EXISTS (SELECT 1 FROM Specializations)
BEGIN
    INSERT INTO Specializations (Name, Status) VALUES
    ('Cardiology', 1),
    ('Dentistry', 1),
    ('Ophthalmology', 1),
    ('Pediatrics', 1);
END
GO

IF NOT EXISTS (SELECT 1 FROM Doctors)
BEGIN
    INSERT INTO Doctors (Name, MainImg, SpecializationId, Status) VALUES
    ('Dr. Ahmed Samy',   'doctor1.jpg',  1, 1),
    ('Dr. Sara Adel',    'doctor2.jpg',  1, 1),
    ('Dr. Omar Khaled',  'doctor3.jpg',  1, 1),
    ('Dr. Mona Fathy',   'doctor4.jpg',  2, 1),
    ('Dr. Karim Nabil',  'doctor5.jpg',  2, 1),
    ('Dr. Huda Samir',   'doctor6.jpg',  2, 1),
    ('Dr. Youssef Ali',  'doctor7.jpg',  3, 1),
    ('Dr. Layla Hassan', 'doctor8.jpg',  3, 1),
    ('Dr. Tarek Aziz',   'doctor9.jpg',  3, 1),
    ('Dr. Salma Reda',   'doctor10.jpg', 4, 1),
    ('Dr. Adam Mostafa', 'doctor11.jpg', 4, 1),
    ('Dr. Farah Adel',   'doctor12.jpg', 4, 1);
END
GO

SELECT * FROM Specializations;
SELECT * FROM Doctors;
