-- Drop stored procedure if it already exists
If Exists ( Select *
            From   INFORMATION_SCHEMA.ROUTINES
            Where  SPECIFIC_SCHEMA = 'dbo'
            And	  SPECIFIC_NAME = 'usp_Get_EmployeeSalary' )
	
	Drop Procedure dbo.usp_Get_EmployeeSalary
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_EmployeeExpense
Created By  : Raza us Samad (raza)
Created On  : Jan 09, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

****************************************************************/ 
-- Procedure Block
CREATE PROCEDURE [dbo].[usp_Get_EmployeeSalary]
	  @riEmployeeId		int,
      @rdtFromDate		datetime,
      @rdtToDate		datetime
AS
BEGIN
	-- get all employee expense
	If @riEmployeeId = -1
	Begin
		Select	[SalaryMonth], [EmployeeName] + ' (E)' as 'EmployeeName', s.[SalaryAmount]
		From	[Employee] e
		Inner Join [Salary] s	On s.[fkEmployeeId] = e.[PkEmployeeId]
		Where	(s.[SalaryMonth] >= DATEADD(Day, -DAY(Convert(Date, @rdtFromDate))+1, @rdtFromDate))
		And		(s.[SalaryMonth] <= DATEADD(Day, -DAY(Convert(Date, @rdtToDate))+1, @rdtToDate))
		Order By [EmployeeName]
	End
	-- get this employee expense only
	Else
	Begin
		Select	[SalaryMonth], [EmployeeName] + ' (E)' as 'EmployeeName', s.[SalaryAmount]
		From	[Employee] e
		Inner Join [Salary] s	On s.[fkEmployeeId] = e.[PkEmployeeId]
		Where	e.[PkEmployeeId] = s.[FkEmployeeId]		
		And		(s.[SalaryMonth] >= DATEADD(Day, -DAY(Convert(Date, @rdtFromDate))+1, @rdtFromDate))
		And		(s.[SalaryMonth] <= DATEADD(Day, -DAY(Convert(Date, @rdtToDate))+1, @rdtToDate))
		Order By [EmployeeName]
	End
END