-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_LastID')
	
	Drop Procedure dbo.usp_Get_LastID
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_Member
Created By  : Raza us Samad (raza)
Created On  : Dec 25, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE [dbo].[usp_Get_LastID]
		@rvcTable	varchar(max)
AS
BEGIN

	Declare @vcColumnName  varchar(max)
	Declare @vcSql	varchar(4000)

	Set @vcColumnName = 'Pk' + @rvcTable + 'ID'

	Select	@vcSql = 'Select Max(' + @vcColumnName + ') From [' + @rvcTable + ']'
	Exec	(@vcSql)
	
END