-- Drop stored procedure if it already exists
If Exists ( Select *
            From   INFORMATION_SCHEMA.ROUTINES
            Where  SPECIFIC_SCHEMA = 'dbo'
            And	  SPECIFIC_NAME = 'usp_Get_Invoice' )
	
	Drop Procedure usp_Get_Invoice
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_EmployeeSalary
Created By  : Raza us Samad (raza)
Created On  : Jan 09, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

****************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Get_Invoice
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
	
		Select	I.[InvoiceNumber],O.[OrderNumber],P.[PartyName],I.[PkInvoiceID],I.[DeliveredSuits],I.[DeliveryInFabricLength],I.[InvoiceDate]
		From	[Invoice] I
		Inner Join	[Order] O	On O.[FkPartyID] = I.[FkOrderID]
		Inner Join	[Party] P	On P.[PkPartyID] = O.[FkPartyID]
		Where	(Convert(datetime, cast(I.[InvoiceDate] as CHAR(11))) >= @dtFromDate)
		And		(Convert(datetime, cast(I.[InvoiceDate] as CHAR(11))) <= @dtToDate)
		Order By I.[InvoiceDate] Desc
		
	End
	-- get this employee salary only
	Else
	Begin
	
		Select	I.[InvoiceNumber],O.[OrderNumber],P.[PartyName],I.[PkInvoiceID],I.[DeliveredSuits],I.[DeliveryInFabricLength],I.[InvoiceDate]
		From	[Invoice] I
		Inner Join	[Order] O	On O.[FkPartyID] = I.[FkOrderID]
		Inner Join	[Party] P	On P.[PkPartyID] = O.[FkPartyID]
		Where	(Convert(datetime, cast(I.[InvoiceDate] as CHAR(11))) >= @dtFromDate)
		And		(Convert(datetime, cast(I.[InvoiceDate] as CHAR(11))) <= @dtToDate)
		And		I.[InvoiceNumber] = @riInvoiceNumber
		Order By I.[InvoiceDate] Desc
		
	End
		
END