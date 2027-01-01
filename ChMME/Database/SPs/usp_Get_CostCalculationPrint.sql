-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_CostCalculationPrint')
	
	Drop Procedure usp_Get_CostCalculationPrint
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_CostCalculationPrint
Created By  : Raza us Samad (raza)
Created On  : Dec 25, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Get_CostCalculationPrint
      @rvcMachineNum	varchar(50),
      @rvcDesignNum		varchar(50),
      @rvcShift			varchar(50),
      @rdtFromDate		datetime,
      @rdtToDate		datetime
AS
BEGIN

	Declare @bShift bit

	Set @bShift = Case When @rvcShift = 'Day' Then 0 Else 1 End

	Select	Cast(Prd.[ConsumedThreadCost] as decimal(12,2)) as [ConsumedThreadCost],
			Cast(Prd.[ConsumedZariCost] as decimal(12,2)) as [ConsumedZariCost],
			Cast(Prd.[ConsumedSequenceCost] as decimal(12,2)) as [ConsumedSequenceCost],
			
			Cast(Price.[ThreadPrice] as decimal(12,2)) as [ThreadPurchasePrice],
			Cast(Price.[ZariPrice] as decimal(12,2)) as [ZariPurchasePrice],
			Cast(Price.[SequencePrice] as decimal(12,2)) as [SequencePurchasePrice],
			
			Cast(Prd.[ConsumedZariQty] as decimal(12,2)) as [ConsumedZariQty],
			Cast(Prd.[ConsumedSequenceQty] as decimal(12,2)) as [ConsumedSequenceQty],
			Cast(Prd.[ConsumedThreadQty] as decimal(12,2)) as [ConsumedThreadQty],			
			
			Prd.[ProductionDate],
			Prd.[TotalStitch],
			Prd.[MachineNumber],
					
			Prd.[HeadOff],
			
			Prd.[ZariQty],
			Prd.[SequenceQty],
			(100 - Prd.[ZariQty]) as 'ThreadQty',
			Dgn.[DesignName], Dgn.[DesignNumber], Odr.[StitchQuantity], Prd.[ProductionNumber]
			
	From	[Production] Prd
	Inner Join [PurchasePrice] Price On Price.[PkPurchasePriceID] = Prd.[FkPurchasePriceID]
	Inner Join [Order]  Odr On Odr.PkOrderID = Prd.FkOrderID
	Inner Join [PartyDesign] PDgn On PDgn.[PkPartyDesignID] = Prd.[FkPartyDesignID]
	Inner Join [Design] Dgn On Dgn.[PkDesignID] = PDgn.[FkDesignID]
	
	Where	(@rvcMachineNum = '' Or Prd.[MachineNumber] like '%' + @rvcMachineNum + '%')
	And		(@rvcDesignNum = '' Or Dgn.[DesignNumber] like '%' + @rvcDesignNum + '%')
	And		(@rvcShift = '' Or Prd.[Shift] = @bShift)
	And		Convert(datetime, cast(Prd.[ProductionDate] as char(11))) >= Convert(datetime, cast(@rdtFromDate as char(11)))
	And		Convert(datetime, cast(Prd.[ProductionDate] as char(11))) <= Convert(datetime, cast(@rdtToDate as char(11)))
	
END