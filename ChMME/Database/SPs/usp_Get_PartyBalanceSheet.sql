-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_PartyBalanceSheet')
	
	Drop Procedure usp_Get_PartyBalanceSheet
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_PartyBalanceSheet
Created By  : Raza us Samad (raza)
Created On  : Dec 25, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Get_PartyBalanceSheet
		@riPartyDesignID	int
AS
BEGIN

	Declare	@mOrderBalance money,	-- Current Order Balance
			@mRemOrder money,		-- Remaining Order = Last Order Balance
			@mNetOrderCost money,	-- OrderCost + Remaining Cost
			@mAccOrderCost money,	-- Accumulated Order Cost. = Sum of all Order Cost
			
			@mAccInvoiceAmt money,
			
			@mBalance money,
			@mAccRcvAmt money
			
						
	Set		@mOrderBalance = 0
	Set		@mAccOrderCost = 0
	Set		@mAccInvoiceAmt = 0
	
	Set		@mBalance = 0
	Set		@mAccRcvAmt = 0



	-- get all fixed values into a temp table
	Select	Ord.[OrderNumber],Ord.[OrderCost], cast(0 as money) RemOrder, cast(0 as money) NetOrderCost, cast(0 as money) AccOrderCost
			, Inv.[InvoiceNumber],Inv.[InvoiceAmount], cast(0 as money) AccInvoiceAmt
			, cast(0 as money) OrderBalance
			, Paid.[ReceivingNumber],Paid.[ReceivedAmount], cast(0 as money) Balance, cast(0 as money) AccRcvAmt
			, (
				Select	
						Case
							When Ord.[OrderDate] is Null And Inv.[InvoiceDate] is Null Then Paid.[ReceivingDate]
							When Ord.[OrderDate] is Null And Paid.[ReceivingDate] is Null Then Inv.[InvoiceDate]
							When Paid.[ReceivingDate] is Null And Inv.[InvoiceDate] is Null Then Ord.[OrderDate]
						End		
			) 'ProcessDate'
	Into	#PartyBalance
	From	PartyBalance PB
	
	Left Join [Order] Ord	On Ord.[PkOrderID] = PB.[FkOrderID]
	Left Join [Invoice] Inv	On Inv.[PkInvoiceID] = PB.[FkInvoiceID]	
	Left Join [ReceivePayment] Paid	On Paid.[PkReceivePaymentID] = PB.[FkReceivePaymentID]
	
	Where	PB.[FkPartyDesignID] = @riPartyDesignID
	Order By PB.[PkPartyBalanceID]
	
	
	-- recursive query
	-- get desired result
	;With CTE
	As
	(
		Select Top(2147483647)
				ProcessDate
				, OrderNumber, OrderCost, RemOrder, NetOrderCost, AccOrderCost
				, InvoiceNumber, InvoiceAmount, AccInvoiceAmt
				, OrderBalance
				, ReceivingNumber, ReceivedAmount, Balance, AccRcvAmt
				
		From	#PartyBalance
	)

	-- update recursive query result row-by-row
	Update	CTE
	Set		@mRemOrder = IsNull(@mOrderBalance,0)			
			, @mNetOrderCost = [OrderCost] + @mRemOrder									-- Calculation
			, @mAccOrderCost = IsNull(@mAccOrderCost,0) + IsNull(@mNetOrderCost,0)		--
			, [RemOrder] = @mRemOrder
			, [NetOrderCost] = IsNull(@mNetOrderCost,0)
			, [AccOrderCost] = IsNull(@mAccOrderCost,0)
			
			, @mAccInvoiceAmt = IsNull(@mAccInvoiceAmt,0) + IsNull([InvoiceAmount],0)	-- Calculation
			, @mOrderBalance = IsNull(@mAccOrderCost,0) - IsNull(@mAccInvoiceAmt,0)		--
			, [AccInvoiceAmt] = IsNull(@mAccInvoiceAmt,0) 
			, [OrderBalance] = IsNull(@mOrderBalance,0) 
			
			, @mBalance = IsNull(@mAccInvoiceAmt,0) - IsNull(@mAccRcvAmt,0)				-- Calculation
			, @mAccRcvAmt = IsNull(@mAccRcvAmt,0) + IsNull([ReceivedAmount],0)			--
			, [Balance] = IsNull(@mBalance,0)
			, [AccRcvAmt] = IsNull(@mAccRcvAmt,0)
			
	
	
	-- get desired result
	Select	Cast(ProcessDate as varchar(11)) 'ProcessDate'
			, OrderNumber
			, Cast(OrderCost as decimal(10,2)) 'OrderCost'
			, Cast(RemOrder as decimal(10,2)) 'RemOrder'
			, Cast(NetOrderCost as decimal(10,2)) 'NetOrderCost'
			, Cast(AccOrderCost as decimal(10,2)) 'AccOrderCost'
			, InvoiceNumber
			, Cast(InvoiceAmount as decimal(10,2)) 'InvoiceAmount'
			, Cast(AccInvoiceAmt as decimal(10,2)) 'AccInvoiceAmt'
			, Cast(OrderBalance as decimal(10,2)) 'OrderBalance'
			, ReceivingNumber
			, Cast(ReceivedAmount as decimal(10,2)) 'ReceivingAmount'
			, Cast(Balance as decimal(10,2)) 'Balance'
			, Cast(AccRcvAmt as decimal(10,2)) 'AccRcvAmt'
			
	From	#PartyBalance
	
	Order by ProcessDate
	
END
