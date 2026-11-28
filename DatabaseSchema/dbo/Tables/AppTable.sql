CREATE TABLE [dbo].[AppTable] (
    [AT_ID]           INT           IDENTITY (10000, 1) NOT NULL,
    [AT_DisplayName]  VARCHAR (40)  NULL,
    [AT_UserType]     VARCHAR (10)  NULL,
    [AT_UserRole]     VARCHAR (100) NULL,
    [AT_UserLocation] VARCHAR (50)  NULL,
    [AT_Owner]        VARCHAR (50)  NULL,
    PRIMARY KEY CLUSTERED ([AT_ID] ASC)
);

