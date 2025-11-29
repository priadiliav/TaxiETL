IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'TaxiETL')
BEGIN
    CREATE DATABASE TaxiETL;
END
GO

USE TaxiETL;
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TaxiRides')
BEGIN
    CREATE TABLE TaxiRides (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        PickupDatetime DATETIME2 NOT NULL,
        DropoffDatetime DATETIME2 NOT NULL,
        PassengerCount INT NOT NULL,
        TripDistance DECIMAL(10,2) NOT NULL,
        StoreAndFwdFlag VARCHAR(3) NOT NULL,
        PULocationID INT NOT NULL,
        DOLocationID INT NOT NULL,
        FareAmount DECIMAL(10,2) NOT NULL,
        TipAmount DECIMAL(10,2) NOT NULL
    );

    CREATE INDEX IX_TaxiRides_PULocationID_TipAmount 
    ON TaxiRides(PULocationID, TipAmount);

    CREATE INDEX IX_TaxiRides_TripDistance 
    ON TaxiRides(TripDistance DESC);

    CREATE INDEX IX_TaxiRides_Duration 
    ON TaxiRides(PickupDatetime, DropoffDatetime);
END
GO
