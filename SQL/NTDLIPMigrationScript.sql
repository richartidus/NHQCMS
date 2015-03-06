-- NTDLIP Data Migration ----------------------------------------------------------------------------------------------------
DECLARE @TempNationMatching TABLE (newNationId INT,oldNationId INT)
DECLARE @RoleMatcher TABLE (newRoleId INT, oldRoleId INT)
-- Platform Role Migration --------------------------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[PlatformRole])
BEGIN
	INSERT INTO [cms].[dbo].[PlatformRole] (Name,Archived)
	SELECT r.Role,0
	FROM [DLWGCMDB].[dbo].[NTDLIPRole] r
	GROUP BY r.Role
END
-----------------------------------------------------------------------------------------------------------------------------
-- Service Migration --------------------------------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[Service])
BEGIN
	SET IDENTITY_INSERT [cms].[dbo].[Service] ON
	INSERT INTO [cms].[dbo].[Service] (Id,Name,Archived)
	SELECT s.ID,s.[Service],0
	FROM [DLWGCMDB].[dbo].[NTDLIPService] s
	SET IDENTITY_INSERT [cms].[dbo].[Service] OFF
END
-----------------------------------------------------------------------------------------------------------------------------
-- Category Migration--------------------------------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[DataLinkCategories])
BEGIN
	SET IDENTITY_INSERT [cms].[dbo].[DataLinkCategories] ON
	INSERT INTO [cms].[dbo].[DataLinkCategories] (Id,Name,Archived)
	SELECT c.ID,c.Category,0
	FROM [DLWGCMDB].[dbo].[NTDLIPCategory] c
	SET IDENTITY_INSERT [cms].[dbo].[DataLinkCategories] OFF
END
-----------------------------------------------------------------------------------------------------------------------------
-- Priority Migration -------------------------------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[DataLinkImplementationPriority])
BEGIN
	SET IDENTITY_INSERT [cms].[dbo].[DataLinkImplementationPriority] ON
	INSERT INTO [cms].[dbo].[DataLinkImplementationPriority] (Id,Name,Archived)
	SELECT p.ID,p.[Priority],0
	FROM [DLWGCMDB].[dbo].[NTDLIPPriority] p
	SET IDENTITY_INSERT [cms].[dbo].[DataLinkImplementationPriority] OFF
END

