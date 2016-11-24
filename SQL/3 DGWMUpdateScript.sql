/* ***********************************************************************************************************************************
This SQL script updates the CMS database to be usable with the DGWM extensions work
*********************************************************************************************************************************** */

--Add IMSTAM to the document types-------------------------------------------------------
BEGIN
    SET IDENTITY_INSERT [cms].[dbo].[DocumentType] ON
    
    INSERT INTO [cms].[dbo].[DocumentType] ("Id","Name","IsDeprecated","Discriminator","Archived","CanCreate","PaperTypeAbbreviaton","GroupTypeSubmissibleTo") VALUES
        (9,'IMSTAM','0','ImsDocumentType',0,1,NULL,NULL),
        (10,'NHQC3S','0','ImsDocumentType',0,1,NULL,NULL),
        (11,'IMSWM','0','ImsDocumentType',0,1,NULL,NULL),
        (12,'IMSM','0','ImsDocumentType',0,1,NULL,NULL),
        (13,'MCM','0','ImsDocumentType',0,1,NULL,NULL);

    SET IDENTITY_INSERT [cms].[dbo].[DocumentType] OFF
END
-----------------------------------------------------------------------------------------

--Create an NHQC3S group to submit documents to------------------------------------------
BEGIN
    
    --Create a support staff for NHQ Support Staff
    SET IDENTITY_INSERT [cms].[dbo].[NatoWorkingStructure] ON;
    INSERT INTO [cms].[dbo].[NatoWorkingStructure] ("Id", "Name", "Archived") VALUES
        (344, N'NHQ Support Staff', 0);
    SET IDENTITY_INSERT [cms].[dbo].[NatoWorkingStructure] OFF;

    SET IDENTITY_INSERT [cms].[dbo].[DocumentOwner] ON;
    INSERT INTO [cms].[dbo].[DocumentOwner] ("Id", "Abbreviation") VALUES
        (344, N'NHQSS');
    SET IDENTITY_INSERT [cms].[dbo].[DocumentOwner] OFF;

    INSERT INTO [cms].[dbo].[SupportStaff]("Id") VALUES(344);
    
    --Create the NHQ group  
    SET IDENTITY_INSERT [cms].[dbo].[Group] ON
    
        INSERT INTO [cms].[dbo].[Group] ("Id", "Name", "Parent_Id", "DocumentPrefix", "GroupType", "Archived", "SupportStaff_Id") VALUES
            (49, 'NHQC3S', NULL, NULL, 4, 0, 344);

    SET IDENTITY_INSERT [cms].[dbo].[Group] OFF
END
-----------------------------------------------------------------------------------------

--Add Branches used in the creation of NHQC3S document-----------------------------------

BEGIN
    
    SET IDENTITY_INSERT [cms].[dbo].[Branch] ON;

    INSERT INTO [cms].[dbo].[Branch]("Id","Name","Archived") VALUES
        (1, 'C3B', 0),
        (2, 'C3CAM', 0),
        (3, 'DIR', 0),
        (4, 'ECO', 0),
        (5, 'External', 0),
        (6, 'IACDB', 0),
        (7, 'ISB', 0),
        (8, 'NIMA', 0),
        (9, 'NISCO', 0),
        (10, 'NPMA', 0),
        (11, 'NSAB', 0),
        (12, 'ORPB', 0),
        (13, 'PPAB', 0),
        (14, 'SC3IB', 0);

    SET IDENTITY_INSERT [cms].[dbo].[Branch] OFF;

END
-----------------------------------------------------------------------------------------

--Add default IMS header logos-----------------------------------------------------------
BEGIN
    SET IDENTITY_INSERT [cms].[dbo].[ImsHeaderLogo] ON;
    INSERT [cms].[dbo].[ImsHeaderLogo] ([Id], [DisplayName], [ImsDocumentTypeId], [DraftHeader], [ImageFileName], [Archived]) VALUES
        (1, N'AC/322 NAC', 8, 0, N'5fc12083-f949-4901-b2e2-8b161db57d13.png', 0),
        (2, N'Draft Projet', 8, 1, N'28cba1ce-19e7-4386-9f3e-acf53d1ac2d0.png', 0),
        (3, N'IS Header', 8, 0, N'80ac73b3-a3b7-4737-9bff-d7983d29f08c.png', 0);
    SET IDENTITY_INSERT [cms].[dbo].[ImsHeaderLogo] OFF;
END
-----------------------------------------------------------------------------------------
