-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_BillingView')
	
	Drop Procedure dbo.usp_Get_BillingView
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
CREATE PROCEDURE [dbo].[usp_Get_BillingView]
		@rvcBillCode	varchar(8),
		@rvcInvoiceTo	varchar(50),
		@rdtFromDate	datetime,
		@rdtToDate		datetime
AS
BEGIN
	Select	*
	From	vwBilling
	Where	(@rvcBillCode = '' Or [BillCode] like '%' + @rvcBillCode)
	And		(@rvcInvoiceTo = '' Or [InvoiceTo] like '%' + @rvcInvoiceTo + '%')
	And		[BillingDate] >= @rdtFromDate
	And		[BillingDate] <= @rdtToDate
END