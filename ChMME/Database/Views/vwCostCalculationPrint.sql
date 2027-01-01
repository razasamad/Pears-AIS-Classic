If Exists (Select *
           From   INFORMATION_SCHEMA.VIEWS
           Where  TABLE_NAME = 'vwCostCalculationPrint')
	
	Drop View dbo.vwCostCalculationPrint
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
Create View vwCostCalculationPrint
As
(
	SELECT	Pro.ProductionDate, Pro.ProductionNumber, Pro.MachineNumber, 
			Case When Pro.Shift = 0 Then 'Day' Else 'Night' End as Shift, Pro.HeadOff,
			D.DesignNumber,D.DesignName,O.StitchQuantity as DesignStitch,Pro.DesignDescription,
			Pro.ZariPurchasePrice,Pro.ConePurchasePrice,Pro.SequncePurchasePrice,
			Pro.ZariQty,(100 - Pro.ZariQty) AS ThreadQty, Pro.SequenceQty,
			Pro.ZariConsumptionCost, Pro.ConeConsumptionCost, Pro.SequenceConsumptionCost,
			Pro.TotalYardsPrint
	From	Production AS Pro INNER JOIN
			[Order] AS O ON O.PkOrderID = Pro.FkOrderID INNER JOIN
			[Design] AS D ON D.[PkDesignID] = O.[FkDesignID]
)