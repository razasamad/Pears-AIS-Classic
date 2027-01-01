-- Drop stored procedure if it already exists
If Exists (Select *
           From   INFORMATION_SCHEMA.ROUTINES
           Where  SPECIFIC_SCHEMA = 'dbo'
           And	  SPECIFIC_NAME = 'usp_Get_PartyDesign')
	
	Drop Procedure usp_Get_PartyDesign
Go
Set ANSI_NULLS On
Go
Set QUOTED_IDENTIFIER On
Go
/***************************************************************
Module      : usp_Get_PartyDesign
Created By  : Raza us Samad (raza)
Created On  : Dec 25, 2011
Description : get Member info against LoginId
****************************************************************
Who            Date           Description
****************************************************************

***************************************************************/ 
-- Procedure Block
CREATE PROCEDURE usp_Get_PartyDesign
		@rvcPartyName		varchar(50),
		@riPartyDesignID	int,
		@riPartyID			int
AS
BEGIN

	Select	PD.[PkPartyDesignID],PD.[FkPartyID],Pty.[PartyName] 'Party',Dgn.[DesignName] 'D-Name',Dgn.[DesignNumber] 'Design #',
			cast(PD.[CostPerMStitches] as decimal(6,2)) 'Rate'
	
	From	[PartyDesign] PD	
	Inner Join Party Pty On Pty.PkPartyID = PD.FkPartyID
	Inner Join Design Dgn On Dgn.PkDesignID = PD.FkDesignID
	
	Where	(@riPartyDesignID = 0 Or PD.[PkPartyDesignID] = @riPartyDesignID)
	And		(@riPartyID = 0 Or PD.[FkPartyID] = @riPartyID)
	And		(@rvcPartyName = '' Or Pty.PartyName like '%' + @rvcPartyName + '%')
	
END