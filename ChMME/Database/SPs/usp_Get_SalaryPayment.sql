-- Drop stored procedure if it already exists
If Exists ( Select *
            From   INFORMATION_SCHEMA.ROUTINES
            Where  SPECIFIC_SCHEMA = 'dbo'
            And	  SPECIFIC_NAME = 'usp_Get_SalaryPayment' )
	
	Drop Procedure usp_Get_SalaryPayment
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_MonthlySalarySheet
Created By  : Raza us Samad (raza)
Created On  : Jan 09, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

****************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Get_SalaryPayment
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
	
		Select	Paid.PkSalaryPaymentID, Paid.[SalaryOfMonth] as 'SalaryOfMonth',
				Emp.[EmployeeName] + ' (' + cast(Emp.[Designation] as CHAR(2)) + ')' as 'EmployeeName',
				Cast(Paid.[PaidSalaryAmount] as decimal(10,2)) 'PaidSalaryAmount',
				Cast(Paid.[TotalBalance] as decimal(10,2)) 'TotalBalance',
				Paid.[SalaryPaymentDate]
		From	[Employee] Emp
		Inner Join [SalaryPayment] Paid	On Paid.[FkEmployeeID] = Emp.[PkEmployeeID]
		Where	Emp.[PkEmployeeId] = Paid.[FkEmployeeId]		
		And		(Convert(datetime, cast(Paid.[SalaryOfMonth] as CHAR(11))) >= @dtFromDate)
		And		(Convert(datetime, cast(Paid.[SalaryOfMonth] as CHAR(11))) <= @dtToDate)
		
		Order By [EmployeeName]
		
	End
	
	-- get this employee salary only
	Else
	Begin
			
		Select	Paid.PkSalaryPaymentID, Paid.[SalaryOfMonth] as 'SalaryOfMonth',
				Emp.[EmployeeName] + ' (' + cast(Emp.[Designation] as CHAR(2)) + ')' as 'EmployeeName',
				Cast(Paid.[PaidSalaryAmount] as decimal(10,2)) 'PaidSalaryAmount',
				Cast(Paid.[TotalBalance] as decimal(10,2)) 'TotalBalance',
				Paid.[SalaryPaymentDate]
		From	[Employee] Emp
		Inner Join [SalaryPayment] Paid	On Paid.[FkEmployeeID] = Emp.[PkEmployeeID]
		Where	Emp.[PkEmployeeId] = Paid.[FkEmployeeId]		
		And		(Convert(datetime, cast(Paid.[SalaryOfMonth] as CHAR(11))) >= @dtFromDate)
		And		(Convert(datetime, cast(Paid.[SalaryOfMonth] as CHAR(11))) <= @dtToDate)
		And		Emp.[PkEmployeeID] = @riEmployeeID
		Order By Emp.[EmployeeName]
		
	End
END