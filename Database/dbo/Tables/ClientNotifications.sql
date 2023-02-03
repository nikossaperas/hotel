CREATE TABLE [dbo].[ClientNotifications] (
    [Id]             INT          IDENTITY (1, 1) NOT NULL,
    [InstallationId] VARCHAR (50) NOT NULL,
    [Type]           NCHAR (50)   NOT NULL,
    [Sent]           DATETIME     NOT NULL,
    CONSTRAINT [PK_ClientNotiifcations] PRIMARY KEY CLUSTERED ([Id] ASC)
);

