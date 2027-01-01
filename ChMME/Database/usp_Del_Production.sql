-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Del_Production')
	
	Drop Procedure dbo.usp_Del_Production
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Del_Production
Created By  : Raza us Samad (raza)
Created On  : Dec 25, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE [dbo].[usp_Del_Production]
		@riProductionId		bigint
AS
BEGIN
	Delete	From [Production]
	Where	[pkProductionId] = @riProductionId
END