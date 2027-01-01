-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Set_Login')
	
	Drop Procedure usp_Set_Login
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Set_Login
Created By  : Raza us Samad (raza)
Created On  : Jan 02, 2012
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Set_Login
		@rvcPassword		varchar(50)
AS
BEGIN
	
	-- hash code for 'admin' = 'fIdUH9Pz71AW4S1BGQDIemBGqOg='
	-- default login
	-- insert into [Login]([LoginID],[Password]) values('admin','fIdUH9Pz71AW4S1BGQDIemBGqOg=')

	Update	[Login]
	Set		[Password] = @rvcPassword
	
END