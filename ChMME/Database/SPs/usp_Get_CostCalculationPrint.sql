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

	--Select	Report.*
	--From	vwCostCalculationPrint Report
	--Where	(@rvcMachineNum = '' Or Report.[MachineNumber] like '%' + @rvcMachineNum + '%')
	--And		(@rvcDesignNum = '' Or Report.[DesignNumber] like '%' + @rvcDesignNum + '%')
	--And		(@rvcShift = '' Or Report.[Shift] like '%' + @rvcShift + '%')
	--And		Convert(datetime, cast(Report.[ProductionDate] as char(11))) >= Convert(datetime, cast(@rdtFromDate as char(11)))
	--And		Convert(datetime, cast(Report.[ProductionDate] as char(11))) <= Convert(datetime, cast(@rdtToDate as char(11)))
	
	Select	Cast(P.[ConsumedThreadCost] as decimal(12,2)) as [ConsumedThreadCost],
			Cast(P.[ConsumedZariCost] as decimal(12,2)) as [ConsumedZariCost],
			Cast(P.[ConsumedSequenceCost] as decimal(12,2)) as [ConsumedSequenceCost],
			
			Cast(P.[ThreadPurchasePrice] as decimal(12,2)) as [ThreadPurchasePrice],
			Cast(P.[ZariPurchasePrice] as decimal(12,2)) as [ZariPurchasePrice],
			Cast(P.[SequencePurchasePrice] as decimal(12,2)) as [SequencePurchasePrice],
			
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
			D.[DesignName], D.[DesignNumber],O.[StitchQuantity],P.[ProductionNumber]
			
	From	Production P
	Inner Join [Order]  O On O.PkOrderID = P.FkOrderID
	Inner Join [Design] D On D.[PkDesignID] = O.[FkDesignID]
	Where	(@rvcMachineNum = '' Or P.[MachineNumber] like '%' + @rvcMachineNum + '%')
	And		(@rvcDesignNum = '' Or D.[DesignNumber] like '%' + @rvcDesignNum + '%')
	And		(@rvcShift = '' Or P.[Shift] = @bShift)
	And		Convert(datetime, cast(P.[ProductionDate] as char(11))) >= Convert(datetime, cast(@rdtFromDate as char(11)))
	And		Convert(datetime, cast(P.[ProductionDate] as char(11))) <= Convert(datetime, cast(@rdtToDate as char(11)))
	
END