-- Drop stored procedure if it already exists
If Exists ( Select *
            From   INFORMATION_SCHEMA.ROUTINES
            Where  SPECIFIC_SCHEMA = 'dbo'
            And	  SPECIFIC_NAME = 'usp_Get_MonthlySalarySheet' )
	
	Drop Procedure usp_Get_MonthlySalarySheet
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
CREATE PROCEDURE usp_Get_MonthlySalarySheet
      @rdtForMonth		datetime
AS
BEGIN
	
	Create Table #MonthlySalaryPaymentSheet(
					SalaryPaymentDate	datetime, 
					SalaryOfMonth		varchar(20),
					EmployeeID			int,
					EmployeeName		varchar(50),
					TotalSalary			money,
					PaidSalary			money,
					BalanceSalary		money)

	Insert Into #MonthlySalaryPaymentSheet
	exec usp_Get_PaidSalaryBalanceSheet @rdtForMonth

	Select	Max(SalaryPaymentDate) SalaryPaymentDate,
			Max(SalaryOfMonth) SalaryOfMonth,
			EmployeeName,
			Cast(Max(TotalSalary) as decimal(10,2)) TotalSalary,
			Cast(Sum(PaidSalary) as decimal(10,2)) PaidSalary,
			Cast(Min(BalanceSalary) as decimal(10,2)) BalanceSalary
	From	#MonthlySalaryPaymentSheet
	Group by EmployeeID,EmployeeName
	Order by EmployeeName
	
END