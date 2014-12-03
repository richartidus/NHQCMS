---- INSERT standard data INTO the new DB  --------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[Classification])
BEGIN
	SET IDENTITY_INSERT [cms].[dbo].[Classification] ON;
	INSERT INTO [cms].[dbo].[Classification] ("Id", "Name", "InternetTransmissible") VALUES
	(1, 'NATO Unclassified', 'True'),
	(2, 'NATO/EAPC Unclassified', 'True');
	SET IDENTITY_INSERT [cms].[dbo].[Classification] OFF;

	SET IDENTITY_INSERT [cms].[dbo].[Community] ON;
	INSERT INTO [cms].[dbo].[Community] ("Id", "Name") VALUES
	(3, 'EAPC'),
	(1, 'NATO Full'),
	(4, 'PfP');
	SET IDENTITY_INSERT [cms].[dbo].[Community] OFF;

	SET IDENTITY_INSERT [cms].[dbo].[Group] ON;
	INSERT INTO [cms].[dbo].[Group] ("Id", "Name", "ParentId","DocumentPrefix","GroupType") VALUES
	(3, 'TDL CaT', 11,'TDL',3),
	(4, 'C3 Board', NULL,'AC/322',1),
	(5, 'MC3 CaT', 4,'MC3',3),
	(6, 'NIMA', 4,'NIMA',0),
	(7, 'Architecture CaT', 4,'Architecture',3),
	(8, 'Interop Profiles CaT', 4,'Interop Profiles',3),
	(9, 'Tiger Team TOR', 4,'Tiger Team',0),
	(10, 'NPMA-NPAG', 4,'NPMA-NPAG',0),
	(11, 'CaP/1 CIS', 4,'AC/322(CP1)',2),
	(12, 'TDL CaT ITS', 3,'TDL ITS',3),
	(13, 'TDL CaT NMS', 3,'TDL NMS',3),
	(14, 'TDL CaT XMLS', 3,'TDL XMLS',3),
	(15, 'ALTBMD Workshop',3, 'TDL ALTBMDWS',3),
	(16, 'Link 22 Transition Workshop', 3,'TDL L22TWS',3),
	(17, 'NTDLS', 3,'NTDLS',3),
	(18, 'LOS Comms CaT', 11,'LOS Comms',3),
	(19, 'NACPWS', 18,'NACPWS',3),
	(20, 'BLOS Comms', 18,'BLOS Comms',3),
	(21, 'MTF CaT', 11,'MTF',3),
	(22, 'SATCOM CaT', 11,'SATCOM',3),
	(23, 'Network AND Security', 11,'Network AND Security',3),
	(24, 'IIS CaT', 11,'IIS',3),
	(25, 'NSG', 24,'NSG',3),
	(26, 'CaP/2 Nav/Ident', 4,'AC/322(CP2)',2),
	(27, 'FFT CaT', 26,'FFT',3),
	(28, 'BCID CaT', 26,'BCID',3),
	(29, 'IFF CaT', 26,'IFF',3),
	(30, 'NAVWAR CaT',26, 'NAVWAR',3),
	(32, 'CaP/3 Civ/Mil Spectrum', 4,'AC/322(CP3)',2),
	(33, 'SpA CaT',32,'SpA',3),
	(34, 'WRC15 CaT', 32,'WRC15',3),
	(35, 'ISTCCT', 32,'ISTCCT',3),
	(36, 'UHF REORG CaT', 32,'UHF REORG',3),
	(37, 'CaP/4 IA & Cyber Defence', 4,'AC/322(CP4)',2),
	(38, 'IA CD Workshops', NULL,NULL,3),
	(39, 'Crypto CaT', 37,'Crypto',3),
	(40, 'Common Criteria CaT',37,'Common Criteria',3),
	(41, 'Cyber Defence CaT', 37,'Cyber Defence',3),
	(42, 'Interop Assessment', NULL,NULL,3),
	(43, 'C3B CFI', 37,'C3B CFI',3),
	(44, 'NCPAC Workshop', 37,'NCPACWS',3),
	(45, 'SC (CISS)', 37,'SC (CISS)',3),
	(47, 'Meta Data Harmonisation', 37,'Meta Data Harmonisation',3),
	(48, 'WECDIS CaT', 37,'WECDIS',3);
	SET IDENTITY_INSERT [cms].[dbo].[Group] OFF;

	SET IDENTITY_INSERT [dbo].[ParticipatingEntity] ON;

INSERT INTO "ParticipatingEntity"("Id", "Name", "Abbreviation","Type","Archived") VALUES
	(2, 'Albania', 'ALB',0,0),
	(3, 'Belgium', 'BEL',0,0),
	(4, 'Bulgaria', 'BGR', 0,0),
	(5, 'Canada', 'CAN', 0,0),
	(6, 'Czech Republic','CZE',0,0),
	(7, 'Denmark', 'DNK',0,0),
	(8, 'Estonia', 'EST', 0,0),
	(9, 'France', 'FRA', 0,0),
	(10, 'Germany', 'DEU',0,0),
	(11, 'Greece', 'GRC',0,0),
	(12, 'Croatia', 'HRV',0,0),
	(13, 'Hungary', 'HUN',0,0),
	(14, 'Iceland', 'ISL', 0,0),
	(15, 'Italy', 'ITA',0,0),
	(16, 'Latvia', 'LVA',0,0),
	(17, 'Lithuania', 'LTU',0,0),
	(18, 'Luxembourg', 'LUX',0,0),
	(19, 'Netherlands', 'NLD',0,0),
	(20, 'Norway', 'NOR',0,0),
	(21, 'Poland', 'POL',0,0),
	(22, 'Portugal', 'PRT',0,0),
	(23, 'Romania', 'ROU', 0,0),
	(24, 'Slovakia', 'SVK', 0,0),
	(25, 'Slovenia', 'SVN', 0,0),
	(26, 'Spain', 'ESP', 0,0),
	(27, 'Turkey', 'TUR', 0,0),
	(28, 'United Kingdom','GBR',0,0),
	(29, 'United States','USA', 0,0),
	(30, 'Australia', 'AUS',0,0),
	(31, 'Ireland', 'IRE',0,0),
	(32, 'Armenia', 'ARM',0,0),
	(33, 'Austria', 'AST',0,0),
	(34, 'Azerbaijan', 'AZE',0,0),
	(38, 'Belarus', 'BLA',0,0),
	(39, 'Bosnia Herzigoniwa', 'BOS',0,0),
	(40, 'The Former Yugoslav Republic of Macedonia', 'YUG', 0,0),
	(41, 'Finland', 'FIN', 0,0),
	(43, 'Georgia', 'GEO', 0,0),
	(44, 'Kazakhstan', 'KAZ', 0,0),
	(45, 'Kyrgizstan', 'KYR', 0,0),
	(46, 'Malta', 'MAL', 0,0),
	(47, 'Moldova', 'MOL',0,0),
	(49, 'Montenegro', 'MON',0,0),
	(50, 'Serbia', 'SER', 0,0),
	(51, 'Sweden', 'SWE',0,0),
	(53, 'Switzerland', 'SWI', 0,0),
	(54, 'Tajikistan', 'TAJ', 0,0),
	(57, 'Turkmenistan', 'TRK', 0,0),
	(58, 'Ukraine', 'UKR', 0,0),
	(60, 'Usbekistan', 'USB',0,0),
	(62, 'Algeria', 'ALG', 0,0),
	(63, 'Egypt', 'EGY', 0,0),
	(66, 'Israel', 'ISR', 0,0),
	(67, 'Jordan', 'JOR', 0,0),
	(69, 'Mauritania', 'MAU', 0,0),
	(72, 'Morocco', 'MOR', 0,0),
	(74, 'Tunesia', 'TUN', 0,0),
	(76, 'Bahrain', 'BAH', 0,0),
	(77, 'Kuwait', 'KUW', 0,0),
	(82, 'Quatar', 'QUA', 0,0),
	(83, 'United Arab Emirates', 'UAE', 0,0),
	(84, 'Afghanistan', 'AFG', 0,0),
	(85, 'Japan', 'JAP', 0,0),
	(86, 'New Zealand', 'NEW', 0,0),
	(87, 'South Korea', 'SOU', 0,0),
	(90, 'Itrak', 'IRK', 0,0),
	(91, 'Pakistan', 'PAK',0,0),
	(94, 'Mongolia', 'MNG',0,0),
	(95, 'South Africa', 'SFR',0,0),
	(96, 'Tonga', 'TON', 0,0),
	(97, 'El Salvadore', 'ELS', 0,0),
	(98, 'India', 'IND', 0,0),
	(99, 'Brazil', 'BRA', 0,0),
	(101, 'Taiwan', 'TAI', 0,0),
	(104, 'Singapore', 'SIN', 0,0),
	(105, 'China', 'CHI',0,0),
	(666,'DLSS','DLS',0,0);

SET IDENTITY_INSERT [dbo].[ParticipatingEntity] OFF;

