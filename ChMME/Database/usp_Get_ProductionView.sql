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
      @rvcDesignName	varchar(50),
      @rvcFabricName	varchar(50),
      @rdtFromDate		datetime,
      @rdtToDate		datetime
AS
BEGIN
	Select	[Operator], [Helper]
      ,[Date]
      ,[Shift]
      ,[PartyName]
      ,[DesignName]
      ,[FabricName]
      ,[ColorCode]
      ,[Description]
      ,[Zari]
      ,[Sequence]
      ,[NumberOfRounds]
      ,[DesignStitch]
      ,[PreviousStitch]
      ,[CurrentStitch]
      ,[TotalStitch]
      ,[HeadOff]
      ,[Suits]
      ,[TotalYard]
      ,[StitchYard]
      ,[TotalAmount]
	From	[vwProduction] p
	Where	(@rvcOperator = '' Or p.[Operator] like '%' + @rvcOperator + '%')
	And		(@rvcHelper = '' Or p.[Helper] like '%' + @rvcHelper + '%')
	And		(@rvcPartyName = '' Or p.[PartyName] like '%' + @rvcPartyName + '%')
	And		(@rvcDesignName = '' Or p.[DesignName] like '%' + @rvcDesignName + '%')
	And		(@rvcFabricName = '' Or p.[FabricName] like '%' + @rvcFabricName + '%')
	And		[Date] >= @rdtFromDate
	And		[Date] <= @rdtToDate
END