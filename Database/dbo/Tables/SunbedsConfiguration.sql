CREATE TABLE [dbo].[SunbedsConfiguration] (
    [Id]           INT         IDENTITY (1, 1) NOT NULL,
    [Number]       VARCHAR (5) NOT NULL,
    [IsReservable] BIT         NOT NULL,
    CONSTRAINT [PK_SunbedsConfiguration] PRIMARY KEY CLUSTERED ([Id] ASC)
);

