CREATE TABLE [dbo].[BullAttach] (
    [BAT_ID]         INT             IDENTITY (10000, 1) NOT NULL,
    [BAT_BUL_ID]     INT             NULL,
    [BAT_Filename]   VARCHAR (50)    NULL,
    [BAT_FileBinary] VARBINARY (MAX) NULL,
    [BAT_Size]       INT             NULL,
    [BAT_Type]       TEXT            NULL,
    PRIMARY KEY CLUSTERED ([BAT_ID] ASC),
    FOREIGN KEY ([BAT_BUL_ID]) REFERENCES [dbo].[Bulletin] ([BUL_ID])
);

