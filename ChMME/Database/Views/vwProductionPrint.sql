If Exists (Select *
           From   INFORMATION_SCHEMA.VIEWS
           Where  TABLE_NAME = 'vwProductionPrint')
	
	Drop View dbo.vwProductionPrint
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : vwProductionPrint
Created By  : Raza us Samad (raza)
Created On  : Dec 25, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
Create View vwProductionPrint
As
(
	SELECT	Pro.ProductionDate, Pro.ProductionNumber, O.OrderNumber, ExtPro.ProductionNumber AS JointProduction, P.PartyName, Pro.MachineNumber, 
			E1.EmployeeName AS Operator, E2.EmployeeName AS Helper, Case When Pro.Shift = 0 Then 'Day' Else 'Night' End as Shift, Pro.HeadOff,
			D.DesignNumber,D.DesignName,O.StitchQuantity as DesignStitch,Pro.DesignDescription, Pro.PreviousStitch, Pro.CurrentStitch,
			Pro.TotalStitch, Pro.CompletedNumberOfRounds, Pro.TotalYardsPrint,
			Cast((Pro.TotalStitch/Cast(OdrSt.[TotalStitches] as decimal(12,2)) * 100 * O.OrderCost) as decimal(10,2)) CompletedProductionCost
					
	From	Production AS Pro INNER JOIN
			Employee AS E1 ON E1.PkEmployeeID = Pro.FkOperatorID INNER JOIN
			[Order] AS O ON O.PkOrderID = Pro.FkOrderID INNER JOIN
			[Design] AS D ON D.[PkDesignID] = O.[FkDesignID] INNER Join
			OrderStitches AS OdrSt ON OdrSt.[FkOrderID] = O.[PkOrderID] INNER JOIN
			Party AS P ON P.PkPartyID = O.FkPartyID Left Join
			Production ExtPro On ExtPro.[PkProductionID] = Pro.FkExtensionOfProductionID Left Join
			Employee AS E2 ON E2.PkEmployeeID = Pro.FkHelperID
)