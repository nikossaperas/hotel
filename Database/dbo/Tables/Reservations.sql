CREATE TABLE [dbo].[Reservations] (
    [ReservationCode] VARCHAR (21)  NOT NULL,
    [Email]           VARCHAR (255) NULL,
    [RoomNumber]      SMALLINT      NOT NULL,
    [CheckInDate]     DATETIME      NOT NULL,
    [CheckOutDate]    DATETIME      NOT NULL,
    [InstallationId]  VARCHAR (50)  NULL,
    CONSTRAINT [PK_Reservations] PRIMARY KEY CLUSTERED ([ReservationCode] ASC)
);

