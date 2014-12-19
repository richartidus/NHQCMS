---- INSERT standard data INTO the new DB  --------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[Classification])
BEGIN
	SET IDENTITY_INSERT [cms].[dbo].[Classification] ON;
	INSERT INTO [cms].[dbo].[Classification] ("Id", "Name", "InternetTransmissible") VALUES
	(1, 'NATO Unclassified', 'True'),
	(2, 'NATO/EAPC Unclassified', 'True');
	SET IDENTITY_INSERT [cms].[dbo].[Classification] OFF;

	SET IDENTITY_INSERT [cms].[dbo].[Community] ON;
	INSERT [cms].[dbo].[Community] ([Id], [Name], [Archived]) VALUES (1, N'North Atlantic Treaty Organisation (NATO)', 0);
	INSERT [cms].[dbo].[Community] ([Id], [Name], [Archived]) VALUES (3, N'European Atlantic Parntership Council (EAPC)', 0);
	INSERT [cms].[dbo].[Community] ([Id], [Name], [Archived]) VALUES (4, N'Partnership for Peace (PfP)', 0);
	INSERT [cms].[dbo].[Community] ([Id], [Name], [Archived]) VALUES (5, N'Partners Across the Globe (PatG)', 0);
	INSERT [cms].[dbo].[Community] ([Id], [Name], [Archived]) VALUES (6, N'Mediterranean Dialouge (Med D)', 0);
	INSERT [cms].[dbo].[Community] ([Id], [Name], [Archived]) VALUES (7, N'Contact Countries (CC)', 0);
	INSERT [cms].[dbo].[Community] ([Id], [Name], [Archived]) VALUES (8, N'Istanbul Cooperation Initiative (ICI)', 0);
	SET IDENTITY_INSERT [cms].[dbo].[Community] OFF;

	SET IDENTITY_INSERT [cms].[dbo].[Group] ON;
	INSERT INTO [cms].[dbo].[Group] ("Id", "Name", "ParentId","DocumentPrefix","GroupType","Archived") VALUES
	(3, 'TDL CaT', 11,'TDL',3, 0),
	(4, 'C3 Board', NULL,'AC/322',1, 0),
	(5, 'MC3 CaT', 4,'MC3',3, 0),
	(6, 'NIMA', 4,'NIMA',0, 0),
	(7, 'Architecture CaT', 4,'Architecture',3, 0),
	(8, 'Interop Profiles CaT', 4,'Interop Profiles',3, 0),
	(9, 'Tiger Team TOR', 4,'Tiger Team',0, 0),
	(10, 'NPMA-NPAG', 4,'NPMA-NPAG',0, 0),
	(11, 'CaP/1 CIS', 4,'AC/322(CP1)',2, 0),
	(12, 'TDL CaT ITS', 3,'TDL ITS',3, 0),
	(13, 'TDL CaT NMS', 3,'TDL NMS',3, 0),
	(14, 'TDL CaT XMLS', 3,'TDL XMLS',3, 0),
	(15, 'ALTBMD Workshop',3, 'TDL ALTBMDWS',3, 0),
	(16, 'Link 22 Transition Workshop', 3,'TDL L22TWS',3, 0),
	(17, 'NTDLS', 3,'NTDLS',3, 0),
	(18, 'LOS Comms CaT', 11,'LOS Comms',3, 0),
	(19, 'NACPWS', 18,'NACPWS',3, 0),
	(20, 'BLOS Comms', 18,'BLOS Comms',3, 0),
	(21, 'MTF CaT', 11,'MTF',3, 0),
	(22, 'SATCOM CaT', 11,'SATCOM',3, 0),
	(23, 'Network AND Security', 11,'Network AND Security',3, 0),
	(24, 'IIS CaT', 11,'IIS',3, 0),
	(25, 'NSG', 24,'NSG',3, 0),
	(26, 'CaP/2 Nav/Ident', 4,'AC/322(CP2)',2, 0),
	(27, 'FFT CaT', 26,'FFT',3, 0),
	(28, 'BCID CaT', 26,'BCID',3, 0),
	(29, 'IFF CaT', 26,'IFF',3, 0),
	(30, 'NAVWAR CaT',26, 'NAVWAR',3, 0),
	(32, 'CaP/3 Civ/Mil Spectrum', 4,'AC/322(CP3)',2, 0),
	(33, 'SpA CaT',32,'SpA',3, 0),
	(34, 'WRC15 CaT', 32,'WRC15',3, 0),
	(35, 'ISTCCT', 32,'ISTCCT',3, 0),
	(36, 'UHF REORG CaT', 32,'UHF REORG',3, 0),
	(37, 'CaP/4 IA & Cyber Defence', 4,'AC/322(CP4)',2, 0),
	(38, 'IA CD Workshops', NULL,NULL,3, 0),
	(39, 'Crypto CaT', 37,'Crypto',3, 0),
	(40, 'Common Criteria CaT',37,'Common Criteria',3, 0),
	(41, 'Cyber Defence CaT', 37,'Cyber Defence',3, 0),
	(42, 'Interop Assessment', NULL,NULL,3, 0),
	(43, 'C3B CFI', 37,'C3B CFI',3, 0),
	(44, 'NCPAC Workshop', 37,'NCPACWS',3, 0),
	(45, 'SC (CISS)', 37,'SC (CISS)',3, 0),
	(47, 'Meta Data Harmonisation', 37,'Meta Data Harmonisation',3, 0),
	(48, 'WECDIS CaT', 37,'WECDIS',3, 0),
	(0,'DUMMY',0,'DUMMY',1, 1);
	SET IDENTITY_INSERT [cms].[dbo].[Group] OFF;

	SET IDENTITY_INSERT [cms].[dbo].[Nation] ON;
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (2, N'Albania', N'ALB', N'AL', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (3, N'Belgium', N'BEL', N'BE', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (4, N'Bulgaria', N'BGR', N'BG', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (5, N'Canada', N'CAN', N'CA', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (6, N'Czech Republic', N'CZE', N'CZ', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (7, N'Denmark', N'DNK', N'DA', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (8, N'Estonia', N'EST', N'EN', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (9, N'France', N'FRA', N'FR', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (10, N'Germany', N'DEU', N'GE', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (11, N'Greece', N'GRC', N'GR', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (12, N'Croatia', N'HRV', N'HR', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (13, N'Hungary', N'HUN', N'HU', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (14, N'Iceland', N'ISL', N'IC', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (15, N'Italy', N'ITA', N'IT', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (16, N'Latvia', N'LVA', N'LG', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (17, N'Lithuania', N'LTU', N'LH', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (18, N'Luxembourg', N'LUX', N'LU', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (19, N'Netherlands', N'NLD', N'NL', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (20, N'Norway', N'NOR', N'NO', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (21, N'Poland', N'POL', N'PL', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (22, N'Portugal', N'PRT', N'PO', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (23, N'Romania', N'ROU', N'RO', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (24, N'Slovakia', N'SVK', N'LO', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (25, N'Slovenia', N'SVN', N'SI', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (26, N'Spain', N'ESP', N'SP', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (27, N'Turkey', N'TUR', N'TU', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (28, N'United Kingdom', N'GBR', N'UK', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (29, N'United States', N'USA', N'US', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (30, N'Australia', N'AUS', N'AS', 5, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (31, N'Ireland', N'IRL', N'EI', 4, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (32, N'Armenia', N'ARM', N'AM', 4, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (33, N'Austria', N'AUT', N'AU', 4, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (34, N'Azerbaijan', N'AZE', N'AJ', 4, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (38, N'Belarus', N'BLR', N'BY', 4, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (40, N'the former Yugoslav Republic of Macedonia', N'FYR', N'FY', 4, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (41, N'Finland', N'FIN', N'FI', 4, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (43, N'Georgia', N'GEO', N'GO', 4, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (44, N'Kazakhstan', N'KAZ', N'KZ', 4, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (45, N'Kyrgizstan', N'KGZ', N'KG', 4, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (46, N'Malta', N'MLT', N'MT', 4, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (47, N'Moldova', N'MDA', N'MD', 4, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (49, N'Montenegro', N'MNE', N'ME', 4, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (50, N'Serbia', N'SRB', N'RS', 4, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (51, N'Sweden', N'SWE', N'SW', 4, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (53, N'Switzerland', N'CHE', N'SZ', 4, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (54, N'Tajikistan', N'TJK', N'TI', 4, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (57, N'Turkmenistan', N'TKM', N'TX', 4, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (58, N'Ukraine', N'UKR', N'UP', 4, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (60, N'Uzbekistan', N'UZB', N'UZ', 4, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (62, N'Algeria', N'DZA', N'AG', 6, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (63, N'Egypt', N'EGY', N'EG', 6, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (66, N'Israel', N'ISR', N'IS', 6, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (67, N'Jordan', N'JOR', N'JO', 6, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (69, N'Mauritania', N'MRT', N'MR', 6, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (72, N'Morocco', N'MAR', N'MO', 6, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (74, N'Tunesia', N'TUN', N'TS', 6, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (76, N'Bahrain', N'BHR', N'BA', 8, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (77, N'Kuwait', N'KWT', N'KU', 8, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (82, N'Qatar', N'OAT', N'QA', 8, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (83, N'United Arab Emirates', N'ARE', N'TC', 8, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (84, N'Afghanistan', N'AFG', N'AF', 5, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (85, N'Japan', N'JPN', N'JA', 5, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (86, N'New Zealand', N'NZL', N'NZ', 5, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (87, N'South Korea', N'KOR', N'KS', 5, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (90, N'Irak', N'IRQ', N'IZ', 5, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (91, N'Pakistan', N'PAK', N'PK', 5, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (94, N'Mongolia', N'MNG', N'MG', 5, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (95, N'South Africa', N'ZAF', N'SF', 7, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (96, N'Tonga', N'TON', N'TN', 7, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (97, N'El Salvadore', N'SLV', N'ES', 7, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (98, N'India', N'IND', N'IN', 7, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (99, N'Brazil', N'BRA', N'BR', 7, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (101, N'Taiwan', N'TWN', N'TW', 7, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (104, N'Singapore', N'SGP', N'SN', 7, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (105, N'China', N'CHN', N'CH', 7, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (666, N'DLSS', N'DLS', N'DL', 1, 0);
	INSERT [cms].[dbo].[Nation] ([Id], [Name], [Abbreviation], [ShortAbbreviation], [CommunityId], [Archived]) VALUES (671, N'Bosnia Herzigovina', N'BIH', N'BK', 4, 0);
	SET IDENTITY_INSERT [cms].[dbo].[Nation] OFF;

	SET IDENTITY_INSERT [cms].[dbo].[NatoRankTitle] ON;
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (1, N'Mr', 1, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (2, N'Mrs', 1, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (3, N'OR-1', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (4, N'OR-2', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (5, N'OR-3', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (6, N'OR-4', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (7, N'OR-5', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (8, N'OR-6', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (9, N'OR-7', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (10, N'OR-8', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (11, N'OR-9', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (12, N'WO', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (13, N'OF-1', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (14, N'OF-2', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (15, N'OF-3', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (16, N'OF-4', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (17, N'OF-5', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (18, N'OF-6', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (19, N'OF-7', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (20, N'OF-8', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (21, N'OF-9', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (24, N'Dr', 1, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (25, N'Prof', 1, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (26, N'B1', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (27, N'B2', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (28, N'B3', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (29, N'B4', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (30, N'B5', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (31, N'B6', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (32, N'A1', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (33, N'A2', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (34, N'A3', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (35, N'A4', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (36, N'A5', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (37, N'A6', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (38, N'A7', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (39, N'Sgt', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (40, N'MSgt', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (41, N'Cdr', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (42, N'LtCdr', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (43, N'Lt', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (44, N'Ens', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (45, N'Capt', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (46, N'SSgt', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (47, N'FltLt', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (48, N'WgCdr', 0, 0);
	INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (49, N'Miss', 1, 0);
	SET IDENTITY_INSERT [cms].[dbo].[NatoRankTitle] OFF;

	SET IDENTITY_INSERT [cms].[dbo].[Releasability] ON;
	INSERT [cms].[dbo].[Releasability] ([Id], [Name], [Archived]) VALUES (1, N'EAPC AND Australia', 0);
	INSERT [cms].[dbo].[Releasability] ([Id], [Name], [Archived]) VALUES (2, N'EAPC', 0);
	INSERT [cms].[dbo].[Releasability] ([Id], [Name], [Archived]) VALUES (3, N'PfP', 0);
	INSERT [cms].[dbo].[Releasability] ([Id], [Name], [Archived]) VALUES (4, N'Australia', 0);
	INSERT [cms].[dbo].[Releasability] ([Id], [Name], [Archived]) VALUES (5, N'None', 0);
	INSERT [cms].[dbo].[Releasability] ([Id], [Name], [Archived]) VALUES (6, N'Contact Countries', 0);
	INSERT [cms].[dbo].[Releasability] ([Id], [Name], [Archived]) VALUES (7, N'ICI', 0);
	INSERT [cms].[dbo].[Releasability] ([Id], [Name], [Archived]) VALUES (8, N'MD', 0);
	INSERT [cms].[dbo].[Releasability] ([Id], [Name], [Archived]) VALUES (9, N'Partners Around the Globe', 0);
	INSERT [cms].[dbo].[Releasability] ([Id], [Name], [Archived]) VALUES (10, N'Orignators Choice', 0);
	SET IDENTITY_INSERT [cms].[dbo].[Releasability] OFF;
	INSERT [cms].[dbo].[ReleasabilityNations] ([Releasability_Id], [Nation_Id]) VALUES (1, 30);
	INSERT [cms].[dbo].[ReleasabilityNations] ([Releasability_Id], [Nation_Id]) VALUES (4, 30);
	INSERT [cms].[dbo].[ReleasabilityCommunities] ([Releasability_Id], [Community_Id]) VALUES (1, 1);
	INSERT [cms].[dbo].[ReleasabilityCommunities] ([Releasability_Id], [Community_Id]) VALUES (2, 1);
	INSERT [cms].[dbo].[ReleasabilityCommunities] ([Releasability_Id], [Community_Id]) VALUES (3, 1);
	INSERT [cms].[dbo].[ReleasabilityCommunities] ([Releasability_Id], [Community_Id]) VALUES (4, 1);
	INSERT [cms].[dbo].[ReleasabilityCommunities] ([Releasability_Id], [Community_Id]) VALUES (5, 1);
	INSERT [cms].[dbo].[ReleasabilityCommunities] ([Releasability_Id], [Community_Id]) VALUES (6, 1);
	INSERT [cms].[dbo].[ReleasabilityCommunities] ([Releasability_Id], [Community_Id]) VALUES (7, 1);
	INSERT [cms].[dbo].[ReleasabilityCommunities] ([Releasability_Id], [Community_Id]) VALUES (8, 1);
	INSERT [cms].[dbo].[ReleasabilityCommunities] ([Releasability_Id], [Community_Id]) VALUES (9, 1);
	INSERT [cms].[dbo].[ReleasabilityCommunities] ([Releasability_Id], [Community_Id]) VALUES (1, 3);
	INSERT [cms].[dbo].[ReleasabilityCommunities] ([Releasability_Id], [Community_Id]) VALUES (2, 3);
	INSERT [cms].[dbo].[ReleasabilityCommunities] ([Releasability_Id], [Community_Id]) VALUES (3, 4);
	INSERT [cms].[dbo].[ReleasabilityCommunities] ([Releasability_Id], [Community_Id]) VALUES (9, 5);
	INSERT [cms].[dbo].[ReleasabilityCommunities] ([Releasability_Id], [Community_Id]) VALUES (8, 6);
	INSERT [cms].[dbo].[ReleasabilityCommunities] ([Releasability_Id], [Community_Id]) VALUES (6, 7);
	INSERT [cms].[dbo].[ReleasabilityCommunities] ([Releasability_Id], [Community_Id]) VALUES (7, 8);

	INSERT INTO [cms].[dbo].[FileTypes] ("FileExtension", "TemplateExtension", "TypeName") VALUES
	('.docx','.dotx','WordDoc'),
	('.pdf','.pdf','PDF');

	SET IDENTITY_INSERT [cms].[dbo].[DocumentNumberComponentOrdering] ON;
	INSERT INTO [cms].[dbo].[DocumentNumberComponentOrdering] ("Id","Order")
	VALUES (1,'Group|-|Nation|-|Meeting|-|DocType|-|Number|-|Title'),
	(2,'Group|-|Relevancy|-|Number|-|ConfigurationItem|-|Nation|-|Meeting|-|Revision'),
	(3,'CPNumber|-|Nation|-|DocType|-|Meeting')
	SET IDENTITY_INSERT [cms].[dbo].[DocumentNumberComponentOrdering] OFF;

	SET IDENTITY_INSERT [cms].[dbo].[DocumentType] ON;
	INSERT INTO [cms].[dbo].[DocumentType] ("Id","Name","Abbreviation","Title","Tags","FileTypeId","DocNumberOrderId")
	VALUES (1,'WorkingPaper','WP','Working Paper','Title|DocNumber|Revisions|Group|Classification|Releasability|GroupId|Classification2|Date',1,1),
		(2,'ChangeProposal','CP','Change Proposal','Title|DocNumber|ConfigItem|Revisions|Group|Classification|Releasability|GroupId',1,2),
		(3,'CommentSheet','C','Comment Sheet','Title|DocNumber|Releasability|Classification|RelatedDocs|Classification2',1,3),
		(4,'InformationPaper','IP','Information Paper','Title|DocNumber|Revisions|Group|Classification|Releasability|GroupId|Classification2|Date',1,1)
	SET IDENTITY_INSERT [cms].[dbo].[DocumentType] OFF;

END
--------------------------------------------------------------------------------------------------------------------------

---------- declare the temporary tables AND variables required for the transfer-------------------------------------------
DECLARE @TempConfigurationItem TABLE (Id int,Name nvarchar(100),Abbreviation nvarchar(10),active bit,CiOrder int,dormant bit,custodian int,groupId int)
DECLARE @TempNationMatching TABLE (newNationId int,oldNationId int)
DECLARE @TempConfigurationItemEdition TABLE (Id int, ConfigItemId int,Name nvarchar(100),Active bit,CurrentBaseline bit,StatusOrder int)
DECLARE @TempMeeting TABLE (Id int,Number int,Start date,EndDate date,location nvarchar(max),hostId int,groupId int)
DECLARE @TempDocument Table (Id int, configItemId int,DocTypeId int,MeetingId int,classificationid int,title nvarchar(max),Name nvarchar(400),revNumber int,statusid int,releasabilityId int,
	subDate datetime,approvedDate datetime,DlcpNumber int,nationId int)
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
DECLARE @TempVotingPeriod TABLE (StartDate datetime, EndDate datetime,MeetingId int,docId int,periodId int,DLCPVotingPeriodID int)
DECLARE @TempVotingHistory TABLE (DocVotingId int,nationId int, movementId int,voteDate datetime,archived bit)
DECLARE @VotingHistoryLink TABLE (DLCPVotingPeriodID int,PeriodId int)
DECLARE @MeetingId int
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
	SET IDENTITY_INSERT [cms].[dbo].[ConfigurationItem] ON;
	INSERT INTO [cms].[dbo].ConfigurationItem ("Id","Name","Abbreviation","Active","CiOrder","Dormant","CustodianId","GroupId")
	VALUES (0,'DUMMY','DUMMY',0,0,0,666,0)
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
	SET IDENTITY_INSERT [cms].[dbo].[Movement] ON;
	INSERT INTO [cms].[dbo].[Movement] ("Id","Name","MovementOrder","Archived","Active","AllowVote","AllowRevisions","VoteFrom")
	VALUES (2,'B',1,0,1,1,1,1),(3,'C',2,0,1,1,1,1),(4,'D',3,0,1,1,1,1),(5,'E',4,0,1,1,1,1),(6,'F',6,0,1,1,0,0),
		   (7,'G',8,0,1,0,0,0),(8,'H',5,0,1,1,1,0),(9,'I',7,0,1,0,0,0),(10,'U',0,0,1,0,0,0),(11,'W',9,0,1,1,0,0)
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
	AND m.Active=1

	INSERT INTO @TempMeeting
	SELECT m.MeetingID,m.MeetingNumber,m.StartDate,m.EndDate,m.Location,666,@TDLCatId
	FROM [DLWGCMDB].[dbo].[DLWGMeeting] m
	WHERE m.HostNationID IS NULL
	AND m.StartDate IS NOT NULL
	AND m.StartDate IS NOT NULL
	AND m.Active=1

	INSERT INTO @TempMeeting
	SELECT m.MeetingID,m.MeetingNumber,m.StartDate,m.EndDate,m.Location,666,@TDLCatId
	FROM [DLWGCMDB].[dbo].[DLWGMeeting] m
	WHERE m.HostNationID =8
	AND m.StartDate IS NOT NULL
	AND m.StartDate IS NOT NULL
	AND M.Active=1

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
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=0
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.AcceptedDate IS NULL
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=0
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.AcceptedDate IS NOT NULL
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R0',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=0
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	AND docRev.SubmissionMeetingID NOT IN (SELECT * FROM @badMeetings)

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R0',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=0
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')
	AND docRev.SubmissionMeetingID NOT IN (SELECT * FROM @badMeetings)

	SET IDENTITY_INSERT [cms].[dbo].[DocumentFile] ON;
	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("Id","ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber","NationId")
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
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=1
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=1
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R1',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=1
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R1',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=1
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')

	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)

	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime",
	"DLCPNumber","NationId")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber,nationId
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
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=2
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=2
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R2',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=2
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R2',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=2
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')

	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)

	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime",
	"AcceptedTime","DLCPNumber","NationId")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber,nationId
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
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=3
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=3
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R3',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=3
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R3',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=3
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')

	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)

	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime",
	"AcceptedTime","DLCPNumber","NationId")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber,nationId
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
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=4
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=4
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R4',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=4
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R4',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=4
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')

	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)

	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime",
	"AcceptedTime","DLCPNumber","NationId")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber,nationId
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
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=5
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=5
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R5',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=5
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R5',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=5
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')

	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)

	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime",
	"AcceptedTime","DLCPNumber","NationId")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber,nationId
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
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=6
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=6
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R6',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=6
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R6',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=6
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')

	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)

	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime",
	"AcceptedTime","DLCPNumber","NationId")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber,nationId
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
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=7
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=7
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R7',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=7
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R7',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=7
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')

	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)

	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime",
	"AcceptedTime","DLCPNumber","NationId")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber,nationId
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
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=8
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=8
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R8',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=8
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R8',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=8
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')

	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)

	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime",
	"AcceptedTime","DLCPNumber","NationId")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber,nationId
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
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=9
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=9
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R9',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=9
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R9',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=9
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')

	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)

	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber","NationId")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber,nationId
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
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=10
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=10
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R10',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=10
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R10',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=10
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')

	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)

	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber","NationId")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber,nationId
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
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=11
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=11
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R11',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=11
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R11',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=11
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')

	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)

	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber","NationId")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber,nationId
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
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=12
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=12
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R12',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=12
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R12',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=12
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')

	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)

	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber","NationId")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber,nationId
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
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=13
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=13
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R13',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=13
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R13',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=13
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')

	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)

	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber","NationId")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber,nationId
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
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=14
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=14
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R14',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=14
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R14',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=14
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')

	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)

	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber","NationId")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber,nationId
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
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=15
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,docRev.SubmissionMeetingID,CM.NewClassificationId,doc.Title,docRev.ElectronicDocument,docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=15
	AND docRev.ElectronicDocument!= 'null'
	AND docRev.ElectronicDocument!=''
	AND docRev.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	AND docRev.AcceptedDate IS NOT NULL

	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R15',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=15
	AND docRev.AcceptedDate IS NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')


	INSERT INTO @TempDocument
	SELECT doc.DLCPID,doc.ConfigurationItemID,2,doc.SubmissionMeeting,CM.NewClassificationId,doc.Title,doc.DLCPLongNumber+'-R15',docRev.RevisionNumber,
	fsm.NewStatusId,rm.NewReleasabilityId,docRev.SubmissionDate,@DefaultDate,doc.DLCPNumber,tnm.newNationId
	FROM [DLWGCMDB].[dbo].[DLCP] doc
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] docRev
	ON doc.DLCPID = docRev.DLCPID
	JOIN @FileStatusMatcher fsm
	ON docRev.SubmissionStatusID = fsm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON docRev.DistributionCaveatID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON docRev.SecurityClassificationID=CM.OldClassificationId
	JOIN @TempNationMatching tnm
	ON doc.SponsoringNation = tnm.oldNationId
	WHERE docRev.RevisionNumber=15
	AND docRev.AcceptedDate IS NOT NULL
	AND (docRev.ElectronicDocument = 'null' OR docRev.ElectronicDocument ='')

	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)

	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name","RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber","NationId")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber,nationId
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
		where rh.ThisDocumentId IN (select id from [cms].[dbo].[DocumentFile])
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
-- migrate Voting Periods for meetings------------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[VotingPeriod])
BEGIN
	SET @MeetingId = 7119
	DECLARE @BeginDate datetime
	DECLARE @EndDate datetime
	DECLARE @MaxMeeting int
	DECLARE @PeriodID int
	SET @MaxMeeting = (SELECT TOP 1 MeetingID FROM [DLWGCMDB].[dbo].[DLWGMeeting] ORDER BY MeetingID DESC)
	SET	@PeriodID = 1
	WHILE (@MeetingId < @MaxMeeting)
	BEGIN
		SET @BeginDate=(SELECT m.EndDate FROM [DLWGCMDB].[dbo].[DLWGMeeting] m WHERE m.MeetingID = (@MeetingId))
		SET @EndDate=(SELECT m.StartDate FROM [DLWGCMDB].[dbo].[DLWGMeeting] m WHERE m.MeetingID = @MeetingId+1)

		INSERT INTO @TempVotingPeriod ("StartDate","EndDate","MeetingId","docId","periodId","DLCPVotingPeriodID")
		SELECT vp.StartDate, vp.EndDate, (@MeetingId+1),rh.ThisDocumentId,@PeriodID,vp.DLCPVotingPeriodID
		FROM [DLWGCMDB].[dbo].[VotingPeriod] vp
		JOIN [DLWGCMDB].[dbo].[DLCPRevision] r
		ON vp.DLCPRevisionID = r.DLCPRevisionID
		join [cms].[dbo].[RevisionHistory] rh on (rh.Revision=r.RevisionNumber AND rh.OriginalDocumentId=r.DLCPID)
		WHERE vp.StartDate >= @BeginDate
		AND vp.EndDate <= @EndDate
		AND vp.DLCPVotingPeriodID IN (SELECT ov.VotingPeriodID FROM [DLWGVoting].[dbo].[OnlineVoting] ov)
		
		IF EXISTS (SELECT * FROM @TempVotingPeriod)
		BEGIN
			SET IDENTITY_INSERT [cms].[dbo].[VotingPeriod] ON
			ALTER TABLE [cms].[dbo].[VotingPeriod] NOCHECK CONSTRAINT [FK_dbo.VotingPeriod_dbo.Meeting_MeetingId]
			INSERT INTO [cms].[dbo].[VotingPeriod] ("Id","PeriodStart","PeriodEnd","MeetingId","Active","Archived")
			SELECT @PeriodID, @BeginDate,@EndDate,@MeetingId+1,0,0
			ALTER TABLE [cms].[dbo].[VotingPeriod] CHECK CONSTRAINT [FK_dbo.VotingPeriod_dbo.Meeting_MeetingId]
			SET IDENTITY_INSERT [cms].[dbo].[VotingPeriod] OFF

			INSERT INTO [cms].[dbo].[DocumentVotingLink] ("DocumentId","VotingPeriodId","VotingStarted","VotingEnded","Archived")
			SELECT tvp.docId,tvp.periodId,tvp.StartDate,tvp.EndDate,0
			FROM @TempVotingPeriod tvp
			WHERE tvp.docId IS NOT NULL

			INSERT INTO @VotingHistoryLink ("DLCPVotingPeriodID","PeriodId")
			SELECT tvp.DLCPVotingPeriodID,@PeriodID
			FROM @TempVotingPeriod tvp
		END
		
		SET @MeetingId = @MeetingId + 1
		SET @PeriodID = @PeriodID + 1
		DELETE FROM @TempVotingPeriod
	END

	INSERT INTO @TempVotingHistory ("movementId","nationId","voteDate","DocVotingId","archived")
	SELECT ov.SectionID, tnm.newNationId,ov.VoteTime, dl.Id,0
	FROM [DLWGVoting].[dbo].[OnlineVoting] ov
	JOIN @TempNationMatching tnm
	ON ov.NationID = tnm.oldNationId
	JOIN [DLWGCMDB].[dbo].[VotingPeriod] vp
	ON ov.VotingPeriodID = vp.DLCPVotingPeriodID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] r
	ON vp.DLCPRevisionID = r.DLCPRevisionID
	JOIN @VotingHistoryLink vhl 
	ON vhl.DLCPVotingPeriodID=ov.DLCPVotingID
	jOIN [cms].[dbo].[RevisionHistory] rh ON r.DLCPID = RH.OriginalDocumentId
	join [cms].[dbo].[DocumentVotingLink] dl
	on rh.ThisDocumentId=dl.documentId
	JOIN [cms].[dbo].[VotingPeriod] nvp ON dl.VotingPeriodId=nvp.Id
	WHERE rh.Revision=r.RevisionNumber  AND rh.OriginalDocumentId=r.DLCPID AND nvp.Id =vhl.PeriodId

	ALTER TABLE [cms].[dbo].[VotingHistory] NOCHECK CONSTRAINT [FK_dbo.VotingHistory_dbo.Meeting_MeetingId]
	INSERT INTO [cms].[dbo].[VotingHistory] ("DocumentVotingId","NationId","MovementId","VoteDate","Archived")
	SELECT * FROM @TempVotingHistory
	ALTER TABLE [cms].[dbo].[VotingHistory] CHECK CONSTRAINT [FK_dbo.VotingHistory_dbo.Meeting_MeetingId]
END
--------------------------------------------------------------------------------------------------------------------------
-- migrate working papers and information papers -------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[DocumentFile] WHERE DocTypeId=1)
BEGIN
	IF EXISTS (SELECT * FROM @TempDocument)
	BEGIN
		DELETE FROM @TempDocument
		DELETE FROM @IgnoreList
	END

	INSERT INTO @IgnoreList
	SELECT d.DocumentID
	FROM [DLWGCMDB].[dbo].[Document] d
	WHERE d.DocumentType != 'Working Paper'

	INSERT INTO @TempDocument ("MeetingId","classificationid","releasabilityId","nationId","Name","title","subDate","DocTypeId","statusid","configItemId","revNumber","approvedDate")
	SELECT d.MeetingID, cm.NewClassificationId,rm.NewReleasabilityId,nm.newNationId,SUBSTRING(d.[Filename],CHARINDEX('(\',d.[Filename]),400),
	d.DocumentTitle,d.DateCreated,1,fm.NewStatusId,0,0,@DefaultDate
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassificationID = cm.OldClassificationId
	JOIN @ReleasabilityMatcher rm
	ON d.ReleasabilityID = rm.OldReleasabilityId
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	WHERE d.DocumentType = 'Working Paper'
	AND d.Active=1
	AND d.ReleasabilityID IS NOT NULL
	AND d.SecurityClassificationID IS NOT NULL

	INSERT INTO @TempDocument ("MeetingId","classificationid","releasabilityId","nationId","Name","title","subDate","DocTypeId","statusid","configItemId","revNumber","approvedDate")
	SELECT d.MeetingID, 1,1,nm.newNationId,SUBSTRING(d.[Filename],CHARINDEX('(\',d.[Filename]),400),
	d.DocumentTitle,d.DateCreated,1,fm.NewStatusId,0,0,@DefaultDate
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	WHERE d.DocumentType = 'Working Paper'
	AND d.Active=1
	AND d.ReleasabilityID IS NULL
	AND d.SecurityClassificationID IS NULL

	DELETE FROM @TempDocument WHERE MeetingId IN (SELECT * FROM @badMeetings)

	ALTER TABLE [cms].[dbo].[DocumentFile] NOCHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]
	INSERT INTO [cms].[dbo].[DocumentFile] ("ConfigItemId","DocTypeId","MeetingId","ClassificationId","Title","Name",
	"RevisionNumber","Status","ReleasabilityId","UploadedTime","AcceptedTime","DLCPNumber","NationId")
	SELECT configItemId,DocTypeId,MeetingId,classificationid,title,Name,revNumber,statusid,releasabilityId,subDate,approvedDate,DlcpNumber,nationId
	FROM @TempDocument
	ALTER TABLE [cms].[dbo].[DocumentFile] CHECK CONSTRAINT [FK_dbo.DocumentFile_dbo.Classification_ClassificationId]

END
--------------------------------------------------------------------------------------------------------------------------
--update doc file types---------------------------------------------------------------------------------------------------
UPDATE [cms].[dbo].[DocumentFile] SET CurrentFileTypeId =2 WHERE Name LIKE '%.pdf'
UPDATE [cms].[dbo].[DocumentFile] SET Name=CONCAT(Name,'x') WHERE Name LIKE '%.doc'
UPDATE [cms].[dbo].[DocumentFile] SET CurrentFileTypeId =1 WHERE Name LIKE '%.docx'

--------------------------------------------------------------------------------------------------------------------------