INSERT INTO "Nation" ("Id","ShortAbbreviation", "CommunityId") VALUES
	(2, 'AL', 4),
	(3, 'BE', 3),
	(4, 'BU', 3),
	(5, 'CA', 4),
	(6, 'CZ', 3),
	(7, 'DA', 1),
	(8, 'ES', 3),
	(9, 'FR', 1),
	(10, 'GE', 1),
	(11,'GR', 1),
	(12, 'HR', 3),
	(13, 'HU', 4),
	(14, 'IS', 1),
	(15,'IT', 1),
	(16, 'LA', 3),
	(17,'LI', 3),
	(18,'LU', 1),
	(19, 'NL', 1),
	(20, 'NO', 1),
	(21, 'PL', 1),
	(22,'PO', 3),
	(23,'RO', 1),
	(24, 'SK', 1),
	(25, 'SN', 3),
	(26,'SP', 1),
	(27, 'TU', 4),
	(28, 'UK', 4),
	(29, 'US', 4),
	(30, 'AU', 4),
	(31,'IR', 1),
	(32, 'AR', 3),
	(33, 'AS', 3),
	(34, 'AZ', 3),
	(38, 'BA', 3),
	(39, 'BO', 3),
	(40, 'YU', 3),
	(41,'FI', 3),
	(43, 'GO', 3),
	(44, 'KA', 3),
	(45, 'KY', 3),
	(46, 'MA', 3),
	(47, 'MO', 3),
	(49, 'MN', 3),
	(50,'SE', 4),
	(51, 'SW', 4),
	(53, 'SI', 3),
	(54, 'TA', 4),
	(57, 'TR', 4),
	(58, 'UR', 3),
	(60, 'UB', 3),
	(62, 'AG', 4),
	(63, 'EG', 4),
	(66, 'IA', 4),
	(67, 'JO', 3),
	(69, 'MR', 4),
	(72, 'MC', 4),
	(74, 'TN', 4),
	(76, 'BH', 4),
	(77, 'KU', 3),
	(82, 'QU', 4),
	(83, 'UA', 4),
	(84, 'AF', 4),
	(85, 'JA', 4),
	(86, 'NE', 3),
	(87, 'SO', 4),
	(90, 'RK', 3),
	(91, 'PA', 3),
	(94, 'MG', 3),
	(95, 'SA', 4),
	(96,  'TO', 3),
	(97,  'EL', 4),
	(98,  'IN', 3),
	(99,  'BR', 3),
	(101, 'TI', 4),
	(104, 'SG', 3),
	(105, 'CH', 3),
	(666,'DL',4);

	SET IDENTITY_INSERT [cms].[dbo].[NatoRankTitle] ON;
	INSERT INTO [cms].[dbo].[NatoRankTitle] ("Id", "Name") VALUES
	(32, 'A1'),
	(33, 'A2'),
	(34, 'A3'),
	(35, 'A4'),
	(36, 'A5'),
	(37, 'A6'),
	(38, 'A7'),
	(26, 'B1'),
	(27, 'B2'),
	(28, 'B3'),
	(29, 'B4'),
	(30, 'B5'),
	(31, 'B6'),
	(24, 'Dr'),
	(1, 'Mr'),
	(2, 'Mrs'),
	(13, 'OF-1'),
	(14, 'OF-2'),
	(15, 'OF-3'),
	(16, 'OF-4'),
	(17, 'OF-5'),
	(18, 'OF-6'),
	(19, 'OF-7'),
	(20, 'OF-8'),
	(21, 'OF-9'),
	(3, 'OR-1'),
	(4, 'OR-2'),
	(5, 'OR-3'),
	(6, 'OR-4'),
	(7, 'OR-5'),
	(8, 'OR-6'),
	(9, 'OR-7'),
	(10, 'OR-8'),
	(11, 'OR-9'),
	(25, 'Prof'),
	(12, 'WO');
	SET IDENTITY_INSERT [cms].[dbo].[NatoRankTitle] OFF;

	SET IDENTITY_INSERT [cms].[dbo].[Releasability] ON;
	INSERT INTO [cms].[dbo].[Releasability] ("Id", "Name") VALUES
	(4, 'Australia'),
	(2, 'EAPC'),
	(1, 'EAPC AND Australia'),
	(3, 'PfP'),
	(5,'Default');
	SET IDENTITY_INSERT [cms].[dbo].[Releasability] OFF;

	INSERT INTO [cms].[dbo].[ReleasabilityCommunities] ("Releasability_Id", "Community_Id") VALUES
	(1, 1),
	(2, 1),
	(3, 1),
	(4, 1),
	(1, 3),
	(2, 3),
	(3, 4),
	(5,1);

	INSERT INTO [cms].[dbo].[ReleasabilityNations] ("Releasability_Id", "Nation_Id") VALUES
	(1, 30),
	(4, 30);

	SET IDENTITY_INSERT [cms].[dbo].[Service] ON;
	INSERT INTO [cms].[dbo].[Service] ("Id", "Name") VALUES
	(2, 'Air Force'),
	(1, 'Army'),
	(6, 'Civilian'),
	(5, 'Coast Guard'),
	(4, 'Marines'),
	(3, 'Navy');
	SET IDENTITY_INSERT [cms].[dbo].[Service] OFF;

	INSERT INTO [cms].[dbo].[FileTypes] ("FileExtension", "TemplateExtension", "TypeName") VALUES
	('.docx','.dotx','WordDoc'),
	('.pdf','.pdf','PDF');

	SET IDENTITY_INSERT [cms].[dbo].[DocumentType] ON;
	INSERT INTO [cms].[dbo].[DocumentType] ("Id","Name","Abbreviation","Title","Tags","FileTypeId")
	VALUES (1,'WorkingPaper','WP','Working Paper','Title|DocNumber|ConfigItem|Revisions|Group|Classification|Releasability|GroupId',1),
		(2,'ChangeProposal','CP','Change Proposal','Title|DocNumber|ConfigItem|Revisions|Group|Classification|Releasability|GroupId',1),
		(3,'CommentSheet','C','Comment Sheet','Title|DocNumber|Releasability|Classification|RelatedDocs',1)
	SET IDENTITY_INSERT [cms].[dbo].[DocumentType] OFF;

	SET IDENTITY_INSERT [cms].[dbo].[DocumentNumberComponentOrdering] ON;
	INSERT INTO [cms].[dbo].[DocumentNumberComponentOrdering] ("Id","Order","DocTypeId")
	VALUES (1,'Group|-|Nation|-|Meeting|-|DocType|-|Number|-|Title',1),
	(2,'Group|-|Relevancy|-|Number|-|ConfigurationItem|-|Nation|-|Meeting|-|Revision',2),
	(3,'CPNumber|-|Nation|-|DocType|-|Meeting',3)
	SET IDENTITY_INSERT [cms].[dbo].[DocumentNumberComponentOrdering] OFF;
	
	SET IDENTITY_INSERT [cms].[dbo].[User] ON;
	INSERT INTO [cms].[dbo].[User] ("Id", "LastName", "FirstName", "Organisation", "Position", "Email", "Phone", "AdditionalAddressInfo", "HouseNo", "Street", "City", "State", "ZipCode", "Country", "Nationality_Id", "NatoRankTitle_Id", "Service_Id", "AspNetMembershipId") VALUES
		(1, 'Newman', 'Ben', 'borwell Ltd.', 'Software Engineer', 'ben.newman@borwell.com', '441684377980', 'Malvern Hills Science Park', 'Unit 32', 'Geraldine Road', 'Malvern', 'Worcestershire', 'WR14 3SZ', 'United Kingdom', 28, 1, 6, '747c121d-5ef1-4d70-ad45-4c81be80080c'),
		(2, 'Green', 'Simon', 'borwell Ltd.', 'Software Engineer', 'simon@borwell.com', '441684377980', 'Malvern Hills Science Park', 'Unit 32', 'Geraldine Road', 'Malvern', 'Worcestershire', 'WR14 3SZ', 'United Kingdom', 28, 1, 6, 'ed04451d-0b1a-4e58-98cc-d7ac0ff631dc'),
		(3, 'Madderson', 'Jack', 'borwell Ltd.', 'Software Engineer', 'jack.madderson@borwell.com', '441684377980', 'Malvern Hills Science Park', 'Unit 32', 'Geraldine Road', 'Malvern', 'Worcestershire', 'WR14 3SZ', 'United Kingdom', 28, 1, 6, '46842bbb-8e6a-4ffd-92fc-618d2c1678f7'),
		(4, 'Mathieson', 'George', 'borwell Ltd.', 'Software Engineer', 'george.mathieson@borwell.com', '441684377980', 'Malvern Hills Science Park', 'Unit 32', 'Geraldine Road', 'Malvern', 'Worcestershire', 'WR14 3SZ', 'United Kingdom', 28, 1, 6, '90f44761-51b1-4176-8a75-2e52fb837205');
	SET IDENTITY_INSERT [cms].[dbo].[User] OFF;

	SET IDENTITY_INSERT [cms].[dbo].[Account] ON;
	INSERT INTO [cms].[dbo].[Account] ("Id", "Role", "Group_Id", "User_Id", "Status", "ApprovedByHoD", "ApprovedByManager") VALUES
	                                  (   1,      1,          3,         1,        3,               1,                   1),
	                                  (   2,      1,          3,         2,        3,               1,                   1),
	                                  (   3,      1,          3,         3,        3,               1,                   1),
	                                  (   4,      1,          3,         4,        3,               1,                   1);
	SET IDENTITY_INSERT [cms].[dbo].[Account] OFF;
END
--------------------------------------------------------------------------------------------------------------------------

---------- declare the temporary tables AND variables required for the transfer-------------------------------------------
DECLARE @TempConfigurationItem TABLE (Id int,Name nvarchar(100),Abbreviation nvarchar(10),active bit,CiOrder int,dormant bit,custodian int,groupId int)
DECLARE @TempNationMatching TABLE (newNationId int,oldNationId int)
DECLARE @TempConfigurationItemEdition TABLE (Id int, ConfigItemId int,Name nvarchar(100),Active bit,CurrentBaseline bit,StatusOrder int)
DECLARE @TempMovement TABLE (Id int,Name nvarchar(1),Active bit,[Order] int,vote bit)
DECLARE @TempMeeting TABLE (Id int,Number int,Start date,EndDate date,location nvarchar(max),hostId int,groupId int)
DECLARE @TempDocument Table (Id int, configItemId int,DocTypeId int,MeetingId int,classificationid int,title nvarchar(max),Name nvarchar(400),revNumber int,statusid int,releasabilityId int,
	subDate datetime,approvedDate datetime,DlcpNumber int)
DECLARE @TempCommentSheetData TABLE (Id int, configItemId int,DocTypeId int,MeetingId int,classificationid int,title nvarchar(max),Name nvarchar(400),revNumber int,statusid int,releasabilityId int,
	subDate datetime,approvedDate datetime,NationId int,Active bit,DlcpNumber int)
