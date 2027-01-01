-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Set_SystemInstallation')
	
	Drop Procedure usp_Set_SystemInstallation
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
CREATE PROCEDURE usp_Set_SystemInstallation
		@rvcProcessorID			varchar(max),
		@rvcSerialNumber		varchar(max),
		@rvcVersion				varchar(max),
		@rvcSMBIOSBIOSVersion	varchar(max),
		@rdtTrailExpiryDate		datetime
AS
BEGIN

	Declare @iMaxSysID int

	-- clear last entry for this system
	Delete	From [SystemInstallation]
	Where	[ProcessorId] = @rvcProcessorID
	And		[SerialNumber] = @rvcSerialNumber
	And		[SMBIOSBIOSVersion] = @rvcSMBIOSBIOSVersion
	And		[Version] = @rvcVersion
	
	Set @rdtTrailExpiryDate = NullIf(@rdtTrailExpiryDate,'')
	
	Select	@iMaxSysID = IsNull(Max([PkSystemInstallationID]),0)
	From	[SystemInstallation]
	
	-- add new entry
	Insert Into [SystemInstallation]([ProcessorId], [SerialNumber], [SMBIOSBIOSVersion], [Version], [InstallationDate], [TrailPeriodDate])
	Values	(@rvcProcessorId, @rvcSerialNumber, @rvcSMBIOSBIOSVersion, @rvcVersion, GETDATE(), @rdtTrailExpiryDate)
	
	DBCC CHECKIDENT([SystemInstallation], Reseed, @iMaxSysID)
	
END