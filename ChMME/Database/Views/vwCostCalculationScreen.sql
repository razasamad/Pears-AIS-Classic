If Exists (Select *
           From   INFORMATION_SCHEMA.VIEWS
           Where  TABLE_NAME = 'vwCostCalculation')
	
	Drop View dbo.vwCostCalculation
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_Member
Created By  : Raza us Samad (raza)
Created On  : Dec 25, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
Create View vwCostCalculation
As
(
	SELECT	P.[ConeConsumptionCost],P.[ZariConsumptionCost],P.[SequenceConsumptionCost],P.[ConePurchasePrice],P.[ZariPurchasePrice],
			P.[SequncePurchasePrice],P.[TotalConsumedCone],P.[ProductionDate],P.[TotalStitch],P.[MachineNumber],P.[ZariQty],P.[SequenceQty],
			(100 - P.[ZariQty]) as 'ThreadQty',
			D.[DesignName], D.[DesignNumber],O.[StitchQuantity],P.[ProductionNumber]
	From	Production P
	Inner Join [Order]  O On O.PkOrderID = P.FkOrderID
	Inner Join [Design] D On D.PkDesignID = O.FkDesignID
)