Create Table Gender (
Id Int PRIMARY KEY IDENTITY (1, 1),
Decription  VARCHAR(50));

Create Table UserType (
Id Int PRIMARY KEY IDENTITY (1, 1),
Decription  VARCHAR(50));

Create Table Language (
Id Int PRIMARY KEY IDENTITY (1, 1),
Description VARCHAR(50));

Create Table Client (
Id Int PRIMARY KEY IDENTITY (1, 1),
ClientName VARCHAR(100),
ClientUserName VARCHAR(100),
DateOfBirth Date
);