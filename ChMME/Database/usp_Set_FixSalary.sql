-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And    SPECIFIC_NAME = 'usp_Set_FixSalary')
      
      Drop Procedure [dbo].[usp_Set_FixSalary]

Set ANSI_NULLS ON
Go

SET QUOTED_IDENTIFIER ON
Go
/******************************************************************************************
*	WARNING: 		Auto-generated SP. Do not modify under any circumstances.
*******************************************************************************************
*
*	Procedure Name: 	usp_Set_FixSalary
*	Created By: 		Raza us Samad
*	Created On: 		Jan 15, 2012
*	Description: 		calculate fix salary for this month
*
*	Modification History:
*	Who			Date			Detail
*------------------------------------------------------------------------------------------
*
******************************************************************************************/
CREATE Procedure [dbo].[usp_Set_FixSalary]
	@rdtSalaryMonth		datetime
AS
BEGIN
	
	If Not Exists(	Select	1 From [Salary]
					Where	[FkEmployeeId] in ( Select	[PkEmployeeId]
												From	[Employee] tmp
												Where	[IsHelper] = 1 )												
					And		Month([SalaryMonth]) = Month(@rdtSalaryMonth)
					And		Year([SalaryMonth]) = Year(@rdtSalaryMonth)
					)
	Begin
		Insert	[Salary]([SalaryMonth], [SalaryAmount], [FkEmployeeId])
		Select	@rdtSalaryMonth, 8000, emp.[PkEmployeeId]
		From	[Employee] emp
		Where	emp.[PkEmployeeId] in ( Select	tmp.[PkEmployeeId]
										From	[Employee] tmp
										Where	tmp.[IsHelper] = 1 )
	End
END