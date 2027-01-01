SELECT     P.MarkedStitches, P.CostPerCone, P.ConsumptionPerDesign, P.ConeConsumption, P.TotalConsumption, P.ProductionDate, P.MachineNumber, b.PartyName, 
                      b.DesignName, b.StitchQuantity, b.DesignNumber, P.ProductionNumber
FROM         dbo.Production AS P INNER JOIN
                      dbo.Billing AS b ON b.PkBillingId = P.FkBillingId