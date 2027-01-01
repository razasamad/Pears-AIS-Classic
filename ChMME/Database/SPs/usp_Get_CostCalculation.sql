-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_CostCalculation')
	
	Drop Procedure usp_Get_CostCalculation
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_CostCalculation
Created By  : Raza us Samad (raza)
Created On  : Dec 25, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Get_CostCalculation
		@rvcProductionNumber varchar(50)
AS
BEGIN

	Select	Cast(P.[ConsumedThreadCost] as decimal(12,2)) as [ConsumedThreadCost],
			Cast(P.[ConsumedZariCost] as decimal(12,2)) as [ConsumedZariCost],
			Cast(P.[ConsumedSequenceCost] as decimal(12,2)) as [ConsumedSequenceCost],
			
			Cast(Price.[ThreadPrice] as decimal(12,2)) as [ThreadPurchasePrice],
			Cast(Price.[ZariPrice] as decimal(12,2)) as [ZariPurchasePrice],
			Cast(Price.[SequencePrice] as decimal(12,2)) as [SequencePurchasePrice],
			
			Cast(P.[ConsumedZariQty] as decimal(12,2)) as [ConsumedZariQty],
			Cast(P.[ConsumedSequenceQty] as decimal(12,2)) as [ConsumedSequenceQty],
			Cast(P.[ConsumedThreadQty] as decimal(12,2)) as [ConsumedThreadQty],			
			
			P.[ProductionDate],
			P.[TotalStitch],
			P.[MachineNumber],
					
			P.[HeadOff],
			
			P.[ZariQty],
			P.[SequenceQty],
			(100 - P.[ZariQty]) as 'ThreadQty',
			Dgn.[DesignName], Dgn.[DesignNumber],Odr.[StitchQuantity],P.[ProductionNumber]
			
	From	Production P
	Inner Join	[Order]  Odr On Odr.[PkOrderID] = P.[FkOrderID]
	Inner Join	[PartyDesign] PDgn On PDgn.[PkPartyDesignID] = P.[FkPartyDesignID]
	Inner Join	[Design] Dgn On Dgn.[PkDesignID] = PDgn.[FkDesignID]
	Inner Join	[PurchasePrice] Price On Price.[PkPurchasePriceID] = P.[FkPurchasePriceID]
	
	Where	P.[ProductionNumber] = @rvcProductionNumber
	
END