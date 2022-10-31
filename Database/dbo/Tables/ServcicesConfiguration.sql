CREATE TABLE [dbo].[ServcicesConfiguration] (
    [Id]                  INT           IDENTITY (1, 1) NOT NULL,
    [ServiceName]         VARCHAR (450) NOT NULL,
    [RealTimeEnabled]     BIT           NOT NULL,
    [ServiceRequestLimit] INT           NULL,
    CONSTRAINT [PK_ServcicesConfiguration] PRIMARY KEY CLUSTERED ([Id] ASC)
);



