-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_OrderView')
	
	Drop Procedure usp_Get_OrderView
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
CREATE PROCEDURE usp_Get_OrderView
		@rvcOrderNumber	varchar(10),
		@rvcPartyName	varchar(50),
		@rdtFromDate	datetime,
		@rdtToDate		datetime
AS
BEGIN
	Select	[OrderNumber],[OrderDate],[PartyName],[FabricName],[FabricLength],[DesignNumber],[DesignName],[FabricColorQty],[DesignDescription],
			[StitchQuantity],[CostPerStitch],[CostPerYard],[TotalRounds],[OrderCost]
	From	vwOrder
	Where	(@rvcOrderNumber = '' Or [OrderNumber] like '%' + @rvcOrderNumber)
	And		(@rvcPartyName = '' Or [PartyName] like '%' + @rvcPartyName + '%')
	And		Convert(datetime, cast([OrderDate] as char(11))) >= Convert(datetime, cast(@rdtFromDate as char(11)))
	And		Convert(datetime, cast([OrderDate] as char(11))) <= Convert(datetime, cast(@rdtToDate as char(11)))
END