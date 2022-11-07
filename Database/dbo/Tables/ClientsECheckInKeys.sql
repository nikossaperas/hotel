CREATE TABLE [dbo].[ClientsECheckInKeys] (
    [Id]                                INT              IDENTITY (1, 1) NOT NULL,
    [ReservationCode]                   VARCHAR (64)     NOT NULL,
    [ECheckInIdentificationDocumentKey] VARBINARY (1024) NOT NULL,
    [ECheckInTermsOfServiceDocumentKey] VARBINARY (1024) NOT NULL,
    CONSTRAINT [PK_ClientsECheckInKeys] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_ClientsECheckInKeys_Reservations] FOREIGN KEY ([ReservationCode]) REFERENCES [dbo].[Reservations] ([ReservationCode])
);



