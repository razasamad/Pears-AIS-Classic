-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_MiniOrder')
	
	Drop Procedure usp_Get_MiniOrder
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_ProductionOrder
Created By  : Raza us Samad (raza)
Created On  : Dec 25, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Get_MiniOrder
		@riProductionID int,
		@riOrderID int
AS
BEGIN

	Select	Top(1)
			Odr.[PkOrderID]
		  , Odr.[FrontStitch] 'Front'
		  , Odr.[BackStitch] 'Back'
		  , Odr.[DamanStitch] 'Daman'
		  , Odr.[GalaStitch] 'Gala'
		  , Odr.[DopattaStitch] 'Dopatta'
		  , Odr.[StitchQuantity]
			
	From	[Order] Odr	
	Inner Join	[Production] Prod	On Prod.[FkOrderID] = Odr.[PkOrderID]
	
	Where	( @riProductionID <= 0 Or Prod.PkProductionID = @riProductionID )
	And		( @riOrderID <= 0 Or Odr.PkOrderID = @riOrderID )
	
END