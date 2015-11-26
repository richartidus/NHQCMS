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