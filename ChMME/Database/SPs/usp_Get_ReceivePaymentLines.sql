-- Drop stored procedure if it already exists
If Exists ( Select *
            From   INFORMATION_SCHEMA.ROUTINES
            Where  SPECIFIC_SCHEMA = 'dbo'
            And	  SPECIFIC_NAME = 'usp_Get_ReceivePaymentLines' )
	
	Drop Procedure usp_Get_ReceivePaymentLines
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_ReceivePaymentLines
Created By  : Raza us Samad (raza)
Created On  : Jan 09, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

****************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Get_ReceivePaymentLines
	  @riPartyID	int
AS
BEGIN

	Select	PD.[PkPartyDesignID],
			D.[DesignName] 'D-Name', D.[DesignNumber] 'Design #',
			Cast(PD.[CostPerMStitches] as decimal(6,2)) 'Rate',
			Cast(cast(Sum(IsNull(Inv.[InvoiceAmount],0)) as varchar(20)) as decimal(18,2)) 'Invoice Amount',
			(
				Cast(cast(Sum(IsNull(Inv.[InvoiceAmount],0)) as varchar(20)) as decimal(18,2)) -
				Cast(cast(Sum(IsNull(Paid.[ReceiveAmount],0)) as varchar(20)) as decimal(18,2))
			) 'Invoice Balance'
	
	From	PartyBalance PB
	
	Inner Join	PartyDesign PD	On PD.[PkPartyDesignID] = PB.[FkPartyDesignID]
	Inner Join	Party Pty	On Pty.[PkPartyID] = PD.[FkPartyID]
	Inner Join	Design D	On D.[PkDesignID] = PD.[FkDesignID]
	Left Join	Invoice Inv	On Inv.[PkInvoiceID] = PB.[FkInvoiceID]
	Left Join
				(
					Select	RPL.PkReceivePaymentLinesID, RPL.ReceiveAmount
					From	ReceivePaymentLines RPL
					Inner Join ReceivePayment RP	On RP.[PkReceivePaymentID] = RPL.[FkReceivePaymentID]
				)[Paid]
				On	Paid.PkReceivePaymentLinesID = PB.FkReceivePaymentLinesID
				
	Where	Pty.[PkPartyID] = @riPartyID
	Group By PD.[PkPartyDesignID], D.[DesignName], D.[DesignNumber], PD.[CostPerMStitches]
		
END