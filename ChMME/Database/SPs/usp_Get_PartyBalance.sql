-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_PartyBalance')
	
	Drop Procedure usp_Get_PartyBalance
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_PartyBalance
Created By  : Raza us Samad (raza)
Created On  : Dec 25, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Get_PartyBalance
		@rvcPartyName		varchar(50),
		@riPartyDesignID	int,
		@riPartyID			int
AS
BEGIN

	Select	Pty.[PartyName]
			, Dgn.[DesignName]
			, Dgn.[DesignNumber]
			, PD.[CostPerMStitches] 'Rate'
			, Odr.[OrderNumber]
			, Cast(Odr.[OrderCost] as decimal(18,2)) 'Order Cost'
			, Inv.[InvoiceNumber]
			, Cast(Inv.[InvoiceAmount] as decimal(18,2)) 'Invoice Amount'
			, Rcv.[ReceivingNumber]
			, Cast(Rcv.[ReceiveAmount] as decimal(18,2)) 'Receive Amount'
			, PB.[ProcessDate]
	From	[PartyBalance] PB
	
	Inner Join	[PartyDesign] PD On PD.PkPartyDesignID = PB.FkPartyDesignID
	Inner Join	Party Pty On Pty.PkPartyID = PD.FkPartyID
	Inner Join	Design Dgn On Dgn.PkDesignID = PD.FkDesignID
	
	Left Join	[Order] Odr On Odr.[PkOrderID] = PB.[FkOrderID]
	Left Join	[Invoice] Inv On Inv.[PkInvoiceID] = PB.[FkInvoiceID]
	Left Join	
			(
				Select	RP.[ReceivingNumber], RPL.[ReceiveAmount], RPL.[PkReceivePaymentLinesID]
				From	[ReceivePayment] RP
				Inner Join	[ReceivePaymentLines] RPL	On RPL.[FkReceivePaymentID] = RP.[PkReceivePaymentID]				
			)
			[Rcv] On [Rcv].[PkReceivePaymentLinesID] = PB.[FkReceivePaymentLinesID]
			
	Where	(@riPartyDesignID = 0 Or PD.[PkPartyDesignID] = @riPartyDesignID)
	And		(@riPartyID = 0 Or PD.[FkPartyID] = @riPartyID)
	And		(@rvcPartyName = '' Or Pty.PartyName like '%' + @rvcPartyName + '%')
	
	Order By PB.[ProcessDate]
	
END