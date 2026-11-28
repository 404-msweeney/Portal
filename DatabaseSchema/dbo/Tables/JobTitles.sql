CREATE TABLE [dbo].[JobTitles] (
    [JobTitleID]        SMALLINT      IDENTITY (1, 1) NOT NULL,
    [DepartmentID]      TINYINT       NULL,
    [JobTitleName]      VARCHAR (100) NOT NULL,
    [Active]            BIT           NOT NULL,
    [EmployeeGroup]     VARCHAR (50)  NULL,
    [UnionGroup]        VARCHAR (50)  NULL,
    [HeatGroup]         VARCHAR (50)  NOT NULL,
    [SystemAppointment] BIT           NOT NULL,
    [OtherPosition]     BIT           NOT NULL,
    [StaffingGroupID]   SMALLINT      NULL
);

