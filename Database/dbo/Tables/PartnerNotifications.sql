CREATE TABLE [dbo].[PartnerNotifications] (
    [Id]          INT            IDENTITY (1, 1) NOT NULL,
    [ServiceType] NVARCHAR (250) NOT NULL,
    [Key]         VARCHAR (MAX)  NOT NULL,
    [Status]      NVARCHAR (250) NOT NULL,
    CONSTRAINT [PK_PartnerNotifications] PRIMARY KEY CLUSTERED ([Id] ASC)
);