DECLARE @TempMultiLinkData TABLE (MlNumber int,cpId int)
DECLARE @FileStatusMatcher TABLE (OldStatusId int,NewStatusId int,name nvarchar(50))
DECLARE @ReleasabilityMatcher TABLE (OldReleasabilityId int,NewReleasabilityId int,name nvarchar(50))
DECLARE @ClassificationMatcher TABLE (OldClassificationId int, NewClassificationId int)
DECLARE @IgnoreList TABLE (Id int)
DECLARE @badMeetings TABLE (id int)
DECLARE @TempMovementHistory TABLE (SectionId int,MovementDate datetime,DocId int,RevisionId int,MeetingId int)
DECLARE @CommentSheet TABLE (Id int)
DECLARE @TDLCatId int
DECLARE @DefaultDate datetime
SET @DefaultDate = '1901-01-01 00:00:00.000'
SET @TDLCatId = (SELECT Id FROM [cms].[dbo].[Group] WHERE Name='TDL CaT')
--------------------------------------------------------------------------------------------------------------------------

----- populate the nation matching table ---------------------------------------------------------------------------------
INSERT INTO @TempNationMatching
SELECT NewNation.Id,OldNation.NationID
FROM [DLWGCMDB].DBO.Nation OldNation
INNER JOIN [cms].dbo.Nation NewNation
ON OldNation.[2Character] COLLATE DATABASE_DEFAULT = NewNation.ShortAbbreviation COLLATE DATABASE_DEFAULT
--------------------------------------------------------------------------------------------------------------------------

----- populate the file status matcher------------------------------------------------------------------------------------
INSERT INTO @FileStatusMatcher
VALUES (1,1,'Draft'),(4,2,'Accepted'),(6,3,'Withdrawn'),(3,4,'ClarificationRequested'),(2,5,'Submitted'),(5,2,'Accepted')
--------------------------------------------------------------------------------------------------------------------------

----- populate the releasability matcher ---------------------------------------------------------------------------------
INSERT INTO @ReleasabilityMatcher
VALUES (13,4,'Australia'),(7,4,'Australia'),(9,4,'Australia'),(10,1,'EAPC AND Australia'),(12,3,'PfP'),(11,2,'EAPC'),(1,5,'DEFAULT'),
(3,5,'DEFAULT'),(5,5,'DEFAULT'),(6,5,'DEFAULT'),(8,5,'DEFAULT'),(-1,5,'DEFAULT')
--------------------------------------------------------------------------------------------------------------------------

--- populate the classification matcher ----------------------------------------------------------------------------------
INSERT INTO @ClassificationMatcher
SELECT sc.SecurityClassificationID,c.Id
FROM [DLWGCMDB].[dbo].[SecurityClassification] sc
JOIN [cms].[dbo].[Classification] c
ON sc.Title COLLATE DATABASE_DEFAULT = c.Name COLLATE DATABASE_DEFAULT
WHERE sc.Active= 1
--------------------------------------------------------------------------------------------------------------------------

---- populate configuration item transfer table AND pass the data INTO the new DB ----------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[ConfigurationItem])
BEGIN
	INSERT INTO @TempConfigurationItem
	SELECT oci.ConfigurationItemID,oci.Title,oci.AbbreviatedForm,oci.Active,oci.CIOrder,oci.Dormant,tnm.newNationId,@TDLCatId
	FROM [DLWGCMDB].dbo.ConfigurationItem oci
	INNER JOIN @TempNationMatching tnm
	ON tnm.oldNationId = oci.CustodianNation
	WHERE OCI.CustodianNation != 8

	SET IDENTITY_INSERT [cms].[dbo].[ConfigurationItem] ON;
	INSERT INTO [cms].[dbo].ConfigurationItem ("Id","Name","Abbreviation","Active","CiOrder","Dormant","CustodianId","GroupId")
	SELECT *
	FROM @TempConfigurationItem
	SET IDENTITY_INSERT [cms].[dbo].[ConfigurationItem] OFF;
END
--------------------------------------------------------------------------------------------------------------------------

----- populate the configuaration item edition transfer table AND pass INTO the new DB------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[ConfigurationItemEdition])
BEGIN
	INSERT INTO @TempConfigurationItemEdition
	SELECT cie.ConfigurationItemEditionID,cie.CIID,cie.Title,cie.Active,cie.CurrentBaseline,cie.StatusOrder
	FROM [DLWGCMDB].[dbo].ConfigurationItemEdition cie
	JOIN @TempConfigurationItem ci
	ON cie.CIID = ci.Id

	SET IDENTITY_INSERT [cms].[dbo].[ConfigurationItemEdition] ON;
	INSERT INTO [cms].[dbo].[ConfigurationItemEdition] ("Id","ConfigurationItemId","Name","Active","CurrentBaseline","StatusOrder")
	SELECT *
	FROM @TempConfigurationItemEdition
	SET IDENTITY_INSERT [cms].[dbo].[ConfigurationItemEdition] OFF;
END
--------------------------------------------------------------------------------------------------------------------------

------ populate movement transfer table AND pass INTO the new DB----------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[Movement])
BEGIN
	INSERT INTO @TempMovement
	SELECT s.SectionID,s.Title,s.Active,s.SectionOrder,s.AllowVote
	FROM [DLWGCMDB].[dbo].[Section] s

	SET IDENTITY_INSERT [cms].[dbo].[Movement] ON;
	INSERT INTO [cms].[dbo].[Movement] ("Id","Name","Active","MovementOrder","AllowVote")
	SELECT * FROM @TempMovement
	SET IDENTITY_INSERT [cms].[dbo].[Movement] OFF;
END
--------------------------------------------------------------------------------------------------------------------------

------ populate the Meeting transfer table, manage the null data in dates or host nations, then pass to new DB------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[Meeting])
BEGIN
	INSERT INTO @TempMeeting
	SELECT m.MeetingID,m.MeetingNumber,m.StartDate,m.EndDate,m.Location,tnm.newNationId,@TDLCatId
	FROM [DLWGCMDB].[dbo].[DLWGMeeting] m
	JOIN @TempNationMatching tnm
	ON m.HostNationID = tnm.oldNationId
	WHERE m.HostNationID IS NOT NULL
	AND m.EndDate IS NOT NULL
	AND m.StartDate IS NOT NULL
	AND M.HostNationID != 8

	INSERT INTO @TempMeeting
	SELECT m.MeetingID,m.MeetingNumber,m.StartDate,m.EndDate,m.Location,666,@TDLCatId
	FROM [DLWGCMDB].[dbo].[DLWGMeeting] m
	WHERE m.HostNationID IS NULL
	AND m.StartDate IS NOT NULL
	AND m.StartDate IS NOT NULL

	INSERT INTO @TempMeeting
	SELECT m.MeetingID,m.MeetingNumber,m.StartDate,m.EndDate,m.Location,666,@TDLCatId
	FROM [DLWGCMDB].[dbo].[DLWGMeeting] m
	WHERE m.HostNationID =8
	AND m.StartDate IS NOT NULL
	AND m.StartDate IS NOT NULL


	SET IDENTITY_INSERT [cms].[dbo].[Meeting] ON;
	INSERT INTO [cms].[dbo].[Meeting] ("Id","Number","Start","End","Location","HostId","GroupId")
	SELECT * FROM @TempMeeting
	SET IDENTITY_INSERT [cms].[dbo].[Meeting] OFF;
END
--------------------------------------------------------------------------------------------------------------------------
INSERT INTO @badMeetings
SELECT MeetingID FROM [DLWGCMDB].[dbo].[DLWGMeeting]
where MeetingID not in (select Id from [cms].[dbo].[Meeting])
INSERT INTO @badMeetings VALUES (-1)
-- gather the R0 document data AND pass INTO the new DB  --------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[DocumentFile] WHERE RevisionNumber=0)
BEGIN
	INSERT INTO @IgnoreList
	SELECT d.DLCPRevisionID
	FROM [DLWGCMDB].[dbo].[DLCPRevision] d
	WHERE RevisionNumber=0
	AND  (d.ElectronicDocument LIKE '%R1%'
	OR d.ElectronicDocument LIKE '%R2%'
	OR d.ElectronicDocument LIKE '%R3%'
	OR d.ElectronicDocument LIKE '%R4%'
	OR d.ElectronicDocument LIKE '%R5%'
	OR d.ElectronicDocument LIKE '%R6%'
	OR d.ElectronicDocument LIKE '%R7%'
	OR d.ElectronicDocument LIKE '%R8%'
	OR d.ElectronicDocument LIKE '%R9%'
	OR d.ElectronicDocument LIKE '%R10%'
	OR d.ElectronicDocument LIKE '%R11%'
	OR d.ElectronicDocument LIKE '%R12%'
	OR d.ElectronicDocument LIKE '%R13%'
	OR d.ElectronicDocument LIKE '%R14%'
	OR d.ElectronicDocument LIKE '%R15%')

	INSERT INTO @IgnoreList VALUES (82636),(82863),(82867),(82939),(82940),(82941),(83048),(83060),(83064),(83044),(79562),(79563),(82551),(82553),(82637),(82721),(82720),(82554),(82875)

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,doc.SecurityClassification,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=0
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.AcceptedDate IS NULL
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=0
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.AcceptedDate IS NOT NULL
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R0',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=0
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	AND docRev.SubmissionMeetingID NOT IN (SELECT * FROM @badMeetings)

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R0',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=0
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	AND docRev.SubmissionMeetingID NOT IN (SELECT * FROM @badMeetings)

	SET IDENTITY_INSERT [cms].[dbo].[DocumentFile] ON;
	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("Id","ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber")
	SELECT * FROM @TempDocument
	ALTER TABLE [cms].[dbo].[DocumentFile] CHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	SET IDENTITY_INSERT [cms].[dbo].[DocumentFile] OFF;

	INSERT INTO [cms].[dbo].[RevisionHistory] ("ThisDocumentId","OriginalDocumentId","RevisionDate","MeetingId","Revision")
	SELECT Id,Id,subDate,MeetingId,revNumber
	FROM @TempDocument
