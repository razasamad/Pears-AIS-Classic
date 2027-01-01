-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_Billing')
	
	Drop Procedure dbo.usp_Get_Billing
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
CREATE PROCEDURE [dbo].[usp_Get_Billing]
		@rvcBillNumber	varchar(8),
		@rvcPartyName	varchar(50)
AS
BEGIN
	Select	[PkBillingId]
      ,[BillNumber]
      ,[PartyName]
      ,[DesignName]
      ,[DesignColor]
      ,[DesignDescription]
      ,[StitchQuantity]
      ,[FabricLength]
      ,[CostPerThousandStitches]
      ,[BillingDate]
      ,[CostPerYard]
      ,[CostPerRound]
      ,[TotalCost]
      ,[DesignNumber]
      ,[TotalRounds]
      ,[FabricName]
	From	[Billing]
	Where	(@rvcBillNumber = '' Or [BillNumber] like '%' + @rvcBillNumber)
	And		(@rvcPartyName = '' Or [PartyName] like '%' + @rvcPartyName + '%')
END