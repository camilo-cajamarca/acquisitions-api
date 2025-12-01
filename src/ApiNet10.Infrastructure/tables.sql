CREATE DATABASE AcquisitionDB;

BEGIN TRANSACTION;
CREATE TABLE [Acquisitions] (
    [Id] int NOT NULL IDENTITY,
    [Budget] decimal(18,2) NOT NULL,
    [Unit] nvarchar(200) NOT NULL,
    [ServiceType] nvarchar(200) NOT NULL,
    [Quantity] int NOT NULL,
    [UnitValue] decimal(18,2) NOT NULL,
    [TotalValue] decimal(18,2) NOT NULL,
    [AcquisitionDate] datetime2 NOT NULL,
    [Provider] nvarchar(200) NOT NULL,
    [Documentation] nvarchar(500) NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Acquisitions] PRIMARY KEY ([Id])
);

CREATE TABLE [AcquisitionHistory] (
    [Id] int NOT NULL IDENTITY,
    [AcquisitionId] int NOT NULL,
    [Budget] decimal(18,2) NOT NULL,
    [Unit] nvarchar(200) NOT NULL,
    [ServiceType] nvarchar(200) NOT NULL,
    [Quantity] int NOT NULL,
    [UnitValue] decimal(18,2) NOT NULL,
    [TotalValue] decimal(18,2) NOT NULL,
    [AcquisitionDate] datetime2 NOT NULL,
    [Provider] nvarchar(200) NOT NULL,
    [Documentation] nvarchar(500) NOT NULL,
    [ChangeDate] datetime2 NOT NULL,
    [ChangeType] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_AcquisitionHistory] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AcquisitionHistory_Acquisitions_AcquisitionId] FOREIGN KEY ([AcquisitionId]) REFERENCES [Acquisitions] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_AcquisitionHistory_AcquisitionId] ON [AcquisitionHistory] ([AcquisitionId]);

CREATE INDEX [IX_AcquisitionHistory_ChangeDate] ON [AcquisitionHistory] ([ChangeDate]);

CREATE INDEX [IX_Acquisitions_AcquisitionDate] ON [Acquisitions] ([AcquisitionDate]);

CREATE INDEX [IX_Acquisitions_IsActive] ON [Acquisitions] ([IsActive]);
COMMIT;
GO

