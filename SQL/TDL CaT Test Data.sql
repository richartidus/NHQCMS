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

SET IDENTITY_INSERT Nation ON;
INSERT INTO "Nation" ("Id", "Name", "Abbreviation", "ShortAbbreviation", "CommunityId") VALUES
	(2, 'Albania', 'ALB', 'AL', 4),
	(3, 'Belgium', 'BEL', 'BE', 3),
	(4, 'Bulgaria', 'BGR', 'BU', 3),
	(5, 'Canada', 'CAN', 'CA', 4),
	(6, 'Czech Republic', 'CZE', 'CZ', 3),
	(7, 'Denmark', 'DNK', 'DA', 1),
	(8, 'Estonia', 'EST', 'ES', 3),
	(9, 'France', 'FRA', 'FR', 1),
	(10, 'Germany', 'DEU', 'GE', 1),
	(11, 'Greece', 'GRC', 'GR', 1),
	(12, 'Croatia', 'HRV', 'HR', 3),
	(13, 'Hungary', 'HUN', 'HU', 4),
	(14, 'Iceland', 'ISL', 'IS', 1),
	(15, 'Italy', 'ITA', 'IT', 1),
	(16, 'Latvia', 'LVA', 'LA', 3),
	(17, 'Lithuania', 'LTU', 'LI', 3),
	(18, 'Luxembourg', 'LUX', 'LU', 1),
	(19, 'Netherlands', 'NLD', 'NL', 1),
	(20, 'Norway', 'NOR', 'NO', 1),
	(21, 'Poland', 'POL', 'PL', 1),
	(22, 'Portugal', 'PRT', 'PO', 3),
	(23, 'Romania', 'ROU', 'RO', 1),
	(24, 'Slovakia', 'SVK', 'SK', 1),
	(25, 'Slovenia', 'SVN', 'SN', 3),
	(26, 'Spain', 'ESP', 'SP', 1),
	(27, 'Turkey', 'TUR', 'TU', 4),
	(28, 'United Kingdom', 'GBR', 'UK', 1),
	(29, 'United States', 'USA', 'US', 4),
	(30, 'Australia', 'AUS', 'AU', 4),
	(31, 'Ireland', 'IRE', 'IR', 1),
	(32, 'Armenia', 'ARM', 'AR', 3),
	(33, 'Austria', 'AST', 'AS', 3),
	(34, 'Azerbaijan', 'AZE', 'AZ', 3),
	(38, 'Belarus', 'BLA', 'BA', 3),
	(39, 'Bosnia Herzigoniwa', 'BOS', 'BO', 3),
	(40, 'The Former Yugoslav Republic of Macedonia', 'YUG', 'YU', 3),
	(41, 'Finland', 'FIN', 'FI', 3),
	(43, 'Georgia', 'GEO', 'GO', 3),
	(44, 'Kazakhstan', 'KAZ', 'KA', 3),
	(45, 'Kyrgizstan', 'KYR', 'KY', 3),
	(46, 'Malta', 'MAL', 'MA', 3),
	(47, 'Moldova', 'MOL', 'MO', 3),
	(49, 'Montenegro', 'MON', 'MN', 3),
	(50, 'Serbia', 'SER', 'SE', 4),
	(51, 'Sweden', 'SWE', 'SW', 4),
	(53, 'Switzerland', 'SWI', 'SI', 3),
	(54, 'Tajikistan', 'TAJ', 'TA', 4),
	(57, 'Turkmenistan', 'TRK', 'TR', 4),
	(58, 'Ukraine', 'UKR', 'UR', 3),
	(60, 'Usbekistan', 'USB', 'UB', 3),
	(62, 'Algeria', 'ALG', 'AG', 4),
	(63, 'Egypt', 'EGY', 'EG', 4),
	(66, 'Israel', 'ISR', 'IA', 4),
	(67, 'Jordan', 'JOR', 'JO', 3),
	(69, 'Mauritania', 'MAU', 'MR', 4),
	(72, 'Morocco', 'MOR', 'MC', 4),
	(74, 'Tunesia', 'TUN', 'TN', 4),
	(76, 'Bahrain', 'BAH', 'BH', 4),
	(77, 'Kuwait', 'KUW', 'KU', 3),
	(82, 'Quatar', 'QUA', 'QU', 4),
	(83, 'United Arab Emirates', 'UAE', 'UA', 4),
	(84, 'Afghanistan', 'AFG', 'AF', 4),
	(85, 'Japan', 'JAP', 'JA', 4),
	(86, 'New Zealand', 'NEW', 'NE', 3),
	(87, 'South Korea', 'SOU', 'SO', 4),
	(90, 'Itrak', 'IRK', 'RK', 3),
	(91, 'Pakistan', 'PAK', 'PA', 3),
	(94, 'Mongolia', 'MNG', 'MG', 3),
	(95, 'South Africa', 'SFR', 'SA', 4),
	(96, 'Tonga', 'TON', 'TO', 3),
	(97, 'El Salvadore', 'ELS', 'EL', 4),
	(98, 'India', 'IND', 'IN', 3),
	(99, 'Brazil', 'BRA', 'BR', 3),
	(101, 'Taiwan', 'TAI', 'TI', 4),
	(104, 'Singapore', 'SIN', 'SG', 3),
	(105, 'China', 'CHI', 'CH', 3);
SET IDENTITY_INSERT Nation OFF;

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
