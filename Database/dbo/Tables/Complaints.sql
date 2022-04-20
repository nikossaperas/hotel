CREATE TABLE [dbo].[Complaints] (
    [Id]              INT            IDENTITY (1, 1) NOT NULL,
    [ReservationCode] VARCHAR (21)   NOT NULL,
    [RoomNumber]      VARCHAR (50)   NOT NULL,
    [InstallationId]  VARCHAR (50)   NOT NULL,
    [Message]         NVARCHAR (MAX) NOT NULL,
    [Reply]           VARCHAR (MAX)  NULL,
    [Replied]         DATETIME       NULL,
    [Status]          VARCHAR (50)   NOT NULL,
    [Created]         DATETIME       NOT NULL,
    CONSTRAINT [PK_Complaints] PRIMARY KEY CLUSTERED ([Id] ASC)
);

