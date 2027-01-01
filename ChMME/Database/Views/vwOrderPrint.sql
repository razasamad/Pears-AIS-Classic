If Exists (Select *
           From   INFORMATION_SCHEMA.VIEWS
           Where  TABLE_NAME = 'vwOrderPrint')
	
	Drop View vwOrderPrint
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
Create View vwOrderPrint
As
(
	SELECT	O.[OrderDate], O.[OrderNumber], P.[PartyName], F.[FabricName], O.[FabricLength], D.[DesignNumber], D.[DesignName], O.[FabricColorQty],
			O.[DesignDescription], O.[StitchQuantity], 
			Cast(O.[CostPerMStitches] as decimal(12,2)) as CostPer1KStitch,
			Cast(O.[CostPerYard] as decimal(12,2)) as CostPerYard,
			Cast(O.[CostPerRound] as decimal(12,2)) as CostPerRound,
			O.[TotalRounds], 
			Cast(O.[OrderCost] as decimal(12,2)) as OrderCost
	FROM	[Order] O
	Inner Join	[Party] P	On	P.[PkPartyID] = O.[FkPartyID]
	Inner Join	[Fabric] F	On	F.[PkFabricID] = O.[FkFabricID]
	Inner Join	[Design] D	On	D.[PkDesignID] = O.[FkDesignID]
)