END
--------------------------------------------------------------------------------------------------------------------------

---  INSERT R1 documents INTO the new DB  --------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[DocumentFile] WHERE RevisionNumber=1)
BEGIN
	IF EXISTS (SELECT * FROM @TempDocument)
	BEGIN
		DELETE FROM @TempDocument
		DELETE FROM @IgnoreList
	END

		INSERT INTO @IgnoreList
	SELECT d.DLCPRevisionID
	FROM [DLWGCMDB].[dbo].[DLCPRevision] d
	WHERE RevisionNumber=1
	AND  (d.ElectronicDocument LIKE '%R0%'
	OR d.ElectronicDocument LIKE '%R2%'
	OR d.ElectronicDocument LIKE '%R3%'
	OR d.ElectronicDocument LIKE '%R4%'
	OR d.ElectronicDocument LIKE '%R5%'
	OR d.ElectronicDocument LIKE '%R6%'
	OR d.ElectronicDocument LIKE '%R7%'
	OR d.ElectronicDocument LIKE '%R8%'
	OR d.ElectronicDocument LIKE '%R9%'
	OR d.ElectronicDocument LIKE '%R10%'
	OR d.ElectronicDocument LIKE '%R11%'
	OR d.ElectronicDocument LIKE '%R12%'
	OR d.ElectronicDocument LIKE '%R13%'
	OR d.ElectronicDocument LIKE '%R14%'
	OR d.ElectronicDocument LIKE '%R15%')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,doc.SecurityClassification,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=1
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=1
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

		INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R1',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=1
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R1',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=1
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	
	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)
	
	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber
	FROM @TempDocument
	ALTER TABLE [cms].[dbo].[DocumentFile] CHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]

	INSERT INTO [cms].[dbo].[RevisionHistory] ("ThisDocumentId","OriginalDocumentId","RevisionDate","MeetingId","Revision")
	SELECT DF.Id,td.Id,td.subDate,td.MeetingId,td.revNumber
	FROM @TempDocument td
	JOIN [cms].[dbo].[DocumentFile] df
	ON TD.Name = DF.Name
END
--------------------------------------------------------------------------------------------------------------------------

---  INSERT R2 documents INTO the new DB  --------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[DocumentFile] WHERE RevisionNumber=2)
BEGIN
	IF EXISTS (SELECT * FROM @TempDocument)
	BEGIN
		DELETE FROM @TempDocument
		DELETE FROM @IgnoreList
	END

	INSERT INTO @IgnoreList
	SELECT d.DLCPRevisionID
	FROM [DLWGCMDB].[dbo].[DLCPRevision] d
	WHERE RevisionNumber=2
	AND  (d.ElectronicDocument LIKE '%R0%'
	OR d.ElectronicDocument LIKE '%R1%'
	OR d.ElectronicDocument LIKE '%R3%'
	OR d.ElectronicDocument LIKE '%R4%'
	OR d.ElectronicDocument LIKE '%R5%'
	OR d.ElectronicDocument LIKE '%R6%'
	OR d.ElectronicDocument LIKE '%R7%'
	OR d.ElectronicDocument LIKE '%R8%'
	OR d.ElectronicDocument LIKE '%R9%'
	OR d.ElectronicDocument LIKE '%R10%'
	OR d.ElectronicDocument LIKE '%R11%'
	OR d.ElectronicDocument LIKE '%R12%'
	OR d.ElectronicDocument LIKE '%R13%'
	OR d.ElectronicDocument LIKE '%R14%'
	OR d.ElectronicDocument LIKE '%R15%')

	INSERT INTO @IgnoreList VALUES (82724),(82734)


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,doc.SecurityClassification,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=2
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=2
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R2',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=2
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R2',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=2
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	
	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)

	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber
	FROM @TempDocument
	ALTER TABLE [cms].[dbo].[DocumentFile] CHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]

	INSERT INTO [cms].[dbo].[RevisionHistory] ("ThisDocumentId","OriginalDocumentId","RevisionDate","MeetingId","Revision")
	SELECT DF.Id,td.Id,td.subDate,td.MeetingId,td.revNumber
	FROM @TempDocument td
	JOIN [cms].[dbo].[DocumentFile] df
	ON TD.Name = DF.Name
END
--------------------------------------------------------------------------------------------------------------------------

---  INSERT R3 documents INTO the new DB  --------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[DocumentFile] WHERE RevisionNumber=3)
BEGIN
	IF EXISTS (SELECT * FROM @TempDocument)
	BEGIN
		DELETE FROM @TempDocument
		DELETE FROM @IgnoreList
	END

	INSERT INTO @IgnoreList
	SELECT d.DLCPRevisionID
	FROM [DLWGCMDB].[dbo].[DLCPRevision] d
	WHERE RevisionNumber=3
	AND  (d.ElectronicDocument LIKE '%R0%'
	OR d.ElectronicDocument LIKE '%R1%'
	OR d.ElectronicDocument LIKE '%R2%'
	OR d.ElectronicDocument LIKE '%R4%'
	OR d.ElectronicDocument LIKE '%R5%'
	OR d.ElectronicDocument LIKE '%R6%'
	OR d.ElectronicDocument LIKE '%R7%'
	OR d.ElectronicDocument LIKE '%R8%'
	OR d.ElectronicDocument LIKE '%R9%'
	OR d.ElectronicDocument LIKE '%R10%'
	OR d.ElectronicDocument LIKE '%R11%'
	OR d.ElectronicDocument LIKE '%R12%'
	OR d.ElectronicDocument LIKE '%R13%'
	OR d.ElectronicDocument LIKE '%R14%'
	OR d.ElectronicDocument LIKE '%R15%')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,doc.SecurityClassification,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=3
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=3
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R3',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=3
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R3',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=3
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	
	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)
	
	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber
	FROM @TempDocument
	ALTER TABLE [cms].[dbo].[DocumentFile] CHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]

	INSERT INTO [cms].[dbo].[RevisionHistory] ("ThisDocumentId","OriginalDocumentId","RevisionDate","MeetingId","Revision")
	SELECT DF.Id,td.Id,td.subDate,td.MeetingId,td.revNumber
	FROM @TempDocument td
	JOIN [cms].[dbo].[DocumentFile] df
	ON TD.Name = DF.Name
END
--------------------------------------------------------------------------------------------------------------------------

---  INSERT R4 documents INTO the new DB  --------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[DocumentFile] WHERE RevisionNumber=4)
BEGIN
	IF EXISTS (SELECT * FROM @TempDocument)
	BEGIN
		DELETE FROM @TempDocument
		DELETE FROM @IgnoreList
	END

	INSERT INTO @IgnoreList
	SELECT d.DLCPRevisionID
	FROM [DLWGCMDB].[dbo].[DLCPRevision] d
	WHERE RevisionNumber=4
	AND  (d.ElectronicDocument LIKE '%R0%'
	OR d.ElectronicDocument LIKE '%R1%'
	OR d.ElectronicDocument LIKE '%R2%'
	OR d.ElectronicDocument LIKE '%R3%'
	OR d.ElectronicDocument LIKE '%R5%'
	OR d.ElectronicDocument LIKE '%R6%'
	OR d.ElectronicDocument LIKE '%R7%'
	OR d.ElectronicDocument LIKE '%R8%'
	OR d.ElectronicDocument LIKE '%R9%'
	OR d.ElectronicDocument LIKE '%R10%'
	OR d.ElectronicDocument LIKE '%R11%'
	OR d.ElectronicDocument LIKE '%R12%'
	OR d.ElectronicDocument LIKE '%R13%'
	OR d.ElectronicDocument LIKE '%R14%'
	OR d.ElectronicDocument LIKE '%R15%')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,doc.SecurityClassification,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=4
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=4
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R4',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=4
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R4',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=4
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	
	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)
	
	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber
	FROM @TempDocument
	ALTER TABLE [cms].[dbo].[DocumentFile] CHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]

	INSERT INTO [cms].[dbo].[RevisionHistory] ("ThisDocumentId","OriginalDocumentId","RevisionDate","MeetingId","Revision")
	SELECT DF.Id,td.Id,td.subDate,td.MeetingId,td.revNumber
	FROM @TempDocument td
	JOIN [cms].[dbo].[DocumentFile] df
	ON TD.Name = DF.Name
END
--------------------------------------------------------------------------------------------------------------------------

---  INSERT R5 documents INTO the new DB  --------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[DocumentFile] WHERE RevisionNumber=5)
BEGIN
	IF EXISTS (SELECT * FROM @TempDocument)
	BEGIN
		DELETE FROM @TempDocument
		DELETE FROM @IgnoreList
	END

	INSERT INTO @IgnoreList
	SELECT d.DLCPRevisionID
	FROM [DLWGCMDB].[dbo].[DLCPRevision] d
	WHERE RevisionNumber=5
	AND  (d.ElectronicDocument LIKE '%R0%'
	OR d.ElectronicDocument LIKE '%R1%'
	OR d.ElectronicDocument LIKE '%R2%'
	OR d.ElectronicDocument LIKE '%R3%'
	OR d.ElectronicDocument LIKE '%R4%'
	OR d.ElectronicDocument LIKE '%R6%'
	OR d.ElectronicDocument LIKE '%R7%'
	OR d.ElectronicDocument LIKE '%R8%'
	OR d.ElectronicDocument LIKE '%R9%'
	OR d.ElectronicDocument LIKE '%R10%'
	OR d.ElectronicDocument LIKE '%R11%'
	OR d.ElectronicDocument LIKE '%R12%'
	OR d.ElectronicDocument LIKE '%R13%'
	OR d.ElectronicDocument LIKE '%R14%'
	OR d.ElectronicDocument LIKE '%R15%')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,doc.SecurityClassification,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=5
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=5
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R5',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=5
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R5',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=5
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	
	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)
	
	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber
	FROM @TempDocument
	ALTER TABLE [cms].[dbo].[DocumentFile] CHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]

	INSERT INTO [cms].[dbo].[RevisionHistory] ("ThisDocumentId","OriginalDocumentId","RevisionDate","MeetingId","Revision")
	SELECT DF.Id,td.Id,td.subDate,td.MeetingId,td.revNumber
	FROM @TempDocument td
	JOIN [cms].[dbo].[DocumentFile] df
	ON TD.Name = DF.Name
