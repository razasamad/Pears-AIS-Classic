-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_Employee')
	
	Drop Procedure dbo.usp_Get_Employee
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_Member
Created By  : Raza us Samad (raza)
Created On  : Dec 25, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE [dbo].[usp_Get_Employee]
		@rvcEmployeeCode	varchar(5),
		@rvcEmployeeName	varchar(50),
		@rbEmployeeType		int
AS
BEGIN

	Select	*
	From	[Employee]
	Where	(@rvcEmployeeCode = '' Or [EmployeeCode] like '%' + @rvcEmployeeCode)
	And		(@rvcEmployeeName = '' Or [EmployeeName] like '%' + @rvcEmployeeName + '%')
	And		(
				(@rbEmployeeType = -1) Or
				([Designation] = 'helper' And @rbEmployeeType = 0) Or
				([Designation] = 'operator' And @rbEmployeeType = 1) Or
				([Designation] <> 'operator' And @rbEmployeeType = 2) -- all except operator
			)
			
	Order By EmployeeName
	
END