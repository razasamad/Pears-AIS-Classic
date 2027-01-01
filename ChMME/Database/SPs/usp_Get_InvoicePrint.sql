-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_InvoicePrint')
	
	Drop Procedure usp_Get_InvoicePrint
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
CREATE PROCEDURE usp_Get_InvoicePrint
      @rvcOrderNum		varchar(50),
      @rvcPartyName		varchar(50),
      @rvcInvoiceNum	varchar(50),
      @rdtFromDate		datetime,
      @rdtToDate		datetime
AS
BEGIN

	Select	Report.*
	From	vwInvoicePrint Report
	Where	(@rvcOrderNum = '' Or Report.[OrderNumber] like '%' + @rvcOrderNum + '%')
	And		(@rvcPartyName = '' Or Report.[PartyName] like '%' + @rvcPartyName + '%')
	And		(@rvcInvoiceNum = '' Or Report.[InvoiceNumber] like '%' + @rvcInvoiceNum + '%')
	And		Convert(datetime, cast(Report.[InvoiceDate] as char(11))) >= Convert(datetime, cast(@rdtFromDate as char(11)))
	And		Convert(datetime, cast(Report.[InvoiceDate] as char(11))) <= Convert(datetime, cast(@rdtToDate as char(11)))
	
END