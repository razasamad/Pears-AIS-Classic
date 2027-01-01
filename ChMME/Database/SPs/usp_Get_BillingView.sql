-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_BillingView')
	
	Drop Procedure dbo.usp_Get_BillingView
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
CREATE PROCEDURE [dbo].[usp_Get_BillingView]
		@rvcBillNumber	varchar(8),
		@rvcPartyName	varchar(50),
		@rdtFromDate	datetime,
		@rdtToDate		datetime
AS
BEGIN
	Select	[BillNumber],[BillingDate],[PartyName],[FabricName],[FabricLength],[DesignNumber],[DesignName],[DesignColor]
			,[DesignDescription],[StitchQuantity],[CostPerStitch],[CostPerYard],[TotalRounds],[TotalCost]
	From	vwBilling
	Where	(@rvcBillNumber = '' Or [BillNumber] like '%' + @rvcBillNumber)
	And		(@rvcPartyName = '' Or [PartyName] like '%' + @rvcPartyName + '%')
	And		Convert(datetime, cast([BillingDate] as char(11))) >= Convert(datetime, cast(@rdtFromDate as char(11)))
	And		Convert(datetime, cast([BillingDate] as char(11))) <= Convert(datetime, cast(@rdtToDate as char(11)))
END