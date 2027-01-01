SELECT     p1.ProductionNumber, b1.BillNumber, p1.MachineNumber, e1.EmployeeName AS Operator,
                          (SELECT     EmployeeName
                            FROM          dbo.Employee
                            WHERE      (pkEmployeeId = p1.FkHelperId)) AS Helper, p1.Shift, p1.ProductionDate, b1.PartyName, p1.ColorCode, p1.DesignDescription, p1.Zari, p1.Sequence, 
                      p1.NumberOfRounds, p1.CurrentStitch, p1.HeadOff, p1.NumberOfSuits, p1.TotalYard
FROM         dbo.Production AS p1 INNER JOIN
                      dbo.Employee AS e1 ON e1.pkEmployeeId = p1.FkOperatorId INNER JOIN
                      dbo.Billing AS b1 ON b1.PkBillingId = p1.FkBillingId