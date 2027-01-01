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
	-- get only date part from DateTime
	-- Convert(datetime, cast(@rdtToDate as char(11)))

	-- get all employee expense
	If @riEmployeeId = -1
	Begin
		Select	Sal.PkSalaryId, Sal.[SalaryMonth],
				Emp.[EmployeeName] + ' (' + cast(Emp.[Designation] as CHAR(2)) + ') -' +
					Case	When Sal.IsHeadCount42 = 1 Then ' 42 Heads'
							Else ' 21 Heads'
					End  as 'EmployeeName', Sal.[SalaryAmount]
		From	[Employee] Emp
		Inner Join [OperatorSalary] Sal	On Sal.[fkEmployeeId] = Emp.[PkEmployeeId]
		Where	(Convert(datetime, cast(Sal.[SalaryMonth] as CHAR(11))) >= Convert(datetime, cast(@rdtFromDate as char(11))))
		And		(Convert(datetime, cast(Sal.[SalaryMonth] as CHAR(11))) <= Convert(datetime, cast(@rdtToDate as char(11))))
		
		Union All
		
		Select	Sal.PkSalaryId, Sal.[SalaryDate] as 'SalaryMonth',
				Emp.[EmployeeName] + ' (' + cast(Emp.[Designation] as CHAR(2)) + ')' as 'EmployeeName',
				Sal.[SalaryAmount]
		From	[Employee] Emp
		Inner Join [Salary] Sal	On Sal.[fkEmployeeId] = Emp.[PkEmployeeId]
		Where	Emp.[PkEmployeeId] = Sal.[FkEmployeeId]		
		And		(Convert(datetime, cast(Sal.[SalaryDate] as CHAR(11))) >= Convert(datetime, cast(@rdtFromDate as char(11))))
		And		(Convert(datetime, cast(Sal.[SalaryDate] as CHAR(11))) <= Convert(datetime, cast(@rdtToDate as char(11))))
		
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
			Select	Sal.PkSalaryId, Sal.[SalaryMonth],
					Emp.[EmployeeName] + ' (' + cast(Emp.[Designation] as CHAR(2)) + ') -' +
						Case	When Sal.IsHeadCount42 = 1 Then ' 42 Heads'
								Else ' 21 Heads'
						End  as 'EmployeeName', Sal.[SalaryAmount]
			From	[Employee] Emp
			Inner Join [OperatorSalary] Sal	On Sal.[fkEmployeeId] = Emp.[PkEmployeeId]
			Where	Emp.[PkEmployeeId] = Sal.[FkEmployeeId]		
			And		(Convert(datetime, cast(Sal.[SalaryMonth] as CHAR(11))) >= Convert(datetime, cast(@rdtFromDate as char(11))))
			And		(Convert(datetime, cast(Sal.[SalaryMonth] as CHAR(11))) <= Convert(datetime, cast(@rdtToDate as char(11))))
			Order By Emp.[EmployeeName]
		End
		Else
		Begin
			Select	Sal.PkSalaryId, Sal.[SalaryDate] as 'SalaryMonth',
					Emp.[EmployeeName] + ' (' + cast(Emp.[Designation] as CHAR(2)) + ')' as 'EmployeeName',
					Sal.[SalaryAmount]
			From	[Employee] Emp
			Inner Join [Salary] Sal	On Sal.[fkEmployeeId] = Emp.[PkEmployeeId]
			Where	Emp.[PkEmployeeId] = Sal.[FkEmployeeId]		
			And		(Convert(datetime, cast(Sal.[SalaryDate] as CHAR(11))) >= Convert(datetime, cast(@rdtFromDate as char(11))))
			And		(Convert(datetime, cast(Sal.[SalaryDate] as CHAR(11))) <= Convert(datetime, cast(@rdtToDate as char(11))))
			Order By Emp.[EmployeeName]
		End
	End
END