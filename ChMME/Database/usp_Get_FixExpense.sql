-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_FixExpense')
	
	Drop Procedure dbo.usp_Get_FixExpense
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_FixExpense
Created By  : Raza us Samad (raza)
Created On  : Jan 10, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE [dbo].[usp_Get_FixExpense]
AS
BEGIN
	Select	e.[ExpenseName], e.[ExpenseAmount]
	From	[FixExpense] e
	Order By [ExpenseName]
END