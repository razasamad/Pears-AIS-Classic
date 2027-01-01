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
Module      : usp_Get_Member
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
	Select	Cast(P.[ConeConsumptionCost] as decimal(12,2)) as ConeConsumptionCost,
			Cast(P.[ZariConsumptionCost] as decimal(12,2)) as ZariConsumptionCost,
			Cast(P.[SequenceConsumptionCost] as decimal(12,2)) as SequenceConsumptionCost,
			Cast(P.[ConePurchasePrice] as decimal(12,2)) as ConePurchasePrice,
			Cast(P.[ZariPurchasePrice] as decimal(12,2)) as ZariPurchasePrice,
			Cast(P.[SequncePurchasePrice] as decimal(12,2)) as SequncePurchasePrice,
			P.[TotalConsumedCone],
			P.[ProductionDate],P.[TotalStitch],P.[MachineNumber],P.[ZariQty],P.[SequenceQty],
			P.ThreadQty,P.[DesignName],P.[DesignNumber],P.[StitchQuantity]
			
	From	vwCostCalculation P
	Where	P.[ProductionNumber] = @rvcProductionNumber
END