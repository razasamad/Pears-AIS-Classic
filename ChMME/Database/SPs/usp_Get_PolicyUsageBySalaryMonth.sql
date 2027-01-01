-- Drop stored procedure if it already exists
If Exists ( Select *
            From   INFORMATION_SCHEMA.ROUTINES
            Where  SPECIFIC_SCHEMA = 'dbo'
            And	  SPECIFIC_NAME = 'usp_Get_PolicyUsageBySalaryMonth' )
	
	Drop Procedure usp_Get_PolicyUsageBySalaryMonth
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_PolicyUsageBySalaryMonth
Created By  : Raza us Samad (raza)
Created On  : Jan 09, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

****************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Get_PolicyUsageBySalaryMonth
      @rdtPaymentMonth		datetime
AS
BEGIN

	Select	PU.[FkPolicyID]
	From	PolicyUsage PU
	Where	MONTH(PU.[SalaryMonth]) = MONTH(@rdtPaymentMonth)
	And		Year(PU.[SalaryMonth]) = Year(@rdtPaymentMonth)
	
END