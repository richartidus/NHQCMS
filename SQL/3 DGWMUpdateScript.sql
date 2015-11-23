/* **************************************************************************************
This SQL script updates the CMS database to be usable with the DGWM extensions work
**************************************************************************************** */

--Add IMSTAM to the document types-------------------------------------------------------
BEGIN
    SET IDENTITY_INSERT [cms].[dbo].[DocumentType] ON
    
    INSERT INTO [cms].[dbo].[DocumentType] ("Id","Name","IsDeprecated","Discriminator","Archived","CanCreate","PaperTypeAbbreviaton","GroupTypeSubmissibleTo") VALUES
        (9,'IMSTAM','0','ImsDocumentType',0,1,NULL,NULL);

    SET IDENTITY_INSERT [cms].[dbo].[DocumentType] OFF
END
-----------------------------------------------------------------------------------------