-----------------------------------------------------------------------------------------------------------------------------
----- populate the nation matching table ------------------------------------------------------------------------------------
INSERT INTO @TempNationMatching(newNationId,oldNationId)
SELECT NewNation.Id,OldNation.NationID
FROM [DLWGCMDB].DBO.Nation OldNation
INNER JOIN [cms].dbo.DocumentOwner NewNation
ON OldNation.[3Character] COLLATE DATABASE_DEFAULT = NewNation.Abbreviation COLLATE DATABASE_DEFAULT
-----------------------------------------------------------------------------------------------------------------------------
-- populate Role Matching table ---------------------------------------------------------------------------------------------
INSERT INTO @RoleMatcher(newRoleId,oldRoleId)
SELECT pr.Id,r.ID
FROM [DLWGCMDB].[dbo].[NTDLIPRole] r
JOIN [cms].[dbo].[PlatformRole] pr
ON r.[Role] COLLATE DATABASE_DEFAULT = pr.Name COLLATE DATABASE_DEFAULT
-----------------------------------------------------------------------------------------------------------------------------
--Last Modified By UserID----------------------------------------------------------------------------------------------------
DECLARE @LastModifiedById INT
SELECT TOP 1 @LastModifiedById=Id FROM [cms].[dbo].[User] 
-----------------------------------------------------------------------------------------------------------------------------
-- Platform Migration--------------------------------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[Platform])
BEGIN
	SET IDENTITY_INSERT [cms].[dbo].[Platform] ON
	INSERT INTO [cms].[dbo].[Platform] (Id,Name,ServiceId,OwnerId,RetirementDate,ReviewDate,LastModifiedById,SourceReleaseDate,PlatformRoleId,Archived,[Version],Comment,StartDate,EndDate)
	SELECT p.ID,p.[Platform],p.[Service],nm.newNationId,CONVERT(DATETIME,p.RetirementDate,110),CONVERT(DATETIME,p.ReviewDate,110),@LastModifiedById,CONVERT(DATETIME,p.SourceReleaseDate,110),rm.newRoleId,0,v.Version,v.Comment,v.StartDate,v.EndDate
	FROM [DLWGCMDB].[dbo].[NTDLIPPlatform] p
	JOIN @TempNationMatching nm
	ON p.Nation=nm.oldNationId
	JOIN @RoleMatcher rm
	ON p.[Role] = rm.oldRoleId
	LEFT JOIN [DLWGCMDB].[dbo].[NTDLIPVersion] v on p.Version = v.ID
	WHERE P.[Role] IS NOT NULL
	AND p.RetirementDate>'0001-01-01'
	AND p.SourceReleaseDate>'0001-01-01'

	INSERT INTO [cms].[dbo].[Platform] (Id,Name,ServiceId,OwnerId,RetirementDate,ReviewDate,LastModifiedById,SourceReleaseDate,PlatformRoleId,Archived,[Version],Comment,StartDate,EndDate)
	SELECT p.ID,p.[Platform],p.[Service],nm.newNationId,CONVERT(DATETIME,'1901-01-01',110),CONVERT(DATETIME,p.ReviewDate,110),@LastModifiedById,CONVERT(DATETIME,p.SourceReleaseDate,110),rm.newRoleId,0,v.[Version],v.Comment,v.StartDate,v.EndDate
	FROM [DLWGCMDB].[dbo].[NTDLIPPlatform] p
	JOIN @TempNationMatching nm
	ON p.Nation=nm.oldNationId
	JOIN @RoleMatcher rm
	ON p.[Role] = rm.oldRoleId
	LEFT JOIN [DLWGCMDB].[dbo].[NTDLIPVersion] v on p.Version = v.ID
	WHERE P.[Role] IS NOT NULL
	AND p.RetirementDate='0001-01-01'
	AND p.SourceReleaseDate>'0001-01-01'

	INSERT INTO [cms].[dbo].[Platform] (Id,Name,ServiceId,OwnerId,RetirementDate,ReviewDate,LastModifiedById,SourceReleaseDate,PlatformRoleId,Archived,[Version],Comment,StartDate,EndDate)
	SELECT p.ID,p.[Platform],p.[Service],nm.newNationId,CONVERT(DATETIME,p.RetirementDate,110),CONVERT(DATETIME,p.ReviewDate,110),@LastModifiedById,CONVERT(DATETIME,'1901-01-01',110),rm.newRoleId,0,v.[Version],v.Comment,v.StartDate,v.EndDate
	FROM [DLWGCMDB].[dbo].[NTDLIPPlatform] p
	JOIN @TempNationMatching nm
	ON p.Nation=nm.oldNationId
	JOIN @RoleMatcher rm
	ON p.[Role] = rm.oldRoleId
	LEFT JOIN [DLWGCMDB].[dbo].[NTDLIPVersion] v on p.Version = v.ID
	WHERE P.[Role] IS NOT NULL
	AND p.RetirementDate>'0001-01-01'
	AND p.SourceReleaseDate='0001-01-01'

	INSERT INTO [cms].[dbo].[Platform] (Id,Name,ServiceId,OwnerId,RetirementDate,ReviewDate,LastModifiedById,SourceReleaseDate,PlatformRoleId,Archived,[Version],Comment,StartDate,EndDate)
	SELECT p.ID,p.[Platform],p.[Service],nm.newNationId,CONVERT(DATETIME,p.RetirementDate),CONVERT(DATETIME,p.ReviewDate),@LastModifiedById,CONVERT(DATETIME,p.SourceReleaseDate),p.[Role],0,v.[Version],v.Comment,v.StartDate,v.EndDate
	FROM [DLWGCMDB].[dbo].[NTDLIPPlatform] p
	JOIN @TempNationMatching nm
	ON p.Nation=nm.oldNationId
	LEFT JOIN [DLWGCMDB].[dbo].[NTDLIPVersion] v on p.Version = v.ID
	WHERE P.[Role] IS NULL
	AND p.RetirementDate>'0001-01-01'
	AND p.SourceReleaseDate>'0001-01-01'

	INSERT INTO [cms].[dbo].[Platform] (Id,Name,ServiceId,OwnerId,RetirementDate,ReviewDate,LastModifiedById,SourceReleaseDate,PlatformRoleId,Archived,[Version],Comment,StartDate,EndDate)
	SELECT p.ID,p.[Platform],p.[Service],nm.newNationId,CONVERT(DATETIME,'1901-01-01'),CONVERT(DATETIME,p.ReviewDate),@LastModifiedById,CONVERT(DATETIME,p.SourceReleaseDate),p.[Role],0,v.[Version],v.Comment,v.StartDate,v.EndDate
	FROM [DLWGCMDB].[dbo].[NTDLIPPlatform] p
	JOIN @TempNationMatching nm
	ON p.Nation=nm.oldNationId
	LEFT JOIN [DLWGCMDB].[dbo].[NTDLIPVersion] v on p.Version = v.ID
	WHERE P.[Role] IS NULL
	AND p.RetirementDate='0001-01-01'
	AND p.SourceReleaseDate>'0001-01-01'

	INSERT INTO [cms].[dbo].[Platform] (Id,Name,ServiceId,OwnerId,RetirementDate,ReviewDate,LastModifiedById,SourceReleaseDate,PlatformRoleId,Archived,[Version],Comment,StartDate,EndDate)
	SELECT p.ID,p.[Platform],p.[Service],nm.newNationId,CONVERT(DATETIME,p.RetirementDate),CONVERT(DATETIME,p.ReviewDate),@LastModifiedById,CONVERT(DATETIME,'1901-01-01'),p.[Role],0,v.[Version],v.Comment,v.StartDate,v.EndDate
	FROM [DLWGCMDB].[dbo].[NTDLIPPlatform] p
	JOIN @TempNationMatching nm
	ON p.Nation=nm.oldNationId
	LEFT JOIN [DLWGCMDB].[dbo].[NTDLIPVersion] v on p.Version = v.ID
	WHERE P.[Role] IS NULL
	AND p.RetirementDate>'0001-01-01'
	AND p.SourceReleaseDate='0001-01-01'
	SET IDENTITY_INSERT [cms].[dbo].[Platform] OFF
