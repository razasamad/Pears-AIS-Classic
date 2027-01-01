-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_EarnedProductionReport')
	
	Drop Procedure usp_Get_EarnedProductionReport
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_EarnedProductionReport
Created By  : Raza us Samad (raza)
Created On  : Dec 25, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Get_EarnedProductionReport
      @rvcMachineNum	varchar(50),
      @rvcDesignNum		varchar(50),
      @rvcShift			varchar(50),
      @rdtFromDate		datetime,
      @rdtToDate		datetime
AS
BEGIN

	Select	Prd.[ProductionDate]
		  , Prd.[ProductionNumber]
		  
		  , Cast(Prd.[ConsumedSequenceCost] + Prd.[ConsumedThreadCost] + Prd.[ConsumedZariCost] as decimal(12,2)) ProductionCost
		  
		  , Cast(Odr.[CostPerYard] * Prd.[TotalYardsPrint] as decimal(12,2)) ProductionEarned
		  
		  , Cast((Odr.[CostPerYard] * Prd.[TotalYardsPrint])
				 - (Prd.[ConsumedSequenceCost] + Prd.[ConsumedThreadCost] + Prd.[ConsumedZariCost]) as decimal(12,2)) NetEarning
	From	[Production] Prd
	
	Inner Join [Order] Odr	On Odr.[PkOrderID] = Prd.[FkOrderID]
	
	Where	@rvcMachineNum = '' Or Prd.[MachineNumber] = @rvcMachineNum
	And		@rvcDesignNum = '' Or Prd.[MachineNumber] = @rvcDesignNum
	And		@rvcShift = '' Or Prd.[MachineNumber] = Case When @rvcShift = 'day' Then 0 Else 1 End
	And		Convert(datetime, cast(Prd.[ProductionDate] as char(11))) >= Convert(datetime, cast(@rdtFromDate as char(11)))
	And		Convert(datetime, cast(Prd.[ProductionDate] as char(11))) <= Convert(datetime, cast(@rdtToDate as char(11)))
	
END