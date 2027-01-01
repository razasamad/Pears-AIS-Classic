-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_ProductionSearch')
	
	Drop Procedure usp_Get_ProductionSearch
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_ProductionSearch
Created By  : Raza us Samad (raza)
Created On  : Dec 31, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Get_ProductionSearch
      @riOperatorID			int,
      @riHelperID			int,
      @rvcProductionNumber	varchar(10)
AS
BEGIN

	Select	P.[PartyName],
			Pro.[PkProductionID],Pro.[ProductionDate],Pro.[ProductionNumber],
			ExtPro.[ProductionNumber] as JointNumber,
			Dgn.[DesignName], Dgn.[DesignNumber],
			Case When Pro.[Shift] = 0 Then 'Day' Else 'Night' End 'Shift',			
			Emp1.[EmployeeName] as OperatorName,
			Emp2.[EmployeeName] as HelperName,
			Pro.[TotalYardsPrint],
			Pro.[MachineNumber],
			Pro.[HeadOff],
			Pro.[CompletedNumberOfRounds],
			Pro.[PreviousStitch],Pro.[CurrentStitch],Pro.[TotalStitch]			
	
	From	[Production] Pro
	
	Inner Join	[Order] O On O.[PkOrderID] = Pro.[FkOrderID]	
	Inner Join	[PartyDesign] PD On PD.[PkPartyDesignID] = O.[FkPartyDesignID]
	Inner Join	[Design] Dgn On Dgn.[PkDesignID] = PD.[FkDesignID]
	Inner Join	[Party] P On P.[PkPartyID] = PD.[FkPartyID]
	Inner Join	[Employee] Emp1 On Emp1.[pkEmployeeId] = Pro.[FkOperatorId]
	Left Join	[Employee] Emp2 On Emp2.[pkEmployeeId] = Pro.[FkHelperId]
	Left Join	[Production] ExtPro On ExtPro.[PkProductionID] = Pro.[FkMergedProductionID]
	
	Where	(@riOperatorID <= 0 Or Pro.[fkOperatorId] = @riOperatorID)
	And		(@riHelperID <= 0 Or Pro.[fkHelperId] = @riHelperID)
	And		(@rvcProductionNumber = '' Or Pro.[ProductionNumber] = @rvcProductionNumber)
	
END