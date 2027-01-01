-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_SalaryWatcher')
	
	Drop Procedure usp_Get_SalaryWatcher
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_SalaryWatcher
Created By  : Raza us Samad (raza)
Created On  : Dec 25, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Get_SalaryWatcher
		@rdtSalaryOfMonth	datetime
AS
BEGIN

	Select	Emp.EmployeeName,
			Emp.Designation,
			TotalSalary.SalaryAmount,
			IsNull([PaidAmount].PaidSalaryAmount, 0) 'Paid Amount',
			(TotalSalary.SalaryAmount - IsNull([PaidAmount].PaidSalaryAmount, 0)) 'Balance',
			CONVERT(CHAR(4), @rdtSalaryOfMonth, 100) + CAST(YEAR(@rdtSalaryOfMonth) AS VARChar) 'Salary Of Month'
	From	Employee Emp

	Inner Join (-- get variable salary employees
				Select	OpSal.FkOperatorID as 'EmpID',OpSal.SalaryAmount,OpSal.SalaryOfMonth 'SalaryOfMonth', OpSal.SalaryOfMonth 'ValidFrom'
				From	Employee Emp2
				Inner Join OperatorSalary OpSal On OpSal.[FkOperatorID] = Emp2.[PkEmployeeID]
				Union
				-- get fixed salary employees
				Select	Sal.FkEmployeeID as 'EmpID',Sal.MonthlySalaryAmount,@rdtSalaryOfMonth as 'SalaryOfMonth', Sal.LastUpdatedDate 'ValidFrom'
				From	Employee Emp2
				Inner Join SalaryPaymentPolicyLine Sal On Sal.[FkEmployeeID] = Emp2.[PkEmployeeID]
				Inner Join SalaryPaymentPolicy Policy On Policy.[PkSalaryPaymentPolicyID] = Sal.[FkSalaryPaymentPolicyID]
				And		Policy.[IsImplemented] = 1 ) [TotalSalary]
							
				On TotalSalary.EmpID = Emp.[PkEmployeeID]

	Left Join (
				Select	Paid.FkEmployeeID,SUM(Paid.PaidSalaryAmount) 'PaidSalaryAmount'
				From	Employee Emp
				Inner Join SalaryPayment Paid On Paid.[FkEmployeeID] = Emp.[PkEmployeeID]
				Group By Paid.FkEmployeeID ) [PaidAmount]
				
				On [PaidAmount].FkEmployeeID = Emp.PkEmployeeID
	
	Where	Month(TotalSalary.SalaryOfMonth) = MONTH(@rdtSalaryOfMonth)
	And		Year(TotalSalary.SalaryOfMonth) = Year(@rdtSalaryOfMonth)
	And		Month(TotalSalary.ValidFrom) <= MONTH(@rdtSalaryOfMonth)
	And		Year(TotalSalary.ValidFrom) <= Year(@rdtSalaryOfMonth)
	
	
END