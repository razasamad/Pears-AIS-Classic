-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_CostCalculationPrint')
	
	Drop Procedure usp_Get_CostCalculationPrint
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
CREATE PROCEDURE usp_Get_CostCalculationPrint
      @rvcMachineNum	varchar(50),
      @rvcDesignNum		varchar(50),
      @rvcShift			varchar(50),
      @rdtFromDate		datetime,
      @rdtToDate		datetime
AS
BEGIN

	Select	Report.*
	From	vwCostCalculationPrint Report
	Where	(@rvcMachineNum = '' Or Report.[MachineNumber] like '%' + @rvcMachineNum + '%')
	And		(@rvcDesignNum = '' Or Report.[DesignNumber] like '%' + @rvcDesignNum + '%')
	And		(@rvcShift = '' Or Report.[Shift] like '%' + @rvcShift + '%')
	And		Convert(datetime, cast(Report.[ProductionDate] as char(11))) >= Convert(datetime, cast(@rdtFromDate as char(11)))
	And		Convert(datetime, cast(Report.[ProductionDate] as char(11))) <= Convert(datetime, cast(@rdtToDate as char(11)))
	
END