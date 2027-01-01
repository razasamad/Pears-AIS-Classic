-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Del_Record')
	
	Drop Procedure usp_Del_Record
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Del_Record
Created By  : Raza us Samad (raza)
Created On  : Dec 25, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Del_Record
		@rvcRecordTableName	varchar(100),
		@riRecordID			int
AS
BEGIN
	
	Declare @vcQuery varchar(1000),
			@iNewSeed int
			
	Create Table #tblSeed(ID int)
	
	
	Set @vcQuery = 'Delete From [' + @rvcRecordTableName + '] Where Pk' + @rvcRecordTableName + 'ID = ' + cast(@riRecordID as varchar)
	
	Begin Try
	
		Exec (@vcQuery)
		
	End Try
	Begin Catch
	
		RaisError('This record has been used within system.',16,1)
		
		Return
		
	End Catch
	
	-- if record has been deleted
	-- then reset its Increment Pointer	
	Set		@vcQuery = 'Select MAX([Pk' + @rvcRecordTableName + 'ID]) ID Into #tblSeed From [' + @rvcRecordTableName + ']'
	Exec (@vcQuery)
	
	Select	Top(1)
			@iNewSeed = IsNull(ID, 0)
	From	#tblSeed
	
	Set		@vcQuery = 'DBCC CHECKIDENT([' + @rvcRecordTableName + '], NORESEED, ' + CAST(@iNewSeed as varchar) + ')'
	Exec (@vcQuery)
	
END