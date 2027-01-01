-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_AllExpense')
	
	Drop Procedure dbo.usp_Get_AllExpense
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_AllExpense
Created By  : Raza us Samad (raza)
Created On  : Jan 09, 2011
Description : get Member info against LoginId
			  call by report generator
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE [dbo].[usp_Get_AllExpense]
		@rbFixExpenseOnly	bit,
		@rdtFromDate		datetime,
		@rdtToDate			datetime
AS
BEGIN
	Declare	@monthRange int
	
	-- count months difference
	Set @monthRange = DATEDIFF(Month, Convert(Date, @rdtFromDate), Convert(Date, @rdtToDate))
	
	-- get fix expense only
	If ( @rbFixExpenseOnly = 1 )
		Select * From [dbo].[udf_Get_FixExpense](@rdtFromDate, @rdtToDate)
	-- show all expenses
	Else
	Begin
		Declare @tempSal Table(salaryMonth datetime, employee varchar(50), amount money)
		
		-- get all employees salary during this range
		-- and store as temp
		Insert	@tempSal
		Exec	[dbo].[usp_Get_EmployeeSalary] -1, @rdtFromDate, @rdtToDate
		
		-- get all fix expense
		-- get all employee salary
		-- union them and then show
		Select * From [dbo].[udf_Get_FixExpense](@rdtFromDate, @rdtToDate)		
		Union All		
		Select	tmp.[salaryMonth] as ExpenseMonth, tmp.[employee] as ExpenseName, tmp.[amount] as ExpenseAmount
		From	@tempSal as tmp		
		Order By ExpenseMonth, ExpenseName
	End		
END