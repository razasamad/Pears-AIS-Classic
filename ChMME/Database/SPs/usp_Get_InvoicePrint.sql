-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_InvoicePrint')
	
	Drop Procedure usp_Get_InvoicePrint
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_InvoicePrint
Created By  : Raza us Samad (raza)
Created On  : Dec 25, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Get_InvoicePrint
      @rvcInvoiceNum	varchar(50)
AS
BEGIN

	Select	Pty.[PartyName]
		  , '00' + Pty.[PkPartyID] as 'Party #'
		  
		  , Inv.[InvoiceDate]
		  , Inv.[InvoiceNumber]
		  , Inv.[InvoiceAmount]
		  
		  , Dgn.[DesignName]
		  , Dgn.[DesignNumber]
		  
		  -- Delivery Cost Lines
		  , Inv.[BackDeliveredCost]
		  , Inv.[DamanDeliveredCost]
		  , Inv.[DopattaDeliveredCost]
		  , Inv.[FrontDeliveredCost]
		  , Inv.[GalaDeliveredCost]
		  
		  -- Delivery Yard Lines
		  , Inv.[BackDeliveredYards]
		  , Inv.[DamanDeliveredYards]
		  , Inv.[DopattaDeliveredYards]
		  , Inv.[FrontDeliveredYards]
		  , Inv.[GalaDeliveredYards]
		  
		  -- Delivery Rate Lines
		  , ( PtyDgn.[CostPerMStitches] / 1000  ) * Odr.[BackStitch]	'BackStitchRate'
		  , ( PtyDgn.[CostPerMStitches] / 1000  ) * Odr.[DamanStitch]	'DamanStitchRate'
		  , ( PtyDgn.[CostPerMStitches] / 1000  ) * Odr.[DopattaStitch]	'DopattaStitchRate'
		  , ( PtyDgn.[CostPerMStitches] / 1000  ) * Odr.[FrontStitch]	'FrontStitchRate'
		  , ( PtyDgn.[CostPerMStitches] / 1000  ) * Odr.[GalaStitch]	'GalaStitchRate'
		  
		  -- Ordered Stitch Lines
		  , Odr.[BackStitch]
		  , Odr.[DamanStitch]
		  , Odr.[DopattaStitch]
		  , Odr.[FrontStitch]
		  , Odr.[GalaStitch]
		  
	From	[Invoice] Inv
	
	Inner Join [PartyBalance] PtyBal On PtyBal.[FkInvoiceID] = Inv.[PkInvoiceID]
	Inner Join [PartyDesign] PtyDgn	On	PtyDgn.[PkPartyDesignID] = PtyBal.[FkPartyDesignID]
	Inner Join [Party] Pty	On	Pty.[PkPartyID] = PtyDgn.[FkPartyID]
	Inner Join [Design] Dgn	On	Dgn.[PkDesignID] = PtyDgn.[FkDesignID]
	Inner Join [Order] Odr	On	Odr.[PkOrderID] = Inv.[FkOrderID]
	
	Where	Inv.[InvoiceNumber] = @rvcInvoiceNum
	
END