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
Module      : usp_Get_Invoice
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
	
	If(@rdtFromDate is Null Or @rdtToDate is Null)
	Begin
		Set		@dtFromDate = ISNULL(@rdtFromDate, '')
		Set		@dtToDate = ISNULL(@rdtToDate, '')
	End
	Else
	Begin
		Set		@dtFromDate = Convert(datetime, cast(@rdtFromDate as char(11)))
		Set		@dtToDate = Convert(datetime, cast(@rdtToDate as char(11)))
	End

	-- get all invoices
	If @riInvoiceNumber = ''
	Begin
	
		Select	Inv.[PkInvoiceID]
			  , Inv.[InvoiceNumber], Inv.[InvoiceDate], Inv.[FkPartyDesignID], Inv.[FkOrderID],	Pty.[PartyName]
			  , Inv.[BackDeliveredYards], Inv.[BackDeliveredCost]
			  , Inv.[DamanDeliveredCost], Inv.[DamanDeliveredYards]
			  , Inv.[DopattaDeliveredCost], Inv.[DopattaDeliveredYards]
			  , Inv.[FrontDeliveredCost],Inv.[FrontDeliveredYards]
			  , Inv.[GalaDeliveredCost],Inv.[GalaDeliveredYards]
			  , Cast(Inv.[InvoiceAmount] as decimal(12,2)) as InvoiceAmount
			  
		From	[Invoice] Inv
		Inner Join	[PartyDesign] PD	On PD.[PkPartyDesignID] = Inv.[FkPartyDesignID]
		Inner Join	[Party] Pty	On Pty.[PkPartyID] = PD.[FkPartyID]
		
		Where	(@dtFromDate = '' Or Convert(datetime, cast(Inv.[InvoiceDate] as CHAR(11))) >= @dtFromDate)
		And		(@dtToDate = '' Or Convert(datetime, cast(Inv.[InvoiceDate] as CHAR(11))) <= @dtToDate)
		
		Order By Inv.[InvoiceDate] Desc
		
	End
	-- get this invoice only
	Else
	Begin						
	
		Select	Inv.[PkInvoiceID]			
			  , Inv.[InvoiceNumber], Inv.[InvoiceDate], Inv.[FkPartyDesignID], Inv.[FkOrderID],	Pty.[PartyName]
			  , Inv.[BackDeliveredYards], Inv.[BackDeliveredCost]
			  , Inv.[DamanDeliveredCost], Inv.[DamanDeliveredYards]
			  , Inv.[DopattaDeliveredCost], Inv.[DopattaDeliveredYards]
			  , Inv.[FrontDeliveredCost],Inv.[FrontDeliveredYards]
			  , Inv.[GalaDeliveredCost],Inv.[GalaDeliveredYards]
			  , Cast(Inv.[InvoiceAmount] as decimal(12,2)) as InvoiceAmount
			  
		From	[Invoice] Inv		
		Inner Join	[PartyDesign] PD	On PD.[PkPartyDesignID] = Inv.[FkPartyDesignID]
		Inner Join	[Party] Pty	On Pty.[PkPartyID] = PD.[FkPartyID]
		
		Where	(@dtFromDate = '' Or Convert(datetime, cast(Inv.[InvoiceDate] as CHAR(11))) >= @dtFromDate)
		And		(@dtToDate = '' Or Convert(datetime, cast(Inv.[InvoiceDate] as CHAR(11))) <= @dtToDate)
		And		Inv.[InvoiceNumber] like @riInvoiceNumber + '%'
		
		Order By Inv.[InvoiceDate] Desc
		
	End

END