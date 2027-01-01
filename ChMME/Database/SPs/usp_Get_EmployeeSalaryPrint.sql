-- Drop stored procedure if it already exists
If Exists ( Select *
            From   INFORMATION_SCHEMA.ROUTINES
            Where  SPECIFIC_SCHEMA = 'dbo'
            And	  SPECIFIC_NAME = 'usp_Get_EmployeeSalaryPrint' )
	
	Drop Procedure dbo.usp_Get_EmployeeSalaryPrint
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
CREATE PROCEDURE [dbo].[usp_Get_EmployeeSalaryPrint]
	  @riEmployeeID		int,
      @rdtFromDate		datetime,
      @rdtToDate		datetime
AS
BEGIN
	-- get only date part from DateTime
	-- Convert(datetime, cast(@rdtToDate as char(11)))
	
	Declare @dtFromDate datetime,
			@dtToDate datetime

	Set		@dtFromDate = Convert(datetime, cast(@rdtFromDate as char(11)))
	Set		@dtToDate = Convert(datetime, cast(@rdtToDate as char(11)))

	-- get all employee expense
	If @riEmployeeID = -1
	Begin
		Select	Sal.[FkOperatorID], Sal.[SalaryOfMonth] as 'SalaryMonth',
				Emp.[EmployeeName] + ' (' + cast(Emp.[Designation] as CHAR(2)) + ') -' +
					Case	When Sal.IsHeadCount42 = 1 Then ' 42 Heads'
							Else ' 21 Heads'
					End  as 'EmployeeName', Sal.[SalaryAmount]
		From	[Employee] Emp
		Inner Join [OperatorSalary] Sal	On Sal.[FkOperatorID] = Emp.[PkEmployeeID]
		Where	(Convert(datetime, cast(Sal.[SalaryOfMonth] as CHAR(11))) >= @dtFromDate)
		And		(Convert(datetime, cast(Sal.[SalaryOfMonth] as CHAR(11))) <= @dtToDate)
		
		Union All		
		
		Select	Sal.[FkEmployeeID], Sal.[SalaryOfMonth] as 'SalaryMonth',
				Emp.[EmployeeName] + ' (' + cast(Emp.[Designation] as CHAR(2)) + ')' as 'EmployeeName',
				SUM(Sal.PaidSalaryAmount)
		From	[Employee] Emp
		Inner Join [SalaryPayment] Sal	On Sal.[FkEmployeeID] = Emp.[PkEmployeeID]
		Where	Emp.[PkEmployeeId] = Sal.[FkEmployeeId]		
		And		Month(Convert(datetime, cast(Sal.[SalaryOfMonth] as CHAR(11)))) >= Month(@dtFromDate) And Year(Convert(datetime, cast(Sal.[SalaryOfMonth] as CHAR(11)))) >= Year(@dtFromDate)
		And		Month(Convert(datetime, cast(Sal.[SalaryOfMonth] as CHAR(11)))) <= Month(@dtToDate) And Year(Convert(datetime, cast(Sal.[SalaryOfMonth] as CHAR(11)))) <= Year(@dtToDate)
		Group By Sal.[FkEmployeeID], Sal.[SalaryOfMonth], Emp.[EmployeeName], Emp.[Designation]
		
		Order By [EmployeeName]
	End
	-- get this employee salary only
	Else
	Begin
		Declare @empType varchar(50)
		
		Select  @empType = e.Designation
		From	[Employee] e
	
		-- get operator salary
		If(@empType = 'operator')
		Begin
		
			Select	Sal.[FkOperatorID], Sal.[SalaryOfMonth] as 'SalaryMonth',
					Emp.[EmployeeName] + ' (' + cast(Emp.[Designation] as CHAR(2)) + ') -' +
						Case	When Sal.IsHeadCount42 = 1 Then ' 42 Heads'
								Else ' 21 Heads'
						End  as 'EmployeeName', Sal.[SalaryAmount]
			From	[Employee] Emp
			Inner Join [OperatorSalary] Sal	On Sal.[FkOperatorID] = Emp.[PkEmployeeID]
			Where	Emp.[PkEmployeeId] = Sal.[FkOperatorID]
			And		(Convert(datetime, cast(Sal.[SalaryOfMonth] as CHAR(11))) >= @dtFromDate)
			And		(Convert(datetime, cast(Sal.[SalaryOfMonth] as CHAR(11))) <= @dtToDate)
			And		Emp.[PkEmployeeID] = @riEmployeeID
			Order By Emp.[EmployeeName]
			
		End
		-- non-operator salary
		Else
		Begin			
			
			Select	Sal.[FkEmployeeID], Sal.[SalaryOfMonth] as 'SalaryMonth',
					Emp.[EmployeeName] + ' (' + cast(Emp.[Designation] as CHAR(2)) + ')' as 'EmployeeName',
					SUM(Sal.PaidSalaryAmount)
			From	[Employee] Emp
			Inner Join [SalaryPayment] Sal	On Sal.[FkEmployeeID] = Emp.[PkEmployeeID]
			Where	Emp.[PkEmployeeId] = Sal.[FkEmployeeId]		
			And		Month(Convert(datetime, cast(Sal.[SalaryOfMonth] as CHAR(11)))) >= Month(@dtFromDate) And Year(Convert(datetime, cast(Sal.[SalaryOfMonth] as CHAR(11)))) >= Year(@dtFromDate)
			And		Month(Convert(datetime, cast(Sal.[SalaryOfMonth] as CHAR(11)))) <= Month(@dtToDate) And Year(Convert(datetime, cast(Sal.[SalaryOfMonth] as CHAR(11)))) <= Year(@dtToDate)
			And		Sal.[FkEmployeeID] = @riEmployeeID
			Group By Sal.[FkEmployeeID], Sal.[SalaryOfMonth], Emp.[EmployeeName], Emp.[Designation]
			
		End
	End
END