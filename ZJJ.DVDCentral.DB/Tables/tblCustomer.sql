CREATE TABLE [dbo].[tblCustomer]
(
	[Id] INT NOT NULL PRIMARY KEY, 
    [FirstName] VARCHAR(50) NOT NULL, 
    [LastName] VARCHAR(50) NOT NULL, 
    [UserId] INT NOT NULL, 
    [Address] VARCHAR(25) NOT NULL, 
    [City] VARCHAR(25) NOT NULL, 
    [State] VARCHAR(2) NOT NULL, 
    [ZIP] VARCHAR(12) NOT NULL, 
    [Phone] VARCHAR(20) NOT NULL
)
