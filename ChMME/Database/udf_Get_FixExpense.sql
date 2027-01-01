-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And    SPECIFIC_NAME = 'udf_Get_FixExpense')
      
      Drop Function [dbo].[udf_Get_FixExpense]

Set ANSI_NULLS ON
Go

SET QUOTED_IDENTIFIER ON
Go
/******************************************************************************************
*	WARNING: 		Auto-generated SP. Do not modify under any circumstances.
*******************************************************************************************
*
*	Procedure Name: 	udf_Get_FixExpense
*	Created By: 		Raza us Samad
*	Created On: 		Jan 15, 2012
*	Description: 		calculate fix expense in range
*						call by employee salary
*
*	Modification History:
*	Who			Date			Detail
*------------------------------------------------------------------------------------------
*
******************************************************************************************/
CREATE FUNCTION [dbo].[udf_Get_FixExpense]
(
	@rdtFromDate	datetime,
	@rdtToDate		datetime
)
Returns @tempExp Table(ExpenseMonth datetime, ExpenseName varchar(50), ExpenseAmount money)
AS
BEGIN
	Declare	@monthRange int
	
	-- count months difference
	Set @monthRange = DATEDIFF(Month, Convert(Date, @rdtFromDate), Convert(Date, @rdtToDate))
	
	-- then print that much times
	While( @monthRange >= 0 )
	Begin
		Insert	@tempExp
		Select	Convert(Date, DateAdd(Month, @monthRange, @rdtFromDate)) As 'Month', e.[ExpenseName], e.[ExpenseAmount]
		From	[FixExpense] e
		
		Set @monthRange = @monthRange - 1
	End
		
	Return
END