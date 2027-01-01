-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Del_Production')
	
	Drop Procedure usp_Del_Production
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Del_Production
Created By  : Raza us Samad (raza)
Created On  : Dec 25, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Del_Production
		@riProductionID		int
AS
BEGIN
/*
	Declare @dtSalaryMonth datetime,
			@iDelOrderID int,
			@iDelOperatorID int
			
	
	-- get delete production key values
	Select	@iDelOrderID = P.[FkOrderID],
			@dtSalaryMonth = P.[ProductionDate],
			@iDelOperatorID = P.[FkOperatorID]
			
	From	[Production] P
	Where	P.[PkProductionID] = @riProductionID
	


	/* begin HAS INVOICE FOR THIS ORDER (PRODUCTION) */
	-- if, this order has invoice
	If Exists (	Select	1	From	Invoice Inv
				Where	Inv.FkOrderID = @iDelOrderID )
	Begin
			-- if, this production is done before invoice generation
			-- then it means this Production has been invoiced
			If Exists (	Select	1
			
						From	Production Prd
						Inner Join Invoice Inv On Inv.FkOrderID = Prd.FkOrderID
						
						Where	Prd.ProductionDate <= Inv.InvoiceDate
						And		Prd.PkProductionID = @riProductionID )
			Begin
				RaisError('This Production cannot be deleted. Because it is being Invoiced.',16,1)
				Return
			End
	End
	/* end HAS INVOICE FOR THIS ORDER (PRODUCTION) */
*/	
	----------------------------------------------------------------------------------
		
	/* begin HAS BEEN USED IN PRODUCTION */
	If Exists (	Select	1	From	Production Pdt
				Where	Pdt.[FkMergedProductionID] = @riProductionID )
	Begin
		RaisError('This Production cannot be deleted. This Production is in use.',16,1)
		Return
	End
	/* end HAS BEEN USED IN PRODUCTION */
	
	----------------------------------------------------------------------------------

	Delete	From [Production]
	Where	[PkProductionID] = @riProductionID
	
END