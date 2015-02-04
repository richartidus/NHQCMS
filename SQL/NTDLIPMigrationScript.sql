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
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[Category])
BEGIN
	SET IDENTITY_INSERT [cms].[dbo].[Category] ON
	INSERT INTO [cms].[dbo].[Category] (Id,Name,Archived)
	SELECT c.ID,c.Category,0
	FROM [DLWGCMDB].[dbo].[NTDLIPCategory] c
	SET IDENTITY_INSERT [cms].[dbo].[Category] OFF
END
-----------------------------------------------------------------------------------------------------------------------------
-- Priority Migration -------------------------------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[Priority])
BEGIN
	SET IDENTITY_INSERT [cms].[dbo].[Priority] ON
	INSERT INTO [cms].[dbo].[Priority] (Id,Name,Archived)
	SELECT p.ID,p.[Priority],0
	FROM [DLWGCMDB].[dbo].[NTDLIPPriority] p
	SET IDENTITY_INSERT [cms].[dbo].[Priority] OFF
END
-----------------------------------------------------------------------------------------------------------------------------
-- Version Migration --------------------------------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[PlatformVersion])
BEGIN
	SET IDENTITY_INSERT [cms].[dbo].[PlatformVersion] ON
	INSERT INTO [cms].[dbo].[PlatformVersion] (Id,Name,Comment,StartDate,EndDate,Archived)
	SELECT v.ID,v.[Version],v.Comment,v.StartDate,v.EndDate,0
	FROM [DLWGCMDB].[dbo].[NTDLIPVersion] v
	SET IDENTITY_INSERT [cms].[dbo].[PlatformVersion] OFF
