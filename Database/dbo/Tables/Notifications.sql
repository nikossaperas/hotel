CREATE TABLE [dbo].[Notifications] (
    [Id]   BIGINT     IDENTITY (1, 1) NOT NULL,
    [Type] NCHAR (50) NOT NULL,
    [Sent] DATETIME   NOT NULL,
    CONSTRAINT [PK_Notifications] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Notifications]
    ON [dbo].[Notifications]([Sent] ASC, [Type] ASC);

