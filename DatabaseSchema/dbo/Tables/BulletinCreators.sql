CREATE TABLE [dbo].[BulletinCreators] (
    [BC_ID]      INT          IDENTITY (10000, 1) NOT NULL,
    [BC_EmpID]   VARCHAR (50) NOT NULL,
    [BC_EmpName] TEXT         NOT NULL,
    [BC_TargetJ] TEXT         NOT NULL,
    [BC_TargetL] TEXT         NOT NULL,
    PRIMARY KEY CLUSTERED ([BC_ID] ASC)
);

