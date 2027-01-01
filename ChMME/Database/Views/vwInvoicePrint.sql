If Exists (Select *
           From   INFORMATION_SCHEMA.VIEWS
           Where  TABLE_NAME = 'vwInvoicePrint')
	
	Drop View vwInvoicePrint
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : vwCostCalculationPrint
Created By  : Raza us Samad (raza)
Created On  : Dec 25, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
Create View vwInvoicePrint
As
(
	SELECT	Inv.[InvoiceDate],Inv.[InvoiceNumber],
			O.[OrderNumber],P.[PartyName],D.[DesignNumber],D.[DesignName],
			Inv.[DeliveredSuits],Inv.[DeliveryInFabricLength],
			Cast(O.[OrderCost] as decimal(12,2)) as OrderCost,
			Cast(Inv.[InvoiceAmount] as decimal(12,2)) as InvoiceAmount
	From	Invoice AS Inv INNER JOIN			
			[Order] AS O ON O.PkOrderID = Inv.[FkOrderID] INNER JOIN
			[Party] AS P ON P.PkPartyID = O.[FkPartyID] INNER JOIN
			[Design] AS D ON D.[PkDesignID] = O.[FkDesignID]
)