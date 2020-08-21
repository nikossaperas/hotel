CREATE TABLE [dbo].[Partners] (
    [Email]          VARCHAR (255) NOT NULL,
    [RoleId]         SMALLINT      NOT NULL,
    [InstallationId] VARCHAR (50)  NULL,
    CONSTRAINT [PK_Parteners] PRIMARY KEY CLUSTERED ([Email] ASC)
);

