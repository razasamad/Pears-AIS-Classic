-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_SystemInstallation')
	
	Drop Procedure dbo.usp_Get_SystemInstallation
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_SystemInstallation
Created By  : Raza us Samad (raza)
Created On  : Jan 06, 2012
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE [dbo].[usp_Get_SystemInstallation]
AS
BEGIN
	Select	*
	From	[SystemInstallation] s
	Order By s.[InstallationDate] Desc
END