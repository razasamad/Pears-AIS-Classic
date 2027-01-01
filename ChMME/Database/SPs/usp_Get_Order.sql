-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_Order')
	
	Drop Procedure usp_Get_Order
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_Order
Created By  : Raza us Samad (raza)
Created On  : Dec 25, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Get_Order
		@rvcOrderNumber	varchar(10),
		@rvcPartyName	varchar(50),
		@riPartyDesignID int,
		@riOrderID	int
AS
BEGIN

	Select	[PkOrderID],[OrderNumber],[OrderDate],P.[PartyName],[FkFabricID],F.[FabricName],[FabricLength],
			D.[DesignNumber],D.[DesignName],[FabricColorQty],O.[FkPartyDesignID],
			O.[FrontStitch],O.[BackStitch],O.[DamanStitch],O.[GalaStitch],O.[DopattaStitch],
			[StitchQuantity],
			Cast(PD.[CostPerMStitches] as decimal(12,2)) as CostPerMStitches,
			Cast(O.[CostPerYard] as decimal(12,2)) as CostPerYard,
			Cast(O.[CostPerRound] as decimal(12,2)) as CostPerRound,
			Cast(O.[OrderCost] as decimal(12,2)) as OrderCost,
			[TotalRounds]
			
	From	[Order] O	
	Inner Join	[PartyDesign]	PD	On PD.[PkPartyDesignID] = O.[FkPartyDesignID]
	Inner Join	[Party]		P	On P.[PkPartyID] = PD.[FkPartyID]
	Inner Join	[Fabric]	F	On F.[PkFabricID] = O.[FkFabricID]
	Inner Join	[Design]	D	On D.[PkDesignID] = PD.[FkDesignID]
	
	Where	(@rvcOrderNumber = '' Or O.[OrderNumber] like '%' + @rvcOrderNumber)
	And		(@rvcPartyName = '' Or P.[PartyName] like '%' + @rvcPartyName + '%')
	And		(@riPartyDesignID = 0 Or PD.PkPartyDesignID = @riPartyDesignID)
	And		(@riOrderID <= 0 Or O.PkOrderID = @riOrderID)
	
END