END
--------------------------------------------------------------------------------------------------------------------------

---  INSERT R6 documents INTO the new DB  --------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[DocumentFile] WHERE RevisionNumber=6)
BEGIN
	IF EXISTS (SELECT * FROM @TempDocument)
	BEGIN
		DELETE FROM @TempDocument
		DELETE FROM @IgnoreList
	END

	INSERT INTO @IgnoreList
	SELECT d.DLCPRevisionID
	FROM [DLWGCMDB].[dbo].[DLCPRevision] d
	WHERE RevisionNumber=6
	AND  (d.ElectronicDocument LIKE '%R0%'
	OR d.ElectronicDocument LIKE '%R1%'
	OR d.ElectronicDocument LIKE '%R2%'
	OR d.ElectronicDocument LIKE '%R3%'
	OR d.ElectronicDocument LIKE '%R4%'
	OR d.ElectronicDocument LIKE '%R5%'
	OR d.ElectronicDocument LIKE '%R7%'
	OR d.ElectronicDocument LIKE '%R8%'
	OR d.ElectronicDocument LIKE '%R9%'
	OR d.ElectronicDocument LIKE '%R10%'
	OR d.ElectronicDocument LIKE '%R11%'
	OR d.ElectronicDocument LIKE '%R12%'
	OR d.ElectronicDocument LIKE '%R13%'
	OR d.ElectronicDocument LIKE '%R14%'
	OR d.ElectronicDocument LIKE '%R15%')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,doc.SecurityClassification,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=6
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=6
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R6',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=6
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R6',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=6
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	
	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)
	
	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber
	FROM @TempDocument
	ALTER TABLE [cms].[dbo].[DocumentFile] CHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]

	INSERT INTO [cms].[dbo].[RevisionHistory] ("ThisDocumentId","OriginalDocumentId","RevisionDate","MeetingId","Revision")
	SELECT DF.Id,td.Id,td.subDate,td.MeetingId,td.revNumber
	FROM @TempDocument td
	JOIN [cms].[dbo].[DocumentFile] df
	ON TD.Name = DF.Name
END
--------------------------------------------------------------------------------------------------------------------------

---  INSERT R7 documents INTO the new DB  --------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[DocumentFile] WHERE RevisionNumber=7)
BEGIN
	IF EXISTS (SELECT * FROM @TempDocument)
	BEGIN
		DELETE FROM @TempDocument
		DELETE FROM @IgnoreList
	END

	INSERT INTO @IgnoreList
	SELECT d.DLCPRevisionID
	FROM [DLWGCMDB].[dbo].[DLCPRevision] d
	WHERE RevisionNumber=7
	AND  (d.ElectronicDocument LIKE '%R0%'
	OR d.ElectronicDocument LIKE '%R1%'
	OR d.ElectronicDocument LIKE '%R2%'
	OR d.ElectronicDocument LIKE '%R3%'
	OR d.ElectronicDocument LIKE '%R4%'
	OR d.ElectronicDocument LIKE '%R5%'
	OR d.ElectronicDocument LIKE '%R6%'
	OR d.ElectronicDocument LIKE '%R8%'
	OR d.ElectronicDocument LIKE '%R9%'
	OR d.ElectronicDocument LIKE '%R10%'
	OR d.ElectronicDocument LIKE '%R11%'
	OR d.ElectronicDocument LIKE '%R12%'
	OR d.ElectronicDocument LIKE '%R13%'
	OR d.ElectronicDocument LIKE '%R14%'
	OR d.ElectronicDocument LIKE '%R15%')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,doc.SecurityClassification,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=7
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=7
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R7',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=7
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R7',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=7
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	
	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)
	
	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber
	FROM @TempDocument
	ALTER TABLE [cms].[dbo].[DocumentFile] CHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]

	INSERT INTO [cms].[dbo].[RevisionHistory] ("ThisDocumentId","OriginalDocumentId","RevisionDate","MeetingId","Revision")
	SELECT DF.Id,td.Id,td.subDate,td.MeetingId,td.revNumber
	FROM @TempDocument td
	JOIN [cms].[dbo].[DocumentFile] df
	ON TD.Name = DF.Name
END
--------------------------------------------------------------------------------------------------------------------------

---  INSERT R8 documents INTO the new DB  --------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[DocumentFile] WHERE RevisionNumber=8)
BEGIN
	IF EXISTS (SELECT * FROM @TempDocument)
	BEGIN
		DELETE FROM @TempDocument
		DELETE FROM @IgnoreList
	END

	INSERT INTO @IgnoreList
	SELECT d.DLCPRevisionID
	FROM [DLWGCMDB].[dbo].[DLCPRevision] d
	WHERE RevisionNumber=8
	AND  (d.ElectronicDocument LIKE '%R0%'
	OR d.ElectronicDocument LIKE '%R1%'
	OR d.ElectronicDocument LIKE '%R2%'
	OR d.ElectronicDocument LIKE '%R3%'
	OR d.ElectronicDocument LIKE '%R4%'
	OR d.ElectronicDocument LIKE '%R5%'
	OR d.ElectronicDocument LIKE '%R6%'
	OR d.ElectronicDocument LIKE '%R7%'
	OR d.ElectronicDocument LIKE '%R9%'
	OR d.ElectronicDocument LIKE '%R10%'
	OR d.ElectronicDocument LIKE '%R11%'
	OR d.ElectronicDocument LIKE '%R12%'
	OR d.ElectronicDocument LIKE '%R13%'
	OR d.ElectronicDocument LIKE '%R14%'
	OR d.ElectronicDocument LIKE '%R15%')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,doc.SecurityClassification,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=8
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=8
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R8',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=8
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R8',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=8
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	
	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)
	
	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber
	FROM @TempDocument
	ALTER TABLE [cms].[dbo].[DocumentFile] CHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]

	INSERT INTO [cms].[dbo].[RevisionHistory] ("ThisDocumentId","OriginalDocumentId","RevisionDate","MeetingId","Revision")
	SELECT DF.Id,td.Id,td.subDate,td.MeetingId,td.revNumber
	FROM @TempDocument td
	JOIN [cms].[dbo].[DocumentFile] df
	ON TD.Name = DF.Name
END
--------------------------------------------------------------------------------------------------------------------------

---  INSERT R9 documents INTO the new DB  --------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[DocumentFile] WHERE RevisionNumber=9)
BEGIN
	IF EXISTS (SELECT * FROM @TempDocument)
	BEGIN
		DELETE FROM @TempDocument
		DELETE FROM @IgnoreList
	END

	INSERT INTO @IgnoreList
	SELECT d.DLCPRevisionID
	FROM [DLWGCMDB].[dbo].[DLCPRevision] d
	WHERE RevisionNumber=9
	AND  (d.ElectronicDocument LIKE '%R0%'
	OR d.ElectronicDocument LIKE '%R1%'
	OR d.ElectronicDocument LIKE '%R2%'
	OR d.ElectronicDocument LIKE '%R3%'
	OR d.ElectronicDocument LIKE '%R4%'
	OR d.ElectronicDocument LIKE '%R5%'
	OR d.ElectronicDocument LIKE '%R6%'
	OR d.ElectronicDocument LIKE '%R7%'
	OR d.ElectronicDocument LIKE '%R8%'
	OR d.ElectronicDocument LIKE '%R10%'
	OR d.ElectronicDocument LIKE '%R11%'
	OR d.ElectronicDocument LIKE '%R12%'
	OR d.ElectronicDocument LIKE '%R13%'
	OR d.ElectronicDocument LIKE '%R14%'
	OR d.ElectronicDocument LIKE '%R15%')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,doc.SecurityClassification,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=9
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=9
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R9',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=9
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R9',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=9
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	
	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)
	
	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber
	FROM @TempDocument
	ALTER TABLE [cms].[dbo].[DocumentFile] CHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]

	INSERT INTO [cms].[dbo].[RevisionHistory] ("ThisDocumentId","OriginalDocumentId","RevisionDate","MeetingId","Revision")
	SELECT DF.Id,td.Id,td.subDate,td.MeetingId,td.revNumber
	FROM @TempDocument td
	JOIN [cms].[dbo].[DocumentFile] df
	ON TD.Name = DF.Name
END
--------------------------------------------------------------------------------------------------------------------------

---  INSERT R10 documents INTO the new DB  --------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[DocumentFile] WHERE RevisionNumber=10)
BEGIN
	IF EXISTS (SELECT * FROM @TempDocument)
	BEGIN
		DELETE FROM @TempDocument
		DELETE FROM @IgnoreList
	END

	INSERT INTO @IgnoreList
	SELECT d.DLCPRevisionID
	FROM [DLWGCMDB].[dbo].[DLCPRevision] d
	WHERE RevisionNumber=10
	AND  (d.ElectronicDocument LIKE '%R0%'
	OR d.ElectronicDocument LIKE '%R1%'
	OR d.ElectronicDocument LIKE '%R2%'
	OR d.ElectronicDocument LIKE '%R3%'
	OR d.ElectronicDocument LIKE '%R4%'
	OR d.ElectronicDocument LIKE '%R5%'
	OR d.ElectronicDocument LIKE '%R6%'
	OR d.ElectronicDocument LIKE '%R7%'
	OR d.ElectronicDocument LIKE '%R8%'
	OR d.ElectronicDocument LIKE '%R9%'
	OR d.ElectronicDocument LIKE '%R11%'
	OR d.ElectronicDocument LIKE '%R12%'
	OR d.ElectronicDocument LIKE '%R13%'
	OR d.ElectronicDocument LIKE '%R14%'
	OR d.ElectronicDocument LIKE '%R15%')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,doc.SecurityClassification,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=10
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=10
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R10',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=10
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R10',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=10
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	
	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)
	
	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber
	FROM @TempDocument
	ALTER TABLE [cms].[dbo].[DocumentFile] CHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]

	INSERT INTO [cms].[dbo].[RevisionHistory] ("ThisDocumentId","OriginalDocumentId","RevisionDate","MeetingId","Revision")
	SELECT DF.Id,td.Id,td.subDate,td.MeetingId,td.revNumber
	FROM @TempDocument td
	JOIN [cms].[dbo].[DocumentFile] df
	ON TD.Name = DF.Name
