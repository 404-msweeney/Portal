CREATE TABLE [dbo].[AppLink] (
    [AL_ID]          INT             IDENTITY (10000, 1) NOT NULL,
    [AL_AT_ID]       INT             NULL,
    [AL_DisplayName] VARCHAR (40)    NULL,
    [AL_URL]         TEXT            NULL,
    [AL_Image]       VARBINARY (MAX) NULL,
    [AL_ListIndex]   INT             NULL,
    [AL_Pinned]      VARCHAR (50)    NULL,
    PRIMARY KEY CLUSTERED ([AL_ID] ASC),
    FOREIGN KEY ([AL_AT_ID]) REFERENCES [dbo].[AppTable] ([AT_ID])
);

