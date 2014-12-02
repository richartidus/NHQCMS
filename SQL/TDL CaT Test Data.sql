SET IDENTITY_INSERT Classification ON;
INSERT INTO "Classification" ("Id", "Name", "InternetTransmissible") VALUES
	(1, 'NATO Unclassified', 'True'),
	(2, 'NATO/EAPC Unclassified', 'True');
SET IDENTITY_INSERT Classification OFF;

SET IDENTITY_INSERT Community ON;
INSERT INTO "Community" ("Id", "Name") VALUES
	(3, 'EAPC'),
	(1, 'NATO Full'),
	(4, 'PfP');
SET IDENTITY_INSERT Community OFF;

SET IDENTITY_INSERT [dbo].[Group] ON;
INSERT INTO "Group" ("Id", "Name", "ParentId","DocumentPrefix","GroupType") VALUES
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
	(23, 'Network and Security', 11,'Network and Security',3),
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
SET IDENTITY_INSERT [dbo].[Group] OFF;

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
	(105, 'China', 'CHI',0,0);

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
	(28, 'UK', 1),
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
	(105, 'CH', 3);

SET IDENTITY_INSERT NatoRankTitle ON;
INSERT INTO "NatoRankTitle" ("Id", "Name") VALUES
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
SET IDENTITY_INSERT NatoRankTitle OFF;

SET IDENTITY_INSERT Releasability ON;
INSERT INTO "Releasability" ("Id", "Name") VALUES
	(4, 'Australia'),
	(2, 'EAPC'),
	(1, 'EAPC and Australia'),
	(3, 'PfP'),
	(5,'Default');
SET IDENTITY_INSERT Releasability OFF;

INSERT INTO "ReleasabilityCommunities" ("Releasability_Id", "Community_Id") VALUES
	(1, 1),
	(2, 1),
	(3, 1),
	(4, 1),
	(1, 3),
	(2, 3),
	(3, 4),
	(5,1);

INSERT INTO "ReleasabilityNations" ("Releasability_Id", "Nation_Id") VALUES
	(1, 30),
	(4, 30);

SET IDENTITY_INSERT [dbo].[Service] ON;
INSERT INTO "Service" ("Id", "Name") VALUES
	(2, 'Air Force'),
	(1, 'Army'),
	(6, 'Civilian'),
	(5, 'Coast Guard'),
	(4, 'Marines'),
	(3, 'Navy');
SET IDENTITY_INSERT [dbo].[Service] OFF;

insert into FileTypes values('.docx','.dotx','WordDoc', 0),
('.pdf','.pdf','PDF',0);

insert into DocumentType values ('WorkingPaper','WP','Working Paper','Title|DocNumber|ConfigItem|Revisions|Group|Classification|Releasability|GroupId',1,0)
insert into DocumentType values ('ChangeProposal','CP','Change Proposal','Title|DocNumber|ConfigItem|Revisions|Group|Classification|Releasability|GroupId',1,0)
insert into DocumentType values('CommentSheet','C','Comment Sheet','Title|DocNumber|Releasability|Classification|RelatedDocs',1,0)

insert into DocumentNumberComponentOrdering values('Group|-|Relevancy|-|Number|-|ConfigurationItem|-|Nation|-|Meeting|-|Revision',2,0)
insert into DocumentNumberComponentOrdering values('Group|-|Nation|-|Meeting|-|DocType|-|Number|-|Title',1,0)
insert into DocumentNumberComponentOrdering values('CPNumber|-|Nation|-|DocType|-|Meeting',3,0)


SET IDENTITY_INSERT [dbo].[User] ON;
INSERT INTO "User" ("Id", "LastName", "FirstName", "Organisation", "Position", "Email", "Phone", "AdditionalAddressInfo", "HouseNo", "Street", "City", "State", "ZipCode", "Country", "Nationality_Id", "NatoRankTitle_Id", "Service_Id", "AspNetMembershipId") VALUES
	(1, 'Newman', 'Ben', 'borwell Ltd.', 'Software Engineer', 'ben.newman@borwell.com', '441684377980', 'Malvern Hills Science Park', 'Unit 32', 'Geraldine Road', 'Malvern', 'Worcestershire', 'WR14 3SZ', 'United Kingdom', 28, 1, 6, '747c121d-5ef1-4d70-ad45-4c81be80080c'),
	(2, 'Green', 'Simon', 'borwell Ltd.', 'Software Engineer', 'simon@borwell.com', '441684377980', 'Malvern Hills Science Park', 'Unit 32', 'Geraldine Road', 'Malvern', 'Worcestershire', 'WR14 3SZ', 'United Kingdom', 28, 1, 6, 'ed04451d-0b1a-4e58-98cc-d7ac0ff631dc'),
	(3, 'Madderson', 'Jack', 'borwell Ltd.', 'Software Engineer', 'jack.madderson@borwell.com', '441684377980', 'Malvern Hills Science Park', 'Unit 32', 'Geraldine Road', 'Malvern', 'Worcestershire', 'WR14 3SZ', 'United Kingdom', 28, 1, 6, '46842bbb-8e6a-4ffd-92fc-618d2c1678f7'),
	(4, 'Mathieson', 'George', 'borwell Ltd.', 'Software Engineer', 'george.mathieson@borwell.com', '441684377980', 'Malvern Hills Science Park', 'Unit 32', 'Geraldine Road', 'Malvern', 'Worcestershire', 'WR14 3SZ', 'United Kingdom', 28, 1, 6, '90f44761-51b1-4176-8a75-2e52fb837205');
SET IDENTITY_INSERT [dbo].[User] OFF;

SET IDENTITY_INSERT [dbo].[Account] ON;
INSERT INTO "Account" ("Id", "Role", "Group_Id", "User_Id", "Status", "ApprovedByHoD", "ApprovedByManager") VALUES
                      (   1,      1,          3,         1,        3,               1,                   1),
                      (   2,      1,          3,         2,        3,               1,                   1),
                      (   3,      1,          3,         3,        3,               1,                   1),
                      (   4,      1,          3,         4,        3,               1,                   1);
SET IDENTITY_INSERT [dbo].[Account] OFF;