END
-----------------------------------------------------------------------------------------------------------------------------
-- Temporary manual insert of problem platforms all other missing ones are NATO and dont have an entity entry ---------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[Platform] WHERE ID=1)
BEGIN
	SET IDENTITY_INSERT [cms].[dbo].[Platform] ON
	INSERT INTO [cms].[dbo].[Platform] (Id,Name,ServiceId,OwnerId,RetirementDate,ReviewDate,LastModifiedById,SourceReleaseDate,PlatformRoleId,Archived,[Version],Comment)
	VALUES (1,'TAC/MOBILE',2,29,CONVERT(DATETIME,'1901-01-01'),CONVERT(DATETIME,'2012-11-07'),@LastModifiedById,CONVERT(DATETIME,'1901-01-01'),NULL,0,'MAST','1. Data drawn from JTDLMP June 2000  2.  TAC = Tactical  3. MAST = Mobile Ashore Support Terminal'),
	(347,'F-16',1,21,null,CONVERT(DATETIME,'2013-10-30'),@LastModifiedById,CONVERT(DATETIME,'2013-10-30'),null,0,null,null),
	(480,'rtyrty',6,308,85,CONVERT(DATETIME,'2014-01-15'),@LastModifiedById,CONVERT(DATETIME,'2014-01-15'),112,0,null,null)
	SET IDENTITY_INSERT [cms].[dbo].[Platform] OFF
END
-----------------------------------------------------------------------------------------------------------------------------
-- DataLink Migration -------------------------------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[DataLink])
BEGIN
	SET IDENTITY_INSERT [cms].[dbo].[DataLink] ON
	INSERT INTO [cms].[dbo].[DataLink] (Id,CategoryId,Name,Archived)
	SELECT d.ID,d.Category,d.DataLink,0
	FROM [DLWGCMDB].[dbo].[NTDLIPDataLink] d
	SET IDENTITY_INSERT [cms].[dbo].[DataLink] OFF
END
-----------------------------------------------------------------------------------------------------------------------------
-- Platform Datalink Priority Migration -------------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[DataLinkImplementationDetail])
BEGIN
	SET IDENTITY_INSERT [cms].[dbo].[DataLinkImplementationDetail] ON
	INSERT INTO [cms].[dbo].[DataLinkImplementationDetail] (Id,PlatformId,DataLinkId,PriorityId,StartDate,EndDate,[Status],Archived)
	SELECT p.ID,p.PlatformID,p.DataLinkID,p.PriorityID,p.StartDate,p.EndDate,2,0
	FROM [DLWGCMDB].dbo.[NTDLIPPlatform_DL_Priority] p
	WHERE P.RAGStatus LIKE '%Y%'
	AND p.PlatformID NOT IN (15,34,242,299)

	INSERT INTO [cms].[dbo].[DataLinkImplementationDetail] (Id,PlatformId,DataLinkId,PriorityId,StartDate,EndDate,[Status],Archived)
	SELECT p.ID,p.PlatformID,p.DataLinkID,p.PriorityID,p.StartDate,p.EndDate,1,0
	FROM [DLWGCMDB].dbo.[NTDLIPPlatform_DL_Priority] p
	WHERE P.RAGStatus LIKE '%G%'
	AND p.PlatformID NOT IN (15,34,242,299)

	INSERT INTO [cms].[dbo].[DataLinkImplementationDetail] (Id,PlatformId,DataLinkId,PriorityId,StartDate,EndDate,[Status],Archived)
	SELECT p.ID,p.PlatformID,p.DataLinkID,p.PriorityID,p.StartDate,p.EndDate,3,0
	FROM [DLWGCMDB].dbo.[NTDLIPPlatform_DL_Priority] p
	WHERE P.RAGStatus LIKE '%R%'
	AND p.PlatformID NOT IN (15,34,242,299)

	INSERT INTO [cms].[dbo].[DataLinkImplementationDetail] (Id,PlatformId,DataLinkId,PriorityId,StartDate,EndDate,[Status],Archived)
	SELECT p.ID,p.PlatformID,p.DataLinkID,p.PriorityID,p.StartDate,p.EndDate,1,0
	FROM [DLWGCMDB].dbo.[NTDLIPPlatform_DL_Priority] p
	WHERE P.RAGStatus LIKE ''
	AND p.PlatformID NOT IN (15,34,242,299)

	SET IDENTITY_INSERT [cms].[dbo].[DataLinkImplementationDetail] OFF
END
-----------------------------------------------------------------------------------------------------------------------------
-----------------------------------------------------------------------------------------------------------------------------