CREATE DATABASE medicinedb;

USE medicinedb;

CREATE TABLE Medicines(
MedicineId INT AUTO_INCREMENT PRIMARY KEY,
MedicineName VARCHAR(100),
ExpiryDate DATE,
Quantity INT
);

INSERT INTO Medicines (MedicineName,ExpiryDate,Quantity)
VALUES
('Paracetamol','2026-04-10',50),
('Crocin','2026-03-25',30),
('Aspirin','2026-06-01',40),
('Dolo','2026-03-30',20);