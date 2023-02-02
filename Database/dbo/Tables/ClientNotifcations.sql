CREATE TABLE [dbo].[ClientNotifcations] (
    [Id]             INT          IDENTITY (1, 1) NOT NULL,
    [InstallationId] VARCHAR (50) NOT NULL,
    CONSTRAINT [PK_ClientNotiifcations] PRIMARY KEY CLUSTERED ([Id] ASC)
);

