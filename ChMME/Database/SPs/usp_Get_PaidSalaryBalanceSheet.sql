-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_PaidSalaryBalanceSheet')
	
	Drop Procedure usp_Get_PaidSalaryBalanceSheet
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_PaidSalaryBalanceSheet
Created By  : Raza us Samad (raza)
Created On  : Dec 25, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Get_PaidSalaryBalanceSheet
		@rdtSalaryOfMonth	datetime
AS
BEGIN

	Declare @iUsingPolicy int,
			@mTotalSalary money,
			@iEmpID int
			
	Set	@iEmpID = 0

	Select	@iUsingPolicy = PU.[FkPolicyID]
	From	PolicyUsage PU
	Where	MONTH(PU.[SalaryMonth]) = MONTH(@rdtSalaryOfMonth)
	And		YEAR(PU.[SalaryMonth]) = YEAR(@rdtSalaryOfMonth)

	If(@iUsingPolicy is Null)
		Select	@iUsingPolicy = Policy.[PkSalaryPaymentPolicyID] From SalaryPaymentPolicy Policy
		Where	[IsImplemented] = 1

	Select	EmpID, TotalSalary, 0 'PaidSalary', 0 'BalanceSalary'
	Into	#TotalSalary
	From
			(
				Select	Emp.[PkEmployeeID] 'EmpID', 
						Sal.[MonthlySalaryAmount] 'TotalSalary'
				From	Employee Emp
				Inner Join	SalaryPaymentPolicyLine Sal On Sal.[FkEmployeeID] = Emp.[PkEmployeeID]
				And		Sal.[FkSalaryPaymentPolicyID] = @iUsingPolicy
				
				Union All
				
				Select	OpSal.[FkOperatorID] 'EmpID', 
						Sum(OpSal.[SalaryAmount]) 'TotalSalary'
				From	Employee Emp
				Inner Join	OperatorSalary OpSal On OpSal.[FkOperatorID] = Emp.[PkEmployeeID]
				And		MONTH(OpSal.[SalaryOfMonth]) = MONTH(@rdtSalaryOfMonth)
				And		YEAR(OpSal.[SalaryOfMonth]) = YEAR(@rdtSalaryOfMonth)
				Group by OpSal.[FkOperatorID]
			) [tmp]
			
	;With CTE
	As
	(
		Select	Top(10000) 
				Paid.[SalaryPaymentDate],
				@rdtSalaryOfMonth SalaryOfMonth,
				Emp.[PkEmployeeID] EmpID,
				Emp.[EmployeeName],			
				ISNULL(Sal.[TotalSalary], 0) TotalSalary,
				ISNULL(Paid.[PaidSalaryAmount], 0) PaidSalary,
				(TotalSalary - PaidSalary) BalanceSalary
				
		From	Employee Emp
		Left Join #TotalSalary Sal On Sal.[EmpID] = Emp.[PkEmployeeID]
		Left Join 
				(
					Select	* From SalaryPayment
					Where	YEAR([SalaryOfMonth]) = YEAR(@rdtSalaryOfMonth)
					And		MONTH([SalaryOfMonth]) = MONTH(@rdtSalaryOfMonth)
				)[Paid]
				On	Paid.[FkEmployeeID] = Emp.[PkEmployeeID]
		Order By Emp.EmployeeName, Paid.SalaryPaymentDate Desc
	)


	Select	CTE.*
	Into	#SalaryPaymentSheet
	From	CTE

	;With CTE2
	As
	(
		Select	Top(10000)
				Sheet.[EmpID],
				Sheet.[SalaryPaymentDate],
				Sheet.[SalaryOfMonth],
				Sheet.[EmployeeName],
				Sheet.[TotalSalary],
				Sheet.[PaidSalary],
				Sheet.[BalanceSalary]
		From	#SalaryPaymentSheet Sheet
	)

	Update	CTE2
	Set		@mTotalSalary = Case When [EmpID] = @iEmpID Then [PaidSalary] + [BalanceSalary] Else [TotalSalary] End,
			[TotalSalary] = @mTotalSalary,
			@iEmpID = [EmpID]
			
	Select	Sheet.[SalaryPaymentDate],
			(Select SUBSTRING(CONVERT(VARCHAR(11), Sheet.[SalaryOfMonth], 113), 4, 8) AS [Mon YYYY]) SalaryOfMonth,
			Sheet.[EmpID],
			Sheet.[EmployeeName],
			Cast(Sheet.[TotalSalary] as decimal(10,2)) [TotalSalary],
			Cast(Sheet.[PaidSalary] as decimal(10,2)) [PaidSalary],
			Cast(Sheet.[BalanceSalary] as decimal(10,2)) [BalanceSalary]
			
	From	#SalaryPaymentSheet Sheet
	Order By Sheet.EmployeeName, Sheet.BalanceSalary Desc
	
END