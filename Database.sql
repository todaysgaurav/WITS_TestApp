USE [master]
GO

create database WITS;
Go


Use [WITS]
Go
CREATE TABLE Usernames (
    Id INT IDENTITY PRIMARY KEY,
    AccountId UNIQUEIDENTIFIER NOT NULL,
    Username NVARCHAR(30) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);

CREATE UNIQUE INDEX UX_Usernames_Username ON Usernames (Username);
CREATE UNIQUE INDEX UX_Usernames_AccountId ON Usernames (AccountId);
Go

