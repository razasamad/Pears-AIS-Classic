If Exists (Select *
           From   INFORMATION_SCHEMA.VIEWS
           Where  TABLE_NAME = 'vwOrder')
	
	Drop View dbo.vwOrder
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
Create View vwOrder
As
(
	SELECT	O.[OrderNumber], O.[OrderDate], P.[PartyName], F.[FabricName], O.[FabricLength], D.[DesignNumber], D.[DesignName], O.[FabricColorQty],
			O.[DesignDescription], O.[StitchQuantity], O.[CostPerMStitches] as CostPerStitch, O.[CostPerYard], O.[TotalRounds], O.[OrderCost]
	FROM	[Order] O
	Inner Join	[Party] P	On	P.[PkPartyID] = O.[FkPartyID]
	Inner Join	[Fabric] F	On	F.[PkFabricID] = O.[FkFabricID]
	Inner Join	[Design] D	On	D.[PkDesignID] = O.[FkDesignID]
)