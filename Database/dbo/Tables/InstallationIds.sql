CREATE TABLE [dbo].[InstallationIds] (
    [Id]             INT            IDENTITY (1, 1) NOT NULL,
    [UserId]         NVARCHAR (450) NOT NULL,
    [InstallationId] VARCHAR (50)   NULL,
    CONSTRAINT [PK_InstallationIds] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_InstallationIds_AspNetUsers] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id])
);