END
-----------------------------------------------------------------------------------------------------------------------------
----- populate the nation matching table ------------------------------------------------------------------------------------
INSERT INTO @TempNationMatching(newNationId,oldNationId)
SELECT NewNation.Id,OldNation.NationID
FROM [DLWGCMDB].DBO.Nation OldNation
INNER JOIN [cms].dbo.ParticipatingEntity NewNation
ON OldNation.[3Character] COLLATE DATABASE_DEFAULT = NewNation.Abbreviation COLLATE DATABASE_DEFAULT
-----------------------------------------------------------------------------------------------------------------------------
-- populate Role Matching table ---------------------------------------------------------------------------------------------
INSERT INTO @RoleMatcher(newRoleId,oldRoleId)
SELECT pr.Id,r.ID
FROM [DLWGCMDB].[dbo].[NTDLIPRole] r
JOIN [cms].[dbo].[PlatformRole] pr
ON r.[Role] COLLATE DATABASE_DEFAULT = pr.Name COLLATE DATABASE_DEFAULT
-----------------------------------------------------------------------------------------------------------------------------
-- Platform Migration--------------------------------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[Platform])
BEGIN
	SET IDENTITY_INSERT [cms].[dbo].[Platform] ON
	INSERT INTO [cms].[dbo].[Platform] (Id,Name,ServiceId,NationId,VersionId,RetirementDate,ReviewDate,LastModifiedBy,SourceReleaseDate,PlatformRoleId,Archived)
	SELECT p.ID,p.[Platform],p.[Service],nm.newNationId,p.[Version],CONVERT(DATETIME,p.RetirementDate,110),CONVERT(DATETIME,p.ReviewDate,110),1,CONVERT(DATETIME,p.SourceReleaseDate,110),rm.newRoleId,0
	FROM [DLWGCMDB].[dbo].[NTDLIPPlatform] p
	JOIN @TempNationMatching nm
	ON p.Nation=nm.oldNationId
	JOIN @RoleMatcher rm
	ON p.[Role] = rm.oldRoleId
	WHERE P.[Role] IS NOT NULL
	AND p.RetirementDate>'0001-01-01'
	AND p.SourceReleaseDate>'0001-01-01'

	INSERT INTO [cms].[dbo].[Platform] (Id,Name,ServiceId,NationId,VersionId,RetirementDate,ReviewDate,LastModifiedBy,SourceReleaseDate,PlatformRoleId,Archived)
	SELECT p.ID,p.[Platform],p.[Service],nm.newNationId,p.[Version],CONVERT(DATETIME,'1901-01-01',110),CONVERT(DATETIME,p.ReviewDate,110),1,CONVERT(DATETIME,p.SourceReleaseDate,110),rm.newRoleId,0
	FROM [DLWGCMDB].[dbo].[NTDLIPPlatform] p
	JOIN @TempNationMatching nm
	ON p.Nation=nm.oldNationId
	JOIN @RoleMatcher rm
	ON p.[Role] = rm.oldRoleId
	WHERE P.[Role] IS NOT NULL
	AND p.RetirementDate='0001-01-01'
	AND p.SourceReleaseDate>'0001-01-01'

	INSERT INTO [cms].[dbo].[Platform] (Id,Name,ServiceId,NationId,VersionId,RetirementDate,ReviewDate,LastModifiedBy,SourceReleaseDate,PlatformRoleId,Archived)
	SELECT p.ID,p.[Platform],p.[Service],nm.newNationId,p.[Version],CONVERT(DATETIME,p.RetirementDate,110),CONVERT(DATETIME,p.ReviewDate,110),1,CONVERT(DATETIME,'1901-01-01',110),rm.newRoleId,0
	FROM [DLWGCMDB].[dbo].[NTDLIPPlatform] p
	JOIN @TempNationMatching nm
	ON p.Nation=nm.oldNationId
	JOIN @RoleMatcher rm
	ON p.[Role] = rm.oldRoleId
	WHERE P.[Role] IS NOT NULL
	AND p.RetirementDate>'0001-01-01'
	AND p.SourceReleaseDate='0001-01-01'

	INSERT INTO [cms].[dbo].[Platform] (Id,Name,ServiceId,NationId,VersionId,RetirementDate,ReviewDate,LastModifiedBy,SourceReleaseDate,PlatformRoleId,Archived)
	SELECT p.ID,p.[Platform],p.[Service],nm.newNationId,p.[Version],CONVERT(DATETIME,p.RetirementDate),CONVERT(DATETIME,p.ReviewDate),1,CONVERT(DATETIME,p.SourceReleaseDate),p.[Role],0
	FROM [DLWGCMDB].[dbo].[NTDLIPPlatform] p
	JOIN @TempNationMatching nm
	ON p.Nation=nm.oldNationId
	JOIN @RoleMatcher rm
	ON p.[Role] = rm.oldRoleId
	WHERE P.[Role] IS NULL
	AND p.RetirementDate>'0001-01-01'
	AND p.SourceReleaseDate>'0001-01-01'

	INSERT INTO [cms].[dbo].[Platform] (Id,Name,ServiceId,NationId,VersionId,RetirementDate,ReviewDate,LastModifiedBy,SourceReleaseDate,PlatformRoleId,Archived)
	SELECT p.ID,p.[Platform],p.[Service],nm.newNationId,p.[Version],CONVERT(DATETIME,'1901-01-01'),CONVERT(DATETIME,p.ReviewDate),1,CONVERT(DATETIME,p.SourceReleaseDate),p.[Role],0
	FROM [DLWGCMDB].[dbo].[NTDLIPPlatform] p
	JOIN @TempNationMatching nm
	ON p.Nation=nm.oldNationId
	JOIN @RoleMatcher rm
	ON p.[Role] = rm.oldRoleId
	WHERE P.[Role] IS NULL
	AND p.RetirementDate='0001-01-01'
	AND p.SourceReleaseDate>'0001-01-01'

	INSERT INTO [cms].[dbo].[Platform] (Id,Name,ServiceId,NationId,VersionId,RetirementDate,ReviewDate,LastModifiedBy,SourceReleaseDate,PlatformRoleId,Archived)
	SELECT p.ID,p.[Platform],p.[Service],nm.newNationId,p.[Version],CONVERT(DATETIME,p.RetirementDate),CONVERT(DATETIME,p.ReviewDate),1,CONVERT(DATETIME,'1901-01-01'),p.[Role],0
	FROM [DLWGCMDB].[dbo].[NTDLIPPlatform] p
	JOIN @TempNationMatching nm
	ON p.Nation=nm.oldNationId
	JOIN @RoleMatcher rm
	ON p.[Role] = rm.oldRoleId
	WHERE P.[Role] IS NULL
	AND p.RetirementDate>'0001-01-01'
	AND p.SourceReleaseDate='0001-01-01'
	SET IDENTITY_INSERT [cms].[dbo].[Platform] OFF
END
-----------------------------------------------------------------------------------------------------------------------------
-----------------------------------------------------------------------------------------------------------------------------