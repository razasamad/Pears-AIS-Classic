-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_PurchasePrice')
	
	Drop Procedure usp_Get_PurchasePrice
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_PurchasePrice
Created By  : Raza us Samad (raza)
Created On  : Dec 25, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Get_PurchasePrice
		@riPurchasePrice	int
AS
BEGIN

	Select	*
	From	[PurchasePrice]
	Where	(@riPurchasePrice <= 0 Or [PkPurchaseProductionID] = @riPurchasePrice)			
	Order By PkPurchaseProductionID
	
END