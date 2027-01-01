-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Set_SystemInstallation')
	
	Drop Procedure dbo.usp_Set_SystemInstallation
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Set_SystemInstallation
Created By  : Raza us Samad (raza)
Created On  : Jan 02, 2012
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE [dbo].[usp_Set_SystemInstallation]
		@rvcProcessorId			varchar(max),
		@rvcSerialNumber		varchar(max),
		@rvcVersion				varchar(max),
		@rvcSMBIOSBIOSVersion	varchar(max)
AS
BEGIN
	Insert Into [SystemInstallation]([ProcessorId], [SerialNumber], [SMBIOSBIOSVersion], [Version], [InstallationDate])
	Values	(@rvcProcessorId, @rvcSerialNumber, @rvcSMBIOSBIOSVersion, @rvcVersion, GETDATE())
END