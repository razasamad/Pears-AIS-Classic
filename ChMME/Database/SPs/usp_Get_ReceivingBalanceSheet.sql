-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_ReceivingBalanceSheet')
	
	Drop Procedure usp_Get_ReceivingBalanceSheet
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_InvoiceBalanceSheet
Created By  : Raza us Samad (raza)
Created On  : Dec 25, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Get_ReceivingBalanceSheet
		@rvcInvoiceNum	varchar(50)
AS
BEGIN

	Declare @totalBalance money,
			@totalAmount money
			
	Set		@totalAmount = 0

	-- get all fixed values into a temp table
	Select	Inv.InvoiceNumber, Paid.ReceivingDate, Inv.InvoiceAmount, Paid.ReceivedAmount, cast(0 as money) Balance
	Into	#ReceivingBal
	From	ReceivePayment Paid
	Inner Join Invoice Inv On Inv.[PkInvoiceID] = Paid.[FkInvoiceID]
	Where	Inv.InvoiceNumber = @rvcInvoiceNum

	-- set TotalBalance to TotalAmount
	-- for running values calculation
	Select	@totalBalance = Inv.InvoiceAmount
	From	Invoice Inv
	Where	Inv.InvoiceNumber = @rvcInvoiceNum
	
	
	-- recursive query
	-- get desired result
	;With CTE
	As
	(
		Select Top(2147483647) -- Select upto max length of INT (because CTE must requires TOP clause)
				InvoiceNumber,ReceivingDate, InvoiceAmount, ReceivedAmount, Balance
		From	#ReceivingBal	
		Order by ReceivingDate
	)

	-- update recursive query result row-by-row
	Update	CTE
	Set		@totalAmount = InvoiceAmount = @totalBalance,
			@totalBalance = Balance = @totalAmount - ReceivedAmount
			
	
	-- get desired result
	Select	ReceivingDate,
			InvoiceNumber,
			Cast(InvoiceAmount as decimal(10,2)) InvoiceAmount,
			Cast(ReceivedAmount as decimal(10,2)) ReceivedAmount,
			Cast(Balance as decimal(10,2)) Balance
	From	#ReceivingBal
	Order by ReceivingDate Desc
		
END