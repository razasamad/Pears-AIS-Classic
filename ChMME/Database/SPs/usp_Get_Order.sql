-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_Order')
	
	Drop Procedure dbo.usp_Get_Order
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
CREATE PROCEDURE [dbo].[usp_Get_Order]
		@rvcOrderNumber	varchar(10),
		@rvcPartyName	varchar(50)
AS
BEGIN

	Select	[PkOrderID],[OrderNumber],[OrderDate],[FkPartyID],P.[PartyName],[FkFabricID],F.[FabricName],[FabricLength],
			[FkDesignID],D.[DesignNumber],D.[DesignName],[FabricColorQty],[DesignDescription],[StitchQuantity],
			Cast(O.[CostPerMStitches] as decimal(12,2)) as CostPerMStitches,
			Cast(O.[CostPerYard] as decimal(12,2)) as CostPerYard,
			Cast(O.[CostPerRound] as decimal(12,2)) as CostPerRound,
			Cast(O.[OrderCost] as decimal(12,2)) as OrderCost,
			[TotalRounds]
			
	From	[Order] O
	Inner Join	[Party]		P	On P.[PkPartyID] = O.[FkPartyID]
	Inner Join	[Fabric]	F	On F.[PkFabricID] = O.[FkFabricID]
	Inner Join	[Design]	D	On D.[PkDesignID] = O.[FkDesignID]
	Where	(@rvcOrderNumber = '' Or O.[OrderNumber] like '%' + @rvcOrderNumber)
	And		(@rvcPartyName = '' Or P.[PartyName] like '%' + @rvcPartyName + '%')
	
END