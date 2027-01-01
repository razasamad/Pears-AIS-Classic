SELECT     BillNumber, BillingDate, PartyName, FabricName, FabricLength, DesignNumber, DesignName, DesignColor, DesignDescription, StitchQuantity, 
                      CostPerThousandStitches AS CostPerStitch, CostPerYard, TotalRounds, TotalCost
FROM         dbo.Billing