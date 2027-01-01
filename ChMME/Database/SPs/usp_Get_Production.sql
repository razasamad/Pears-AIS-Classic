-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_Production')
	
	Drop Procedure dbo.usp_Get_Production
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_Production
Created By  : Raza us Samad (raza)
Created On  : Dec 31, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE [dbo].[usp_Get_Production]
      @riOperatorId		int,
      @riHelperId		int,
      @riFkBillingId	int
AS
BEGIN
	Select	Pro.ColorCode, Pro.CostPerCone, Pro.CurrentStitch, Pro.DesignDescription, Pro.FkBillingId,
			Pro.FkHelperId, Pro.FkOperatorId, Pro.HeadOff, Pro.MachineNumber, Pro.MarkedStitches, Pro.NumberOfRounds,
			Pro.NumberOfSuits, Pro.PkProductionId, Pro.ProductionDate, Pro.ProductionNumber, Pro.Sequence, Pro.Shift,
			Pro.StitchPerYard, Pro.TotalYard, Pro.Zari,
			Emp1.EmployeeName as OperatorName, Emp2.EmployeeName as HelperName, Bill.BillNumber, Bill.PartyName
	From	[Production] Pro
	Inner Join [Billing] Bill On Bill.[PkBillingId] = Pro.[FkBillingId]
	Inner Join [Employee] Emp1 On Emp1.[pkEmployeeId] = Pro.[FkOperatorId]
	Left Join [Employee] Emp2 On Emp2.[pkEmployeeId] = Pro.[FkHelperId]
	Where	(@riOperatorId <= 0 Or Pro.[fkOperatorId] = @riOperatorId)
	And		(@riHelperId <= 0 Or Pro.[fkHelperId] = @riHelperId)
	And		(@riFkBillingId <= 0 Or Pro.[FkBillingId] = @riFkBillingId)
END