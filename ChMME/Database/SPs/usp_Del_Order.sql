-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Del_Order')
	
	Drop Procedure usp_Del_Order
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Del_Order
Created By  : Raza us Samad (raza)
Created On  : Dec 25, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Del_Order
		@riPkOrderID	int
AS
BEGIN
	
	Declare @iReseed int
	
	If Exists ( Select	1	From	Invoice Inv
				Where	Inv.[FkOrderID] = @riPkOrderID )
	Begin
		RaisError('This Order has been Invoiced.',16,1)
		Return
	End

	Delete	From [Order]
	Where	[PkOrderID] = @riPkOrderID
	
	Set @iReseed = @riPkOrderID - 1	
	DBCC CHECKIDENT([SalaryPayment], RESEED, @iReseed)
	
END