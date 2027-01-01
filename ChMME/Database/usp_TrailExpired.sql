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
	@currentDate	datetime
AS
BEGIN
	Declare @startDate datetime,
			@endDate datetime

	Select	@endDate = s.[TrailPeriodDate]
	From	[SystemInstallation] s
	
	If(@currentDate > @endDate)
		Select 1
	Else
		Select 0
	
	return
END