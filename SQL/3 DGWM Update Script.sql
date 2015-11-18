--Add new DGWM document types to the database
BEGIN
	INSERT INTO [cms].[dbo].[DocumentType] (Name,IsDeprecated,Archived,Discriminator,CanCreate,GroupTypeSubmissibleTo)
    VALUES('AC/322',0,0,'ImsDocumentType',1,NULL)
END