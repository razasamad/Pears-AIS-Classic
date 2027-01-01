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
Module      : usp_Get_EmployeeSalary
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
		Select	s.PkSalaryId, [SalaryMonth], [EmployeeName] + ' (E)' as 'EmployeeName', s.[SalaryAmount]
		From	[Employee] e
		Inner Join [OperatorSalary] s	On s.[fkEmployeeId] = e.[PkEmployeeId]
		Where	(s.[SalaryMonth] >= @rdtFromDate)
		And		(s.[SalaryMonth] <= @rdtToDate)
		
		Union All
		
		Select	s.PkSalaryId, [SalaryDate] as 'SalaryMonth', [EmployeeName] + ' (E)' as 'EmployeeName', s.[SalaryAmount]
		From	[Employee] e
		Inner Join [Salary] s	On s.[fkEmployeeId] = e.[PkEmployeeId]
		Where	e.[PkEmployeeId] = s.[FkEmployeeId]		
		And		(s.[SalaryDate] >= @rdtFromDate)
		And		(s.[SalaryDate] <= @rdtToDate)
		
		Order By [EmployeeName]
	End
	-- get this employee salary only
	Else
	Begin
		Declare @empType varchar(50)
		
		Select  @empType = e.Designation
		From	[Employee] e
	
		If(@empType = 'operator')
		Begin
			Select	s.PkSalaryId, [SalaryMonth], [EmployeeName] + ' (E)' as 'EmployeeName', s.[SalaryAmount]
			From	[Employee] e
			Inner Join [OperatorSalary] s	On s.[fkEmployeeId] = e.[PkEmployeeId]
			Where	e.[PkEmployeeId] = s.[FkEmployeeId]		
			And		(s.[SalaryMonth] >= @rdtFromDate)
			And		(s.[SalaryMonth] <= @rdtToDate)
			Order By [EmployeeName]
		End
		Else
		Begin
			Select	s.PkSalaryId, [SalaryDate] as 'SalaryMonth', [EmployeeName] + ' (E)' as 'EmployeeName', s.[SalaryAmount]
			From	[Employee] e
			Inner Join [Salary] s	On s.[fkEmployeeId] = e.[PkEmployeeId]
			Where	e.[PkEmployeeId] = s.[FkEmployeeId]		
			And		(s.[SalaryDate] >= @rdtFromDate)
			And		(s.[SalaryDate] <= @rdtToDate)
			Order By [EmployeeName]
		End
	End
END