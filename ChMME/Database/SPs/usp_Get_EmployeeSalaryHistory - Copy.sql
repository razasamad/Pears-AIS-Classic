-- Drop stored procedure if it already exists
If Exists ( Select *
            From   INFORMATION_SCHEMA.ROUTINES
            Where  SPECIFIC_SCHEMA = 'dbo'
            And	  SPECIFIC_NAME = 'usp_Get_EmployeeSalaryHistory' )
	
	Drop Procedure usp_Get_EmployeeSalaryHistory
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_EmployeeSalaryHistory
Created By  : Raza us Samad (raza)
Created On  : Jan 09, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

****************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Get_EmployeeSalaryHistory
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

	-- get all employee salary payment
	If @riEmployeeID <= 0
	Begin
		Select	Sal.PkOperatorSalaryID, Sal.[SalaryOfMonth] as 'SalaryOfMonth',
				Emp.[EmployeeName] + ' (' + cast(Emp.[Designation] as CHAR(2)) + ') -' +
					Case	When Sal.IsHeadCount42 = 1 Then ' 42 Heads'
							Else ' 21 Heads'
					End  as 'EmployeeName',
					Sal.[SalaryAmount] as 'PaidSalaryAmount'
		From	[Employee] Emp
		Inner Join [OperatorSalary] Sal	On Sal.[FkOperatorID] = Emp.[PkEmployeeID]
		Where	(Convert(datetime, cast(Sal.[SalaryOfMonth] as CHAR(11))) >= @dtFromDate)
		And		(Convert(datetime, cast(Sal.[SalaryOfMonth] as CHAR(11))) <= @dtToDate)
		
		Union All		
		
		Select	Sal.PkSalaryPaymentID, Sal.[SalaryOfMonth] as 'SalaryOfMonth',
				Emp.[EmployeeName] + ' (' + cast(Emp.[Designation] as CHAR(2)) + ')' as 'EmployeeName',
				Sal.[PaidSalaryAmount] as 'PaidSalaryAmount'
		From	[Employee] Emp
		Inner Join [SalaryPayment] Sal	On Sal.[FkEmployeeID] = Emp.[PkEmployeeID]
		Where	Emp.[PkEmployeeId] = Sal.[FkEmployeeId]		
		And		(Convert(datetime, cast(Sal.[SalaryOfMonth] as CHAR(11))) >= @dtFromDate)
		And		(Convert(datetime, cast(Sal.[SalaryOfMonth] as CHAR(11))) <= @dtToDate)
		
		Order By [EmployeeName]
	End
	-- get this employee salary only
	Else
	Begin
		Declare @empType varchar(50)
		
		Select  @empType = Emp.[Designation]
		From	[Employee] Emp
		Where	Emp.[PkEmployeeID] = @riEmployeeID
	
		If(@empType = 'operator')
		Begin
		
			Select	Sal.PkOperatorSalaryID, Sal.[SalaryOfMonth] as 'SalaryOfMonth',
					Emp.[EmployeeName] + ' (' + cast(Emp.[Designation] as CHAR(2)) + ') -' +
						Case	When Sal.IsHeadCount42 = 1 Then ' 42 Heads'
								Else ' 21 Heads'
						End  as 'EmployeeName',
						Sal.[SalaryAmount] as 'PaidSalaryAmount'
			From	[Employee] Emp
			Inner Join [OperatorSalary] Sal	On Sal.[FkOperatorID] = Emp.[PkEmployeeID]
			Where	Emp.[PkEmployeeId] = Sal.[FkOperatorID]
			And		(Convert(datetime, cast(Sal.[SalaryOfMonth] as CHAR(11))) >= @dtFromDate)
			And		(Convert(datetime, cast(Sal.[SalaryOfMonth] as CHAR(11))) <= @dtToDate)			
			Order By Emp.[EmployeeName]
			
		End
		Else
		Begin
					
			Select	Sal.PkSalaryPaymentID, Sal.[SalaryOfMonth] as 'SalaryOfMonth',
					Emp.[EmployeeName] + ' (' + cast(Emp.[Designation] as CHAR(2)) + ')' as 'EmployeeName',
					Sal.[PaidSalaryAmount] as 'PaidSalaryAmount'
			From	[Employee] Emp
			Inner Join [SalaryPayment] Sal	On Sal.[FkEmployeeID] = Emp.[PkEmployeeID]
			Where	Emp.[PkEmployeeId] = Sal.[FkEmployeeId]		
			And		(Convert(datetime, cast(Sal.[SalaryOfMonth] as CHAR(11))) >= @dtFromDate)
			And		(Convert(datetime, cast(Sal.[SalaryOfMonth] as CHAR(11))) <= @dtToDate)
			And		Emp.[PkEmployeeID] = @riEmployeeID
			Order By Emp.[EmployeeName]
			
		End
	End
END