END
--------------------------------------------------------------------------------------------------------------------------

---  INSERT R11 documents INTO the new DB  --------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[DocumentFile] WHERE RevisionNumber=11)
BEGIN
	IF EXISTS (SELECT * FROM @TempDocument)
	BEGIN
		DELETE FROM @TempDocument
		DELETE FROM @IgnoreList
	END

	INSERT INTO @IgnoreList
	SELECT d.DLCPRevisionID
	FROM [DLWGCMDB].[dbo].[DLCPRevision] d
	WHERE RevisionNumber=11
	AND  (d.ElectronicDocument LIKE '%R0%'
	OR d.ElectronicDocument LIKE '%R1%'
	OR d.ElectronicDocument LIKE '%R2%'
	OR d.ElectronicDocument LIKE '%R3%'
	OR d.ElectronicDocument LIKE '%R4%'
	OR d.ElectronicDocument LIKE '%R5%'
	OR d.ElectronicDocument LIKE '%R6%'
	OR d.ElectronicDocument LIKE '%R7%'
	OR d.ElectronicDocument LIKE '%R8%'
	OR d.ElectronicDocument LIKE '%R9%'
	OR d.ElectronicDocument LIKE '%R10%'
	OR d.ElectronicDocument LIKE '%R12%'
	OR d.ElectronicDocument LIKE '%R13%'
	OR d.ElectronicDocument LIKE '%R14%'
	OR d.ElectronicDocument LIKE '%R15%')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,doc.SecurityClassification,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=11
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=11
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R11',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=11
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R11',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=11
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	
	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)
	
	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber
	FROM @TempDocument
	ALTER TABLE [cms].[dbo].[DocumentFile] CHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]

	INSERT INTO [cms].[dbo].[RevisionHistory] ("ThisDocumentId","OriginalDocumentId","RevisionDate","MeetingId","Revision")
	SELECT DF.Id,td.Id,td.subDate,td.MeetingId,td.revNumber
	FROM @TempDocument td
	JOIN [cms].[dbo].[DocumentFile] df
	ON TD.Name = DF.Name
END
--------------------------------------------------------------------------------------------------------------------------

---  INSERT R12 documents INTO the new DB  --------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[DocumentFile] WHERE RevisionNumber=12)
BEGIN
	IF EXISTS (SELECT * FROM @TempDocument)
	BEGIN
		DELETE FROM @TempDocument
		DELETE FROM @IgnoreList
	END

	INSERT INTO @IgnoreList
	SELECT d.DLCPRevisionID
	FROM [DLWGCMDB].[dbo].[DLCPRevision] d
	WHERE RevisionNumber=12
	AND  (d.ElectronicDocument LIKE '%R0%'
	OR d.ElectronicDocument LIKE '%R1%'
	OR d.ElectronicDocument LIKE '%R2%'
	OR d.ElectronicDocument LIKE '%R3%'
	OR d.ElectronicDocument LIKE '%R4%'
	OR d.ElectronicDocument LIKE '%R5%'
	OR d.ElectronicDocument LIKE '%R6%'
	OR d.ElectronicDocument LIKE '%R7%'
	OR d.ElectronicDocument LIKE '%R8%'
	OR d.ElectronicDocument LIKE '%R9%'
	OR d.ElectronicDocument LIKE '%R10%'
	OR d.ElectronicDocument LIKE '%R11%'
	OR d.ElectronicDocument LIKE '%R13%'
	OR d.ElectronicDocument LIKE '%R14%'
	OR d.ElectronicDocument LIKE '%R15%')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,doc.SecurityClassification,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=12
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=12
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R12',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=12
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R12',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=12
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	
	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)
	
	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber
	FROM @TempDocument
	ALTER TABLE [cms].[dbo].[DocumentFile] CHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]

	INSERT INTO [cms].[dbo].[RevisionHistory] ("ThisDocumentId","OriginalDocumentId","RevisionDate","MeetingId","Revision")
	SELECT DF.Id,td.Id,td.subDate,td.MeetingId,td.revNumber
	FROM @TempDocument td
	JOIN [cms].[dbo].[DocumentFile] df
	ON TD.Name = DF.Name
END
--------------------------------------------------------------------------------------------------------------------------

---  INSERT R13 documents INTO the new DB  --------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[DocumentFile] WHERE RevisionNumber=13)
BEGIN
	IF EXISTS (SELECT * FROM @TempDocument)
	BEGIN
		DELETE FROM @TempDocument
		DELETE FROM @IgnoreList
	END

	INSERT INTO @IgnoreList
	SELECT d.DLCPRevisionID
	FROM [DLWGCMDB].[dbo].[DLCPRevision] d
	WHERE RevisionNumber=13
	AND  (d.ElectronicDocument LIKE '%R0%'
	OR d.ElectronicDocument LIKE '%R1%'
	OR d.ElectronicDocument LIKE '%R2%'
	OR d.ElectronicDocument LIKE '%R3%'
	OR d.ElectronicDocument LIKE '%R4%'
	OR d.ElectronicDocument LIKE '%R5%'
	OR d.ElectronicDocument LIKE '%R6%'
	OR d.ElectronicDocument LIKE '%R7%'
	OR d.ElectronicDocument LIKE '%R8%'
	OR d.ElectronicDocument LIKE '%R9%'
	OR d.ElectronicDocument LIKE '%R10%'
	OR d.ElectronicDocument LIKE '%R11%'
	OR d.ElectronicDocument LIKE '%R12%'
	OR d.ElectronicDocument LIKE '%R14%'
	OR d.ElectronicDocument LIKE '%R15%')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,doc.SecurityClassification,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=13
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=13
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R13',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=13
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R13',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=13
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	
	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)
	
	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber
	FROM @TempDocument
	ALTER TABLE [cms].[dbo].[DocumentFile] CHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]

	INSERT INTO [cms].[dbo].[RevisionHistory] ("ThisDocumentId","OriginalDocumentId","RevisionDate","MeetingId","Revision")
	SELECT DF.Id,td.Id,td.subDate,td.MeetingId,td.revNumber
	FROM @TempDocument td
	JOIN [cms].[dbo].[DocumentFile] df
	ON TD.Name = DF.Name
END
--------------------------------------------------------------------------------------------------------------------------

---  INSERT R14 documents INTO the new DB  --------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[DocumentFile] WHERE RevisionNumber=14)
BEGIN
	IF EXISTS (SELECT * FROM @TempDocument)
	BEGIN
		DELETE FROM @TempDocument
		DELETE FROM @IgnoreList
	END

	INSERT INTO @IgnoreList
	SELECT d.DLCPRevisionID
	FROM [DLWGCMDB].[dbo].[DLCPRevision] d
	WHERE RevisionNumber=14
	AND  (d.ElectronicDocument LIKE '%R0%'
	OR d.ElectronicDocument LIKE '%R1%'
	OR d.ElectronicDocument LIKE '%R2%'
	OR d.ElectronicDocument LIKE '%R3%'
	OR d.ElectronicDocument LIKE '%R4%'
	OR d.ElectronicDocument LIKE '%R5%'
	OR d.ElectronicDocument LIKE '%R6%'
	OR d.ElectronicDocument LIKE '%R7%'
	OR d.ElectronicDocument LIKE '%R8%'
	OR d.ElectronicDocument LIKE '%R9%'
	OR d.ElectronicDocument LIKE '%R10%'
	OR d.ElectronicDocument LIKE '%R11%'
	OR d.ElectronicDocument LIKE '%R12%'
	OR d.ElectronicDocument LIKE '%R13%'
	OR d.ElectronicDocument LIKE '%R15%')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,doc.SecurityClassification,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=14
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=14
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R14',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=14
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R14',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=14
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	
	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)
	
	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber
	FROM @TempDocument
	ALTER TABLE [cms].[dbo].[DocumentFile] CHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]

	INSERT INTO [cms].[dbo].[RevisionHistory] ("ThisDocumentId","OriginalDocumentId","RevisionDate","MeetingId","Revision")
	SELECT DF.Id,td.Id,td.subDate,td.MeetingId,td.revNumber
	FROM @TempDocument td
	JOIN [cms].[dbo].[DocumentFile] df
	ON TD.Name = DF.Name
END
--------------------------------------------------------------------------------------------------------------------------

---  INSERT R15 documents INTO the new DB  --------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[DocumentFile] WHERE RevisionNumber=15)
BEGIN
	IF EXISTS (SELECT * FROM @TempDocument)
	BEGIN
		DELETE FROM @TempDocument
		DELETE FROM @IgnoreList
	END

	INSERT INTO @IgnoreList
	SELECT d.DLCPRevisionID
	FROM [DLWGCMDB].[dbo].[DLCPRevision] d
	WHERE RevisionNumber=15
	AND  (d.ElectronicDocument LIKE '%R0%'
	OR d.ElectronicDocument LIKE '%R1%'
	OR d.ElectronicDocument LIKE '%R2%'
	OR d.ElectronicDocument LIKE '%R3%'
	OR d.ElectronicDocument LIKE '%R4%'
	OR d.ElectronicDocument LIKE '%R5%'
	OR d.ElectronicDocument LIKE '%R6%'
	OR d.ElectronicDocument LIKE '%R7%'
	OR d.ElectronicDocument LIKE '%R8%'
	OR d.ElectronicDocument LIKE '%R9%'
	OR d.ElectronicDocument LIKE '%R10%'
	OR d.ElectronicDocument LIKE '%R11%'
	OR d.ElectronicDocument LIKE '%R12%'
	OR d.ElectronicDocument LIKE '%R13%'
	OR d.ElectronicDocument LIKE '%R14%')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,doc.SecurityClassification,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=15
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=15
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R15',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=15
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R15',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,docRev.AcceptedDate,doc.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	WHERE docRev.RevisionNumber=15
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	
	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)
	
	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber
	FROM @TempDocument
	ALTER TABLE [cms].[dbo].[DocumentFile] CHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]

	INSERT INTO [cms].[dbo].[RevisionHistory] ("ThisDocumentId","OriginalDocumentId","RevisionDate","MeetingId","Revision")
	SELECT DF.Id,td.Id,td.subDate,td.MeetingId,td.revNumber
	FROM @TempDocument td
	JOIN [cms].[dbo].[DocumentFile] df
	ON TD.Name = DF.Name
