CREATE TABLE [dbo].[Banner] (
    [BAN_ID]           INT           IDENTITY (10000, 1) NOT NULL,
    [BAN_Message]      VARCHAR (150) NULL,
    [BAN_StartDate]    DATETIME      NULL,
    [BAN_EndDate]      DATETIME      NULL,
    [BAN_UserType]     VARCHAR (10)  NULL,
    [BAN_UserRole]     VARCHAR (100) NULL,
    [BAN_UserLocation] VARCHAR (50)  NULL,
    [BAN_Type]         VARCHAR (25)  NULL,
    PRIMARY KEY CLUSTERED ([BAN_ID] ASC)
);

