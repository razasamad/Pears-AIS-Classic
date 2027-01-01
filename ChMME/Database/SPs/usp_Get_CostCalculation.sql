-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_CostCalculation')
	
	Drop Procedure dbo.usp_Get_CostCalculation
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
CREATE PROCEDURE [dbo].[usp_Get_CostCalculation]
		@rvcProductionNumber varchar(50)
AS
BEGIN
	Select	P.[ConeConsumptionCost],P.[ZariConsumptionCost],P.[SequenceConsumptionCost],P.[ConePurchasePrice],P.[ZariPurchasePrice],
			P.[SequncePurchasePrice],P.[TotalConsumedCone],P.[ProductionDate],P.[TotalStitch],P.[MachineNumber],P.[ZariQty],P.[SequenceQty],
			P.ThreadQty,P.[DesignName],P.[DesignNumber],P.[StitchQuantity]
			
	From	vwCostCalculation P
	Where	P.[ProductionNumber] = @rvcProductionNumber
END