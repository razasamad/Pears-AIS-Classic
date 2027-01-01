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
	Declare	@salaryDate datetime,
			@salaryAmount money,
			
			@PerStitch int = 100000,
			
			@remainingStitch bigint,
			@insProductionDate datetime,
			@insEmployeeId int,
			@insStitchCount int,
			@currentProductionMonth datetime;
	
	Select	@insProductionDate = @rdtProductionDate,
			@insStitchCount = @rbiStitchCount,
			@insEmployeeId = @riEmployeeId

	Select	Top 1
			@salaryDate = [SalaryMonth],
			@salaryAmount = [SalaryAmount],
			@remainingStitch = [RemainingStitch]
	From	[Salary]
	Where	[FkEmployeeId] = @insEmployeeId
	Order by [SalaryMonth] Desc;
	

	-- if employee salary exist in same month
	If @salaryDate is not Null
	Begin
	
		Set @salaryDate = DATEADD(Day, -DAY(@salaryDate)+1, @salaryDate);
		Set @currentProductionMonth = DATEADD(Day, -DAY(@insProductionDate)+1, @insProductionDate);
	
		-- for same month
		-- compare first date of this production month
		If ( @salaryDate = @currentProductionMonth )
		Begin
			Set @salaryAmount = @salaryAmount + (((@remainingStitch + @insStitchCount) / @PerStitch) * 120)
			Set @remainingStitch = (@remainingStitch + @insStitchCount) % @PerStitch
			Set @insStitchCount = ((@remainingStitch + @insStitchCount) / @PerStitch) * @PerStitch
			
			Update	[Salary]
			Set		[SalaryAmount] = @salaryAmount,
					[SalaryMonth] = @insProductionDate,
					[RemainingStitch] = @remainingStitch,
					[StitchQuantity] = @insStitchCount
			Where	fkEmployeeId = @insEmployeeId
		End
		-- for new month
		-- compare first days of these months
		Else If ( @salaryDate < @currentProductionMonth )
		Begin
			Set @salaryAmount = ((@remainingStitch + @insStitchCount) / @PerStitch) * 120
			Set @remainingStitch = (@remainingStitch + @insStitchCount) % @PerStitch
			Set @insStitchCount = ((@remainingStitch + @insStitchCount) / @PerStitch) * @PerStitch

			Insert	[Salary]([fkEmployeeId], [RemainingStitch], [StitchQuantity], [SalaryAmount], [SalaryMonth])
			Values	(@insEmployeeId, @remainingStitch, @insStitchCount, @salaryAmount, @insProductionDate)
		End
	End
	Else
	Begin
		Set @salaryAmount = ((@insStitchCount) / @PerStitch) * 120;
		Set @remainingStitch = @insStitchCount % @PerStitch;
		Set @insStitchCount = (@insStitchCount / @PerStitch) * @PerStitch
		
		Insert	[Salary]([fkEmployeeId], [RemainingStitch], [StitchQuantity], [SalaryAmount], [SalaryMonth])
		Values	(@insEmployeeId, @remainingStitch, @insStitchCount, @salaryAmount, @insProductionDate)
	End

	-- if this is the day of salary generation
	--If( Day(@rdtProductionDate) = 28 )
	--	exec [dbo].[usp_Set_FixSalary] @rdtProductionDate
END