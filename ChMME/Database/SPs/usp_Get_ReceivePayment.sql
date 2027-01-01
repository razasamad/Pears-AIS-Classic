-- Drop stored procedure if it already exists
If Exists ( Select *
            From   INFORMATION_SCHEMA.ROUTINES
            Where  SPECIFIC_SCHEMA = 'dbo'
            And	  SPECIFIC_NAME = 'usp_Get_ReceivePayment' )
	
	Drop Procedure usp_Get_ReceivePayment
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_ReceivePayment
Created By  : Raza us Samad (raza)
Created On  : Jan 09, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

****************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Get_ReceivePayment
	  @riInvoiceNumber	varchar(10),
      @rdtFromDate		datetime,
      @rdtToDate		datetime
AS
BEGIN
	-- get only date part from DateTime
	-- Convert(datetime, cast(@rdtToDate as char(11)))
	
	Declare @dtFromDate datetime,
			@dtToDate datetime

	Set		@dtFromDate = Convert(datetime, cast(@rdtFromDate as char(11)))
	Set		@dtToDate = Convert(datetime, cast(@rdtToDate as char(11)))
	
	
	-- get all employee expense
	If @riInvoiceNumber = ''
	Begin
	
		Select	RP.[PkReceivePaymentID],I.[InvoiceNumber],O.[OrderNumber],P.[PartyName],
				Cast(RP.[ReceivedAmount] as decimal(10,2)) 'ReceivedAmount',
				RP.[ReceivingDate],
				Cast(RP.[ReceivingBalance] as decimal(10,2)) 'ReceivingBalance'
		From	[ReceivePayment] RP
		Inner Join	[Invoice] I	On I.[PkInvoiceID] = RP.[FkInvoiceID]
		Inner Join	[Order] O	On O.[PkOrderID] = I.[FkOrderID]
		Inner Join	[Party] P	On P.[PkPartyID] = O.[FkPartyID]
		Where	(Convert(datetime, cast(RP.[ReceivingDate] as CHAR(11))) >= @dtFromDate)
		And		(Convert(datetime, cast(RP.[ReceivingDate] as CHAR(11))) <= @dtToDate)
		Order By P.[PartyName]
		
	End
	-- get this invoice payment only
	Else
	Begin
	
		Select	RP.[PkReceivePaymentID],I.[InvoiceNumber],O.[OrderNumber],P.[PartyName],
				Cast(RP.[ReceivedAmount] as decimal(10,2)) 'ReceivedAmount',
				RP.[ReceivingDate],
				Cast(RP.[ReceivingBalance] as decimal(10,2)) 'ReceivingBalance'
		From	[ReceivePayment] RP
		Inner Join	[Invoice] I	On I.[PkInvoiceID] = RP.[FkInvoiceID]
		Inner Join	[Order] O	On O.[PkOrderID] = I.[FkOrderID]
		Inner Join	[Party] P	On P.[PkPartyID] = O.[FkPartyID]
		Where	I.[InvoiceNumber] = @riInvoiceNumber
		Order By P.[PartyName]
		
	End
		
END