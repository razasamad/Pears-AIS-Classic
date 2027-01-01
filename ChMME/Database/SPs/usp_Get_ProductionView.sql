-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_ProductionView')
	
	Drop Procedure dbo.usp_Get_ProductionView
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
CREATE PROCEDURE [dbo].[usp_Get_ProductionView]
      @rvcOperator		varchar(50),
      @rvcHelper		varchar(50),
      @rvcPartyName		varchar(50),
      @rdtFromDate		datetime,
      @rdtToDate		datetime
AS
BEGIN

	Select	Pro.ProductionDate, Pro.ProductionNumber, Pro.JointProduction, Pro.PartyName, Pro.OrderNumber, Pro.MachineNumber, 
			Operator,Helper,Pro.Shift, Colors, Pro.DesignDescription, Pro.StitchQuantity, Pro.ZariQty, Pro.SequenceQty, Pro.CompletedNumberOfRounds,
			Pro.PreviousStitch,Pro.CurrentStitch, Pro.TotalStitch, Pro.HeadOff, Pro.NumberOfSuits, Pro.TotalYardsPrint
			
	From	[vwProduction] Pro
	Where	(@rvcOperator = '' Or Pro.[Operator] like '%' + @rvcOperator + '%')
	And		(@rvcHelper = '' Or Pro.[Helper] like '%' + @rvcHelper + '%')
	And		(@rvcPartyName = '' Or Pro.[PartyName] like '%' + @rvcPartyName + '%')
	And		Convert(datetime, cast([ProductionDate] as char(11))) >= Convert(datetime, cast(@rdtFromDate as char(11)))
	And		Convert(datetime, cast([ProductionDate] as char(11))) <= Convert(datetime, cast(@rdtToDate as char(11)))
	
END