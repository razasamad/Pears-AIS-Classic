-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And    SPECIFIC_NAME = 'usp_Generate_Salary')
      
      Drop Procedure [dbo].[usp_Generate_Salary]

Set ANSI_NULLS ON
Go

SET QUOTED_IDENTIFIER ON
Go
/******************************************************************************************
*	WARNING: 		Auto-generated SP. Do not modify under any circumstances.
*******************************************************************************************
*
*	Procedure Name: 	usp_Generate_Salary
*	Created By: 		Raza us Samad
*	Created On: 		Jan 11, 2012
*	Description: 		Generate daily production Salary
*						calls with every production record				
*
*	Modification History:
*	Who			Date			Detail
*------------------------------------------------------------------------------------------
*
******************************************************************************************/
CREATE PROCEDURE [dbo].[usp_Generate_Salary]
	@riEmployeeId		int,
	@rbiStitchCount		bigint,
	@rdtProductionDate	datetime
AS
BEGIN
	Declare	@lastMonth datetime,
			@salaryAmount money,
			@PerStitch int = 1000000,
			@remainingStitch bigint;
	
	Select	Top 1
			@lastMonth = [SalaryMonth],
			@salaryAmount = [SalaryAmount],
			@remainingStitch = [RemainingStitch]
	From	[Salary]
	Where	[FkEmployeeId] = @riEmployeeId
	Order by [SalaryMonth] Desc;
	
	
	-- if employee salary exist in some month
	If @lastMonth is not Null
	Begin
		-- for same month
		-- compare first date of this production month (get only date with removing time)
		If ( DATEADD(Day, -DAY(Convert(Date, @lastMonth))+1, Convert(Date, @lastMonth)) =
			 DATEADD(Day, -DAY(Convert(Date, @rdtProductionDate))+1, Convert(Date, @rdtProductionDate)) )
		Begin
			Set @salaryAmount = @salaryAmount + (((@remainingStitch + @rbiStitchCount) / @PerStitch) * 120)
			Set @remainingStitch = (@remainingStitch + @rbiStitchCount) % @PerStitch
			
			Update	[Salary]
			Set		[SalaryAmount] = @salaryAmount,
					[SalaryMonth] = @rdtProductionDate,
					[RemainingStitch] = @remainingStitch
			Where	fkEmployeeId = @riEmployeeId
		End
		-- for new month
		-- compare first days of these months
		Else If ( DATEADD(Day, -DAY(Convert(Date, @lastMonth))+1, Convert(Date, @lastMonth)) <
				  DATEADD(Day, -DAY(Convert(Date, @rdtProductionDate))+1, Convert(Date, @rdtProductionDate)) )
		Begin
			Set @salaryAmount = ((@remainingStitch + @rbiStitchCount) / @PerStitch) * 120
			Set @remainingStitch = (@remainingStitch + @rbiStitchCount) % @PerStitch
			
			Insert	[Salary]([fkEmployeeId], [RemainingStitch], [SalaryAmount], [SalaryMonth])
			Values	(@riEmployeeId, @remainingStitch, @salaryAmount, @rdtProductionDate)
		End
	End
	Else
	Begin
		Set @salaryAmount = ((@rbiStitchCount) / @PerStitch) * 120;
		Set @remainingStitch = @rbiStitchCount % @PerStitch;
		
		Insert	[Salary]([fkEmployeeId], [RemainingStitch], [SalaryAmount], [SalaryMonth])
		Values	(@riEmployeeId, @remainingStitch, @salaryAmount, @rdtProductionDate)
	End

	-- if this is the day of salary generation
	If( Day(@rdtProductionDate) = 28 )
		exec [dbo].[usp_Set_FixSalary] @rdtProductionDate
END