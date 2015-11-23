/* ***********************************************************************************************************************************
This SQL script updates the CMS database to be 
*********************************************************************************************************************************** */
-- Update GroupTypes from  CaT--------------------------------------------------------------------------------------------------------
BEGIN
    UPDATE [cms].[dbo].[Group]
        SET Discriminator = 'NhqGroup'
    WHERE GroupType != 3;
END
---------------------------------------------------------------------------------------------------------------------------------------

-- Updates the full name---------------------------------------------------------------------------------------------------------------
BEGIN
	--The C3Board
	UPDATE [cms].[dbo].[Group]
        SET FullName = 'CONSULTATION, COMMAND AND CONTROL BOARD(C3B)'
    WHERE Id = 4;
	
	-- CAP/1
	UPDATE [cms].[dbo].[Group]
        SET FullName = 'COMMUNICATION AND INFORMATION SERVICES CAPABILITY PANEL(CIS CaP)'
    WHERE Id = 11;
	
	-- CaP/2
	UPDATE [cms].[dbo].[Group]
        SET FullName = 'NAVIGATION AND IDENTIFICATION CAPABILITY PANEL(NAV/IDENT CaP)'
    WHERE Id = 26;
	
	--CAP/3
	UPDATE [cms].[dbo].[Group]
        SET FullName = 'CIVIL/MILITARY SPECTRUM CAPABILITY PANEL'
    WHERE Id = 32;
	
	--CAP/4
	UPDATE [cms].[dbo].[Group]
        SET FullName = 'INFORMATION ASSURANCE AND CYBER DEFENCE CAPABILITY PANEL(IACD CaP)'
    WHERE Id = 37;
END
------------------------------------------------------------------------------------------------------------------------------------------