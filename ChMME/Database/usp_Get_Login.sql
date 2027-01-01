-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_Login')
	
	Drop Procedure dbo.usp_Get_Login
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_Login
Created By  : Raza us Samad (raza)
Created On  : Jan 06, 2012
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE [dbo].[usp_Get_Login]
	@rvcLoginName	varchar(50),
	@rvcPassword	varchar(50)	
AS
BEGIN
	Declare	@date datetime
	
	If Exists (	Select	1
				From	[Login]
				Where	[LoginName] = @rvcLoginName
				And		[Password] = @rvcPassword )
	Begin
		Update	[Login]
		Set		@date = [LastLoginDate] = GETDATE()
		
		Select	@date
	End
END