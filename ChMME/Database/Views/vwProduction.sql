If Exists (Select *
           From   INFORMATION_SCHEMA.VIEWS
           Where  TABLE_NAME = 'vwProduction')
	
	Drop View dbo.vwProduction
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
Create View vwProduction
As
(
	SELECT	Pro.ProductionDate, Pro.ProductionNumber, Pro.[FkExtensionOfProductionID] as 'JointProduction', P.PartyName, O.OrderNumber, Pro.MachineNumber, 
			E.EmployeeName as Operator,
			(SELECT	[EmployeeName]
			FROM	[Employee] Emp
			WHERE	(Emp.[PkEmployeeID] = Pro.FkHelperID)) as Helper,
			Pro.Shift, 
			(Pro.ColorShade1 + ',' + Pro.Shade1Qty + ' | ' +
			Pro.ColorShade2 + ',' + Pro.Shade2Qty + ' | ' +
			Pro.ColorShade3 + ',' + Pro.Shade3Qty + ' | ' +
			Pro.ColorShade4 + ',' + Pro.Shade4Qty + ' | ' +
			Pro.ColorShade5 + ',' + Pro.Shade5Qty) as Colors,
			Pro.DesignDescription, O.StitchQuantity, Pro.ZariQty, Pro.SequenceQty, Pro.CompletedNumberOfRounds,
			Pro.PreviousStitch,Pro.CurrentStitch, Pro.TotalStitch, Pro.HeadOff, Pro.NumberOfSuits, Pro.TotalYardsPrint
	FROM	[Production] Pro
	INNER JOIN	[Employee] E	ON E.PkEmployeeID = Pro.FkOperatorId
	INNER JOIN	[Order] O	ON O.PkOrderID = Pro.FkOrderID
	INNER JOIN	[Party] P	ON P.PkPartyID = O.FkPartyID
)