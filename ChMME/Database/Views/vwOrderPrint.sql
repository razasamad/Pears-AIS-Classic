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
Module      : vwOrderPrint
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
	SELECT	Odr.[OrderDate], Odr.[OrderNumber], Pty.[PartyName], Fab.[FabricName]
		  , Odr.[FabricLength], Dgn.[DesignNumber], Dgn.[DesignName], Odr.[FabricColorQty],
			(
				Select	'Fr: ' + Cast(SubOdr.[FrontStitch] as varchar)
					  + 'Bk: ' + Cast(SubOdr.[BackStitch] as varchar)
					  + 'Dm: ' + Cast(SubOdr.[DamanStitch] as varchar)
					  + 'Ga: ' + Cast(SubOdr.[GalaStitch] as varchar)
					  + 'Dp: ' + Cast(SubOdr.[DopattaStitch] as varchar)
				From	[Order] SubOdr
				Where	SubOdr.[PkOrderID] = Odr.[PkOrderID]
			) as 'DesignDescription'
		  , Odr.[StitchQuantity]
		  , Cast(PDgn.[CostPerMStitches] as decimal(12,2)) as CostPer1KStitch
		  , Cast(Odr.[CostPerYard] as decimal(12,2)) as CostPerYard
		  , Cast(Odr.[CostPerRound] as decimal(12,2)) as CostPerRound
		  , Odr.[TotalRounds]
		  , Cast(Odr.[OrderCost] as decimal(12,2)) as OrderCost
			
	FROM	[Order] Odr
	Inner Join	[PartyDesign] PDgn On PDgn.[PkPartyDesignID] = Odr.[FkPartyDesignID]
	Inner Join	[Party] Pty	On	Pty.[PkPartyID] = PDgn.[FkPartyID]
	Inner Join	[Fabric] Fab	On	Fab.[PkFabricID] = Odr.[FkFabricID]
	Inner Join	[Design] Dgn	On	Dgn.[PkDesignID] = PDgn.[FkDesignID]
)