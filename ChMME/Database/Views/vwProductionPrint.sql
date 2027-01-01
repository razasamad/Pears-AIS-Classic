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
	SELECT	Pro.ProductionDate, Pro.ProductionNumber, Odr.OrderNumber, ExtPro.ProductionNumber AS JointProduction, Pty.PartyName, Pro.MachineNumber, 
			Emp1.EmployeeName AS Operator, Emp2.EmployeeName AS Helper, Case When Pro.Shift = 0 Then 'Day' Else 'Night' End as Shift, Pro.HeadOff,
			Dgn.DesignNumber,Dgn.DesignName,Odr.StitchQuantity as DesignStitch,
			
			(
				Select	'Fr: ' + Cast([FrontStitch] as varchar)
					  + ', Bk: ' + Cast([BackStitch] as varchar)
					  + ', Dm: ' + Cast([DamanStitch] as varchar)
					  + ', Ga: ' + Cast([GalaStitch] as varchar)
					  + ', Dp: ' + Cast([DopattaStitch] as varchar)
				From	[Order]
				Where	[PkOrderID] = Pro.[FkOrderID]
			) as 'DesignDescription',
			
			Pro.PreviousStitch, Pro.CurrentStitch,
			Pro.TotalStitch, Pro.CompletedNumberOfRounds, Pro.TotalYardsPrint,
			Cast(Odr.[CostPerYard] * Pro.[TotalYardsPrint] as decimal(12,2)) CompletedProductionCost
			
	From	[Production] Pro
	
	Inner Join	[Order] Odr On Odr.[PkOrderID] = Pro.[FkOrderID]	
	Inner Join	[PartyDesign] PDgn On PDgn.[PkPartyDesignID] = Odr.[FkPartyDesignID]
	Inner Join	[Party] Pty On Pty.[PkPartyID] = PDgn.[FkPartyID]
	Inner Join	[Design] Dgn On Dgn.[PkDesignID] = PDgn.[FkDesignID]
	Inner Join	[Employee] Emp1 On Emp1.[PkEmployeeID] = Pro.[FkOperatorID]
	Left Join	[Employee] Emp2 On Emp2.[PkEmployeeID] = Pro.[FkHelperID]
	Left Join	[Production] ExtPro On ExtPro.[PkProductionID] = Pro.[FkMergedProductionID]
)