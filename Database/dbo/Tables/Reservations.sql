CREATE TABLE [dbo].[Reservations] (
    [ReservationCode]  VARCHAR (64)  NOT NULL,
    [Email]            VARCHAR (255) NULL,
    [RoomNumber]       SMALLINT      NOT NULL,
    [CheckInDate]      DATETIME      NOT NULL,
    [CheckOutDate]     DATETIME      NOT NULL,
    [PMSReservationId] VARCHAR (512) NULL,
    [EMailSent]        BIT           NOT NULL,
    CONSTRAINT [PK_Reservations] PRIMARY KEY CLUSTERED ([ReservationCode] ASC)
);





