CREATE TABLE [dbo].[Reservations] (
    [ReservationCode] VARCHAR (21)  NOT NULL,
    [Email]           VARCHAR (255) NULL,
    [RoomNumber]      SMALLINT      NOT NULL,
    [CheckInDate]     DATETIME      NOT NULL,
    [CheckOutDate]    DATETIME      NOT NULL,
    CONSTRAINT [PK_Reservations] PRIMARY KEY CLUSTERED ([ReservationCode] ASC)
);