END
--------------------------------------------------------------------------------------------------------------------------

-- populate the ChangeProposal table from DocumentFile -------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[ChangeProposal])
BEGIN
	INSERT INTO [cms].[dbo].[ChangeProposal] ("DocFileId")
	SELECT Id FROM [cms].[dbo].[DocumentFile] df
END
--------------------------------------------------------------------------------------------------------------------------

-- populate the Movement history AND pass INTO the new DB  ---------------------------------------------------------------
IF NOT EXISTS (SELECT Id FROM [cms].[dbo].[MovementHistory])
BEGIN
	DECLARE @i int
	SET @i=0
	WHILE(@i<16)
	BEGIN
		INSERT INTO @TempMovementHistory("SectionId","DocId","RevisionId","MeetingId","MovementDate")
		SELECT om.SectionID,rh.ThisDocumentId,rh.Revision,om.MeetingID,om.MovementDate
		FROM [DLWGCMDB].[dbo].[DLCPMovement] om
		JOIN [DLWGCMDB].[dbo].[Section] os
		ON om.SectionID=os.SectionID
		JOIN [DLWGCMDB].[dbo].DLCP od
		ON om.DLCPID = od.DLCPID
		JOIN [DLWGCMDB].[dbo].[DLCPRevision] olr
		ON od.DLCPID = olr.DLCPID
		JOIN [cms].[dbo].RevisionHistory rh
		ON olr.DLCPID = rh.OriginalDocumentId
		where om.DLCPID IN (select id from [cms].[dbo].[DocumentFile])
		AND om.MeetingID IN (select id from [cms].[dbo].[Meeting])
		AND olr.RevisionNumber=@i
		AND rh.Revision=@i
		ORDER BY OM.DLCPMovementID

		SET @i=@i+1
	END

	INSERT INTO [cms].[dbo].[MovementHistory] ("ChangePropId","MovementId","MovedTime" ,"MeetingId")
	SELECT cp.Id,mh.SectionId,mh.MovementDate,mh.MeetingId FROM @TempMovementHistory mh
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON mh.DocId=cp.DocFileId
	where mh.DocId in (select id from [cms].[dbo].[DocumentFile])
	
END
--------------------------------------------------------------------------------------------------------------------------

