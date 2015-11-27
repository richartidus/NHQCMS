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
/* **************************************************************************************
This SQL script updates the CMS database to be usable with the DGWM extensions work
**************************************************************************************** */

--Add IMSTAM to the document types-------------------------------------------------------
BEGIN
    SET IDENTITY_INSERT [cms].[dbo].[DocumentType] ON
    
    INSERT INTO [cms].[dbo].[DocumentType] ("Id","Name","IsDeprecated","Discriminator","Archived","CanCreate","PaperTypeAbbreviaton","GroupTypeSubmissibleTo") VALUES
        (9,'IMSTAM','0','ImsDocumentType',0,1,NULL,NULL),
        (11,'IMSWM','0','ImsDocumentType',0,1,NULL,NULL),
        (12,'IMSM','0','ImsDocumentType',0,1,NULL,NULL),
        (13,'MCM','0','ImsDocumentType',0,1,NULL,NULL);

    SET IDENTITY_INSERT [cms].[dbo].[DocumentType] OFF
END
-----------------------------------------------------------------------------------------

--Create an NHQC3S group to submit documents to------------------------------------------
BEGIN
    
    --Create a support staff for NHQ Support Staff
    SET IDENTITY_INSERT [cms].[dbo].[DocumentOwner] ON;
    
        INSERT INTO [cms].[dbo].[DocumentOwner] ("Id", "Name", "Abbreviation","Archived") VALUES
            (344, N'NHQ Support Staff', N'NHQSS',0);
    
    SET IDENTITY_INSERT [cms].[dbo].[DocumentOwner] OFF;

    --Add it to support staff
    INSERT INTO [cms].[dbo].[SupportStaff]("Id") VALUES(344);
    
    --Create the NHQ group  
    SET IDENTITY_INSERT [cms].[dbo].[Group] ON
    
        INSERT INTO [cms].[dbo].[Group] ("Id", "Name", "ParentId","DocumentPrefix","GroupType","Archived","Discriminator", "SupportStaffId") VALUES
            (49, 'NHQC3S', NULL, NULL, 4,0,'NhqGroup',344);

    SET IDENTITY_INSERT [cms].[dbo].[Group] OFF
END
-----------------------------------------------------------------------------------------
