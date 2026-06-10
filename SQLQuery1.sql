CREATE TABLE [dbo].Members (
    [Id]    INT            IDENTITY (1, 1) NOT NULL,
    [Name] NVARCHAR (100) NOT NULL,
    [Address] NVARCHAR (100) NOT NULL,
    [BirthYear]  INT            NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
