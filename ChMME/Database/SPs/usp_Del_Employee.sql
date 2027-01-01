-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Del_Employee')
	
	Drop Procedure usp_Del_Employee
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Del_Employee
Created By  : Raza us Samad (raza)
Created On  : Dec 25, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Del_Employee
		@riEmployeeID	int
AS
BEGIN
	
	Declare @iReseed int
	
	Begin Try
		Delete	From [Employee]
		Where	[PkEmployeeID] = @riEmployeeID
	End Try
	Begin Catch
		RaisError('This Employee is being in used within system.',16,1)
		Return
	End Catch
	
	Set @iReseed = @riEmployeeID - 1	
	DBCC CHECKIDENT([SalaryPayment], RESEED, @iReseed)
	
END