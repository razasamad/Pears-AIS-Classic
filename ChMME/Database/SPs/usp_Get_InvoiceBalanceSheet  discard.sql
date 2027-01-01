-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_InvoiceBalanceSheet')
	
	Drop Procedure usp_Get_InvoiceBalanceSheet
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
CREATE PROCEDURE usp_Get_InvoiceBalanceSheet
		@rvcOrderNum	varchar(50)
AS
BEGIN

	Declare @totalBalance money,
			@totalAmount money
			
	Set		@totalAmount = 0

	-- get all fixed values into a temp table
	Select	Ord.OrderNumber, Inv.InvoiceNumber, Inv.InvoiceDate, Ord.OrderCost, Inv.InvoiceAmount, cast(0 as money) Balance
	Into	#InvoiceBalance
	From	Invoice Inv
	Inner Join [Order] Ord On Ord.[PkOrderID] = Inv.[FkOrderID]
	Where	Ord.OrderNumber = @rvcOrderNum

	-- set TotalBalance to TotalAmount
	-- for running values calculation
	Select	@totalBalance = Ord.OrderCost
	From	[Order] Ord
	Where	Ord.OrderNumber = @rvcOrderNum
	
	
	-- recursive query
	-- get desired result
	;With CTE
	As
	(
		Select Top(2147483647) -- Select upto max length of INT (because CTE must requires TOP clause)
				OrderNumber, InvoiceNumber, InvoiceDate, OrderCost, InvoiceAmount, Balance
		From	#InvoiceBalance
	)

	-- update recursive query result row-by-row
	Update	CTE
	Set		@totalAmount = OrderCost = @totalBalance,
			@totalBalance = Balance = @totalAmount - InvoiceAmount
			
	
	-- get desired result
	Select	InvoiceNumber,
			OrderNumber,
			OrderNumber,
			InvoiceDate,
			Cast(OrderCost as decimal(10,2)) OrderCost,
			Cast(InvoiceAmount as decimal(10,2)) InvoiceAmount,
			Cast(Balance as decimal(10,2)) Balance
	From	#InvoiceBalance
	Order by InvoiceDate Desc, InvoiceNumber Desc
	
END