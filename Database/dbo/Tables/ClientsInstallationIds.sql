CREATE TABLE [dbo].[ClientsInstallationIds] (
    [Id]              INT          IDENTITY (1, 1) NOT NULL,
    [ReservationCode] VARCHAR (64) NOT NULL,
    [InstallationId]  VARCHAR (50) NOT NULL,
    CONSTRAINT [PK_ClientsInstallationIds] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_ClientsInstallationIds_Reservations] FOREIGN KEY ([ReservationCode]) REFERENCES [dbo].[Reservations] ([ReservationCode])
);



