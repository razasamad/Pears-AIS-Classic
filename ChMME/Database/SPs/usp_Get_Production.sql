-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_Production')
	
	Drop Procedure usp_Get_Production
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
CREATE PROCEDURE usp_Get_Production
      @riProductionID			int,
      @rvcProductionNumber	varchar(10)
AS
BEGIN

	Select	Pro.[PkProductionID], Pro.[FkOperatorID], Pro.[FkHelperID], Pro.[FkOrderID], Pro.[FkPartyDesignID], Pro.[FkMergedProductionID]
		  , Pro.[ProductionDate]
		  , Pro.[Shift]
		  , Pro.[ProductionNumber]
		  , Pro.[StitchPerYard]
		  
		  ,	ExtPro.[ProductionNumber] as MergedProductionNumber
		  , Pro.[CurrentStitch]
		  ,	Pro.[CompletedNumberOfRounds]
		  ,	Pro.[TotalYardsPrint]
		  , Pro.[HeadOff]
		  , Pro.[MachineNumber]
		  ,	Pro.[SequenceQty]
		  ,	Pro.[ZariQty]
		  ,	Pro.[TotalStitch]
		  ,	Pro.[FrontStitch]
		  ,	Pro.[BackStitch]
		  ,	Pro.[GalaStitch]
		  ,	Pro.[DamanStitch]
		  ,	Pro.[DopattaStitch]
		  ,	Pro.[PreviousStitch]
		  ,	Pro.[ColorShade1]
		  , Pro.[ColorShade2]
		  ,	Pro.[ColorShade3]
		  ,	Pro.[ColorShade4]
		  ,	Pro.[ColorShade5]
		  
		  ,	Pro.[Shade1Qty]
		  ,	Pro.[Shade2Qty]
		  ,	Pro.[Shade3Qty]
		  ,	Pro.[Shade4Qty]
		  ,	Pro.[Shade5Qty]
		  
		  , Emp1.EmployeeName as OperatorName
		  , Emp2.EmployeeName as HelperName
		  , Odr.OrderNumber
		  , Pty.PartyName
		  , Odr.[StitchQuantity]
		  , Pro.[FkPurchasePriceID]
		  , Pty.[PkPartyID]
		  , Pro.[GalaRound]
		  , Pro.[DamanRound]
		  , Pro.[FrontRound]
		  , Pro.[BackRound]
		  , Pro.[DopattaRound]
	
	From	[Production] Pro
	
	Inner Join	[Order] Odr On Odr.[PkOrderID] = Pro.[FkOrderID]	
	Inner Join	[PartyDesign] PDgn On PDgn.[PkPartyDesignID] = Odr.[FkPartyDesignID]
	Inner Join	[Party] Pty On Pty.[PkPartyID] = PDgn.[FkPartyID]
	Inner Join	[Employee] Emp1 On Emp1.[pkEmployeeId] = Pro.[FkOperatorId]
	Left Join	[Employee] Emp2 On Emp2.[pkEmployeeId] = Pro.[FkHelperId]
	Left Join	[Production] ExtPro On ExtPro.[PkProductionID] = Pro.[FkMergedProductionID]
	
	Where	(@riProductionID <= 0 Or Pro.[PkProductionID] = @riProductionID)
	And		(@rvcProductionNumber = '' Or Pro.[ProductionNumber] = @rvcProductionNumber)
	
END