-- populate the CommentSheet table with comment sheet documents ----------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[CommentSheet]) AND EXISTS (SELECT * FROM [cms].[dbo].[ChangeProposal])
BEGIN
	IF EXISTS (SELECT * FROM @TempCommentSheetData)
	BEGIN
		DELETE FROM @TempCommentSheetData
	END

	INSERT INTO @TempCommentSheetData ("Name","subDate","approvedDate","statusid","releasabilityId","configItemId","MeetingId","classificationid","DocTypeId","Id","NationId","Active","DlcpNumber")
	SELECT cs.ElectronicDocument,cs.DateCreated,cs.AcceptedDate,fm.NewStatusId,rm.NewReleasabilityId,d.ConfigurationItemID,cs.MeetingID,cm.NewClassificationId,3,cs.DLCPID,cs.OriginatingNationID,cs.Active,d.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCPCommentSheet] cs
	JOIN @ClassificationMatcher cm
	ON cm.OldClassificationId = cs.SecurityClassification
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON d.DLCPID = cs.DLCPID
	JOIN @ReleasabilityMatcher rm
	ON rm.OldReleasabilityId = cs.DistributionCaveat
	JOIN @FileStatusMatcher fm
	ON fm.OldStatusId = cs.SubmissionStatusID
	WHERE cs.AcceptedDate IS NOT NULL
	AND cs.DateCreated IS NOT NULL
	AND CS.DLCPCommentSheetID NOT IN (20989,20914,20710,20524,20669,20616,20576,20541,20655,20648,20900,20859,20691,20611)

	INSERT INTO @TempCommentSheetData ("Name","subDate","approvedDate","statusid","releasabilityId","configItemId","MeetingId","classificationid","DocTypeId","Id","NationId","Active","DlcpNumber")
	SELECT replace(cs.ElectronicDocument,'.doc','GBR-C-M01.doc'),cs.DateCreated,cs.AcceptedDate,fm.NewStatusId,rm.NewReleasabilityId,d.ConfigurationItemID,cs.MeetingID,cm.NewClassificationId,3,cs.DLCPID,cs.OriginatingNationID,cs.Active,d.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCPCommentSheet] cs
	JOIN @ClassificationMatcher cm
	ON cm.OldClassificationId = cs.SecurityClassification
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON d.DLCPID = cs.DLCPID
	JOIN @ReleasabilityMatcher rm
	ON rm.OldReleasabilityId = cs.DistributionCaveat
	JOIN @FileStatusMatcher fm
	ON fm.OldStatusId = cs.SubmissionStatusID
	WHERE cs.DLCPCommentSheetID = 20576

	INSERT INTO @TempCommentSheetData ("Name","subDate","approvedDate","statusid","releasabilityId","configItemId","MeetingId","classificationid","DocTypeId","Id","NationId","Active","DlcpNumber")
	SELECT cs.ElectronicDocument,cs.DateCreated,@DefaultDate,fm.NewStatusId,rm.NewReleasabilityId,d.ConfigurationItemID,cs.MeetingID,cm.NewClassificationId,3,cs.DLCPID,cs.OriginatingNationID,cs.Active,d.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCPCommentSheet] cs
	JOIN @ClassificationMatcher cm
	ON cm.OldClassificationId = cs.SecurityClassification
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON d.DLCPID = cs.DLCPID
	JOIN @ReleasabilityMatcher rm
	ON rm.OldReleasabilityId = cs.DistributionCaveat
	JOIN @FileStatusMatcher fm
	ON fm.OldStatusId = cs.SubmissionStatusID
	WHERE cs.AcceptedDate IS NULL
	AND cs.DateCreated IS NOT NULL
	AND cs.DLCPCommentSheetID not in (20851,20843,20847,20845,20846,20849,20842,20844,20848,20850,21016,20654,20507,20391,20840)
	
	INSERT INTO @TempCommentSheetData ("Name","subDate","approvedDate","statusid","releasabilityId","configItemId","MeetingId","classificationid","DocTypeId","Id","NationId","Active","DlcpNumber")
	SELECT cs.ElectronicDocument,@DefaultDate,cs.AcceptedDate,fm.NewStatusId,rm.NewReleasabilityId,d.ConfigurationItemID,cs.MeetingID,cm.NewClassificationId,3,cs.DLCPID,cs.OriginatingNationID,cs.Active,d.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCPCommentSheet] cs
	JOIN @ClassificationMatcher cm
	ON cm.OldClassificationId = cs.SecurityClassification
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON d.DLCPID = cs.DLCPID
	JOIN @ReleasabilityMatcher rm
	ON rm.OldReleasabilityId = cs.DistributionCaveat
	JOIN @FileStatusMatcher fm
	ON fm.OldStatusId = cs.SubmissionStatusID
	WHERE cs.AcceptedDate IS NOT NULL
	AND cs.DateCreated IS NULL
	


	INSERT INTO @TempCommentSheetData ("Name","subDate","approvedDate","statusid","releasabilityId","configItemId","MeetingId","classificationid","DocTypeId","Id","NationId","Active","DlcpNumber")
	SELECT cs.ElectronicDocument,@DefaultDate,@DefaultDate,fm.NewStatusId,rm.NewReleasabilityId,d.ConfigurationItemID,cs.MeetingID,cm.NewClassificationId,3,cs.DLCPID,cs.OriginatingNationID,cs.Active,d.DLCPNumber
	FROM [DLWGCMDB].[dbo].[DLCPCommentSheet] cs
	JOIN @ClassificationMatcher cm
	ON cm.OldClassificationId = cs.SecurityClassification
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON d.DLCPID = cs.DLCPID
	JOIN @ReleasabilityMatcher rm
	ON rm.OldReleasabilityId = cs.DistributionCaveat
	JOIN @FileStatusMatcher fm
	ON fm.OldStatusId = cs.SubmissionStatusID
	WHERE cs.AcceptedDate IS NULL
	AND cs.DateCreated IS NULL

	update @TempCommentSheetData
	set revNumber=0 
	where Name not like '%-R[0-9].doc'
	AND Name not like '%-R[0-9].docx'

	update @TempCommentSheetData
	set revNumber=1
	where name like '%-R1.doc'

	update @TempCommentSheetData
	set revNumber=2
	where name like '%-R2.doc'

	update @TempCommentSheetData
	set revNumber=3
	where name like '%-R3.doc'

	delete from @TempCommentSheetData where Name like ''

	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber
	FROM @TempCommentSheetData

	INSERT INTO [cms].[dbo].[RevisionHistory] ("OriginalDocumentId","MeetingId","ThisDocumentId","Revision","RevisionDate")
	SELECT df.Id,df.MeetingId,df.Id,df.RevisionNumber,df.UploadedTime
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON df.Name = td.Name
	WHERE td.revNumber=0

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,cp.Id,td.Active,td.approvedDate,nm.newNationId
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN @TempNationMatching nm
	ON nm.oldNationId = td.NationId
	WHERE df.DocTypeId = 3
	AND td.NationId!=8
	AND (td.Name NOT LIKE '%-R[0-9]-%' 	OR td.Name LIKE '%-R0-%')


	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,cp.Id,td.Active,td.approvedDate,nm.newNationId
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN @TempNationMatching nm
	ON nm.oldNationId = td.NationId
	WHERE df.DocTypeId = 3
	AND td.NationId!=8
	AND (td.Name LIKE '%-R[0-9]-%' AND td.Name NOT LIKE '%-R0-%')

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,cp.Id,td.Active,td.approvedDate,666
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	JOIN @TempNationMatching nm
	ON nm.oldNationId = td.NationId
	WHERE df.DocTypeId = 3
	AND td.NationId=8
	AND td.Name like '%-R1-%'
	AND rh.Revision=1

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,cp.Id,td.Active,td.approvedDate,nm.newNationId
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	JOIN @TempNationMatching nm
	ON nm.oldNationId = td.NationId
	WHERE df.DocTypeId = 3
	AND td.NationId!=8
	AND td.Name like '%-R1-%'
	AND rh.Revision=1

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,rh.ThisDocumentId,td.Active,td.approvedDate,666
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	JOIN @TempNationMatching nm
	ON nm.oldNationId = td.NationId
	WHERE df.DocTypeId = 3
	AND td.NationId=8
	AND td.Name like '%-R2-%'
	AND rh.Revision=2

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,cp.Id,td.Active,td.approvedDate,nm.newNationId
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	JOIN @TempNationMatching nm
	ON nm.oldNationId = td.NationId
	WHERE df.DocTypeId = 3
	AND td.NationId!=8
	AND td.Name like '%-R2-%'
	AND rh.Revision=2

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,rh.ThisDocumentId,td.Active,td.approvedDate,666
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	JOIN @TempNationMatching nm
	ON nm.oldNationId = td.NationId
	WHERE df.DocTypeId = 3
	AND td.NationId=8
	AND td.Name like '%-R3-%'
	AND rh.Revision=3

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,cp.Id,td.Active,td.approvedDate,nm.newNationId
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	JOIN @TempNationMatching nm
	ON nm.oldNationId = td.NationId
	WHERE df.DocTypeId = 3
	AND td.NationId!=8
	AND td.Name like '%-R3-%'
	AND rh.Revision=3

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,rh.ThisDocumentId,td.Active,td.approvedDate,666
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	WHERE df.DocTypeId = 3
	AND td.NationId=8
	AND td.Name like '%-R4-%'
	AND rh.Revision=4

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,cp.Id,td.Active,td.approvedDate,nm.newNationId
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	JOIN @TempNationMatching nm
	ON nm.oldNationId = td.NationId
	WHERE df.DocTypeId = 3
	AND td.NationId!=8
	AND td.Name like '%-R4-%'
	AND rh.Revision=4

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,rh.ThisDocumentId,td.Active,td.approvedDate,666
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	WHERE df.DocTypeId = 3
	AND td.NationId=8
	AND td.Name like '%-R5-%'
	AND rh.Revision=5

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,cp.Id,td.Active,td.approvedDate,nm.newNationId
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	JOIN @TempNationMatching nm
	ON nm.oldNationId = td.NationId
	WHERE df.DocTypeId = 3
	AND td.NationId!=8
	AND td.Name like '%-R5-%'
	AND rh.Revision=5

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,cp.Id,td.Active,td.approvedDate,nm.newNationId
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	JOIN @TempNationMatching nm
	ON nm.oldNationId = td.NationId
	WHERE df.DocTypeId = 3
	AND td.NationId=8
	AND td.Name like '%-R6-%'
	AND rh.Revision=6

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,cp.Id,td.Active,td.approvedDate,nm.newNationId
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	JOIN @TempNationMatching nm
	ON nm.oldNationId = td.NationId
	WHERE df.DocTypeId = 3
	AND td.NationId!=8
	AND td.Name like '%-R6-%'
	AND rh.Revision=6

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,rh.ThisDocumentId,td.Active,td.approvedDate,666
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	WHERE df.DocTypeId = 3
	AND td.NationId=8
	AND td.Name like '%-R7-%'
	AND rh.Revision=7

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,cp.Id,td.Active,td.approvedDate,nm.newNationId
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	JOIN @TempNationMatching nm
	ON nm.oldNationId = td.NationId
	WHERE df.DocTypeId = 3
	AND td.NationId!=8
	AND td.Name like '%-R7-%'
	AND rh.Revision=7

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,rh.ThisDocumentId,td.Active,td.approvedDate,666
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	WHERE df.DocTypeId = 3
	AND td.NationId=8
	AND td.Name like '%-R8-%'
	AND rh.Revision=8

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,cp.Id,td.Active,td.approvedDate,nm.newNationId
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	JOIN @TempNationMatching nm
	ON nm.oldNationId = td.NationId
	WHERE df.DocTypeId = 3
	AND td.NationId!=8
	AND td.Name like '%-R8-%'
	AND rh.Revision=8

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,rh.ThisDocumentId,td.Active,td.approvedDate,666
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	WHERE df.DocTypeId = 3
	AND td.NationId=8
	AND td.Name like '%-R9-%'
	AND rh.Revision=9

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,cp.Id,td.Active,td.approvedDate,nm.newNationId
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	JOIN @TempNationMatching nm
	ON nm.oldNationId = td.NationId
	WHERE df.DocTypeId = 3
	AND td.NationId!=8
	AND td.Name like '%-R9-%'
	AND rh.Revision=9

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,rh.ThisDocumentId,td.Active,td.approvedDate,666
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	WHERE df.DocTypeId = 3
	AND td.NationId=8
	AND td.Name like '%-R10-%'
	AND rh.Revision=10

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,cp.Id,td.Active,td.approvedDate,nm.newNationId
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	JOIN @TempNationMatching nm
	ON nm.oldNationId = td.NationId
	WHERE df.DocTypeId = 3
	AND td.NationId!=8
	AND td.Name like '%-R10-%'
	AND rh.Revision=10

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,rh.ThisDocumentId,td.Active,td.approvedDate,666
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	WHERE df.DocTypeId = 3
	AND td.NationId=8
	AND td.Name like '%-R11-%'
	AND rh.Revision=11

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,cp.Id,td.Active,td.approvedDate,nm.newNationId
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	JOIN @TempNationMatching nm
	ON nm.oldNationId = td.NationId
	WHERE df.DocTypeId = 3
	AND td.NationId!=8
	AND td.Name like '%-R11-%'
	AND rh.Revision=11

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,rh.ThisDocumentId,td.Active,td.approvedDate,666
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	WHERE df.DocTypeId = 3
	AND td.NationId=8
	AND td.Name like '%-R12-%'
	AND rh.Revision=12

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,cp.Id,td.Active,td.approvedDate,nm.newNationId
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	JOIN @TempNationMatching nm
	ON nm.oldNationId = td.NationId
	WHERE df.DocTypeId = 3
	AND td.NationId!=8
	AND td.Name like '%-R12-%'
	AND rh.Revision=12

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,rh.ThisDocumentId,td.Active,td.approvedDate,666
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	WHERE df.DocTypeId = 3
	AND td.NationId=8
	AND td.Name like '%-R13-%'
	AND rh.Revision=13

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,cp.Id,td.Active,td.approvedDate,nm.newNationId
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	JOIN @TempNationMatching nm
	ON nm.oldNationId = td.NationId
	WHERE df.DocTypeId = 3
	AND td.NationId!=8
	AND td.Name like '%-R13-%'
	AND rh.Revision=13

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,rh.ThisDocumentId,td.Active,td.approvedDate,666
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	WHERE df.DocTypeId = 3
	AND td.NationId=8
	AND td.Name like '%-R14-%'
	AND rh.Revision=14

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,cp.Id,td.Active,td.approvedDate,nm.newNationId
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	JOIN @TempNationMatching nm
	ON nm.oldNationId = td.NationId
	WHERE df.DocTypeId = 3
	AND td.NationId!=8
	AND td.Name like '%-R14-%'
	AND rh.Revision=14

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,rh.ThisDocumentId,td.Active,td.approvedDate,666
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	WHERE df.DocTypeId = 3
	AND td.NationId=8
	AND td.Name like '%-R15-%'
	AND rh.Revision=15

	INSERT INTO [cms].[dbo].[CommentSheet] ("MeetingId","DocId","ChangePropId","Status","AcceptedDate","NationId")
	SELECT df.MeetingId,df.Id,cp.Id,td.Active,td.approvedDate,nm.newNationId
	FROM @TempCommentSheetData td
	JOIN [cms].[dbo].[DocumentFile] df
	ON td.Name = df.Name
	JOIN [cms].[dbo].[ChangeProposal] cp
	ON td.Id = cp.DocFileId
	JOIN [cms].[dbo].[RevisionHistory] rh
	ON rh.OriginalDocumentId = cp.DocFileId
	JOIN @TempNationMatching nm
	ON nm.oldNationId = td.NationId
	WHERE df.DocTypeId = 3
	AND td.NationId!=8
	AND td.Name like '%-R15-%'
	AND rh.Revision=15
END
--------------------------------------------------------------------------------------------------------------------------
-- migrate the data for ML Documents  ------------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[MultiLinkDocuments]) AND EXISTS (SELECT * FROM [cms].[dbo].[ChangeProposal])
BEGIN
	insert into [cms].[dbo].[MultiLinkDocuments] ("MlNumberId","ChangeProposalId")
	select ml.MultilinkNumber,cp.Id
	from [DLWGCMDB].[dbo].[Multilink] ml
	join [DLWGCMDB].[dbo].[MultilinkMembership] mlm
	on ml.MultilinkID = mlm.MultilinkID
	join [cms].[dbo].[ChangeProposal] cp
	on mlm.DLCPID = cp.DocFileId
END
--------------------------------------------------------------------------------------------------------------------------