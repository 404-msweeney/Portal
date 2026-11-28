CREATE TABLE [dbo].[Bulletin] (
    [BUL_ID]           INT           IDENTITY (10000, 1) NOT NULL,
    [BUL_Subject]      VARCHAR (100) NULL,
    [BUL_Body]         TEXT          NULL,
    [BUL_StartDate]    DATETIME      NULL,
    [BUL_EndDate]      DATETIME      NULL,
    [BUL_UserType]     VARCHAR (10)  NULL,
    [BUL_UserRole]     VARCHAR (100) NULL,
    [BUL_UserLocation] VARCHAR (50)  NULL,
    PRIMARY KEY CLUSTERED ([BUL_ID] ASC)
);

