-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_TrailExpired')
	
	Drop Procedure dbo.usp_TrailExpired
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_TrailExpired
Created By  : Raza us Samad (raza)
Created On  : Jan 02, 2012
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE [dbo].[usp_TrailExpired]
	@rdtCurrentDate	datetime
AS
BEGIN

	Declare @dtTrailExpirayDate datetime,
			@bIsExpired bit

	Select	@dtTrailExpirayDate = s.[TrailPeriodDate]
	From	[SystemInstallation] s
	
	If(Convert(datetime, cast(@rdtCurrentDate as char(11))) > Convert(datetime, cast(@dtTrailExpirayDate as char(11))))
		Set @bIsExpired = 1
	Else
		Set @bIsExpired = 0
		
	Select @bIsExpired
	
END