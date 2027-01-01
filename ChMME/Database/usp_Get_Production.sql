-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_Production')
	
	Drop Procedure dbo.usp_Get_Production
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
CREATE PROCEDURE [dbo].[usp_Get_Production]
      @riOperatorId		int,
      @riHelperId		int,
      @riFkBillingId	int,
      @rvcDesignName	varchar(50),
      @rvcFabricName	varchar(50)
AS
BEGIN
	Select	*
	From	[Production] p
	Where	(@riOperatorId <= 0 Or p.[fkOperatorId] = @riOperatorId)
	And		(@riHelperId <= 0 Or p.[fkHelperId] = @riHelperId)	
	And		(@rvcDesignName = '' Or p.[DesignName] like '%' + @rvcDesignName + '%')
	And		(@rvcFabricName = '' Or p.[FabricName] like '%' + @rvcFabricName + '%')
	And		(@riFkBillingId <= 0 Or p.[FkBillingId] = @riFkBillingId)
END