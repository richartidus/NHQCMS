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

	SET IDENTITY_INSERT [cms].[dbo].[DocumentOwner] ON;

	INSERT INTO [cms].[dbo].[DocumentOwner] ("Id", "Name", "Abbreviation","Archived") VALUES
	(2, N'Albania', N'ALB',0),
	(3, N'Belgium', N'BEL',0),
	(4, N'Bulgaria', N'BGR',0),
	(5, N'Canada', N'CAN',0),
	(6, N'Czech Republic', N'CZE',0),
	(7, N'Denmark', N'DNK',0),
	(8, N'Estonia', N'EST',0),
	(9, N'France', N'FRA',0),
	(10, N'Germany', N'DEU',0),
	(11, N'Greece', N'GRC',0),
	(12, N'Croatia', N'HRV',0),
	(13, N'Hungary', N'HUN',0),
	(14, N'Iceland', N'ISL',0),
	(15, N'Italy', N'ITA',0),
	(16, N'Latvia', N'LVA',0),
	(17, N'Lithuania', N'LTU',0),
	(18, N'Luxembourg', N'LUX',0),
	(19, N'Netherlands', N'NLD',0),
	(20, N'Norway', N'NOR',0),
	(21, N'Poland', N'POL',0),
	(22, N'Portugal', N'PRT',0),
	(23, N'Romania', N'ROU',0),
	(24, N'Slovakia', N'SVK',0),
	(25, N'Slovenia', N'SVN',0),
	(26, N'Spain', N'ESP',0),
	(27, N'Turkey', N'TUR',0),
	(28, N'United Kingdom', N'GBR',0),
	(29, N'United States', N'USA',0),
	(30, N'Australia', N'AUS',0),
	(31, N'Ireland', N'IRL',0),
	(32, N'Armenia', N'ARM',0),
	(33, N'Austria', N'AUT',0),
	(34, N'Azerbaijan', N'AZE',0),
	(38, N'Belarus', N'BLR',0),
	(40, N'the former Yugoslav Republic of Macedonia', N'FYR',0),
	(41, N'Finland', N'FIN',0),
	(43, N'Georgia', N'GEO',0),
	(44, N'Kazakhstan', N'KAZ',0),
	(45, N'Kyrgizstan', N'KGZ',0),
	(46, N'Malta', N'MLT',0),
	(47, N'Moldova', N'MDA',0),
	(49, N'Montenegro', N'MNE',0),
	(50, N'Serbia', N'SRB',0),
	(51, N'Sweden', N'SWE',0),
	(53, N'Switzerland', N'CHE',0),
	(54, N'Tajikistan', N'TJK',0),
	(57, N'Turkmenistan', N'TKM',0),
	(58, N'Ukraine', N'UKR',0),
	(60, N'Uzbekistan', N'UZB',0),
	(62, N'Algeria', N'DZA',0),
	(63, N'Egypt', N'EGY',0),
	(66, N'Israel', N'ISR',0),
	(67, N'Jordan', N'JOR',0),
	(69, N'Mauritania', N'MRT',0),
	(72, N'Morocco', N'MAR',0),
	(74, N'Tunesia', N'TUN',0),
	(76, N'Bahrain', N'BHR',0),
	(77, N'Kuwait', N'KWT',0),
	(82, N'Qatar', N'OAT',0),
	(83, N'United Arab Emirates', N'ARE',0),
	(84, N'Afghanistan', N'AFG',0),
	(85, N'Japan', N'JPN',0),
	(86, N'New Zealand', N'NZL',0),
	(87, N'South Korea', N'KOR',0),
	(90, N'Irak', N'IRQ',0),
	(91, N'Pakistan', N'PAK',0),
	(94, N'Mongolia', N'MNG',0),
	(95, N'South Africa', N'ZAF',0),
	(96, N'Tonga', N'TON',0),
	(97, N'El Salvadore', N'SLV',0),
	(98, N'India', N'IND',0),
	(99, N'Brazil', N'BRA',0),
	(101, N'Taiwan', N'TWN',0),
	(104, N'Singapore', N'SGP',0),
	(105, N'China', N'CHN',0),
	(106, N'Bosnia Herzigovina', N'BIH',0),
	(107,N'Allied Command Operations',N'ACO',0),
	(108,N'Allied Command Transformation',N'ACT',0),
	(300, N'C3S Support Staff', N'C3S',0),
	(301, N'MC3 Support Staff', N'MCS',0),
	(302, N'NIMA Support  Staff', N'NIS',0),
	(303, N'Arcitecture CaT', N'ARS',0),
	(304, N'Interop Profiles CaT', N'IPS',0),
	(306, N'NPMA-NPAG Support Staff', N'NPS',0),
	(307, N'CaP/1 CIS Support Staff', N'CIS',0),
	(308, N'Data Link Support Staff', N'DLS',0),
	(309, N'ITS Support Staff', N'ITS',0),
	(310, N'NMS Support Staff', N'NMS',0),
	(311, N'XML Support Staff ', N'XMS',0),
	(312, N'ALTBMD Support Staff', N'ALS',0),
	(313, N'Link 22 TWS Support Staff', N'TWS',0),
	(315, N'LOS Comms CaT Support Staff', N'LCS',0),
	(316, N'NACPWS Support Staff', N'NAS',0),
	(317, N'BLOS Comms Support Staff', N'BCS',0),
	(318, N'MTF CaT Support Staff', N'MTS',0),
	(319, N'SATCOM CaT Support Staff', N'SCS',0),
	(320, N'Network and Security Support Staff', N'NSS',0),
	(321, N'IIS CaT Support Staff', N'IIS',0),
	(322, N'NSG Support Staff', N'SGS',0),
	(323, N'CaP/2 Nav/Ident Support Staff', N'C2S',0),
	(324, N'FFT CaT Support Staff', N'FFS',0),
	(325, N'BCID CaT Support Staff', N'BIS',0),
	(326, N'IFF CaT Support Staff', N'IFS',0),
	(327, N'NAVWAR CaT Support Staff', N'NWS',0),
	(328, N'WECDIS CaT Support Staff', N'WES',0),
	(329, N'CaP/3 Civ/Mil Spectrum', N'CSS',0),
	(330, N'SpA CaT Support Staff', N'SAS',0),
	(331, N'WRC15 CaT Support Staff', N'WRS',0),
	(332, N'ISTCCT Support Staff', N'ICS',0),
	(333, N'UHF REORG  CaT Support Staff', N'URS',0),
	(334, N'CaP/4 IA & Cyber Defense Support Staff', N'C4S',0),
	(335, N'IA CD Workshops Support Staff', N'IAS',0),
	(336, N'Crypto CaT Support Staff', N'CYS',0),
	(337, N'Common Criteria CaT Support Staff', N'CCS',0),
	(338, N'Cyber Defence CaT Support Staff', N'CDS',0);
	SET IDENTITY_INSERT [cms].[dbo].[DocumentOwner] OFF;

	INSERT INTO [cms].[dbo].[SupportStaff]("Id") VALUES
	(300),
	(301),
	(302),
	(303),
	(304),
	(306),
	(307),
	(308),
	(310),
	(311),
	(312),
	(313),
	(315),
	(316),
	(317),
	(318),
	(319),
	(320),
	(321),
	(322),
	(323),
	(324),
	(325),
	(326),
	(327),
	(328),
	(329),
	(330),
	(331),
	(332),
	(333),
	(334),
	(335),
	(336),
	(337),
	(338);

	SET IDENTITY_INSERT [cms].[dbo].[Group] ON;
	INSERT INTO [cms].[dbo].[Group] ("Id", "Name", "ParentId","DocumentPrefix","GroupType","Archived", "SupportStaffId") VALUES
	(3, 'TDL CaT', 11,'TDL',3, 0, 308),
	(4, 'C3 Board', NULL,'AC/322',1, 0, 300),
	(5, 'MC3 CaT', 4,'MC3',3, 0, 301),
	(6, 'NIMA', 4,'NIMA',0, 0, 302),
	(7, 'Architecture CaT', 4,'Architecture',3, 0, 303),
	(8, 'Interop Profiles CaT', 4,'Interop Profiles',3, 0, 304),
	(10, 'NPMA-NPAG', 4,'NPMA-NPAG',0, 0, 306),
	(11, 'CaP/1 CIS', 4,'AC/322(CP1)',2, 0, 307),
	(13, 'TDL CaT NMS', 3,'TDL NMS',3, 0, 310),
	(14, 'TDL CaT XMLS', 3,'TDL XMLS',3, 0, 311),
	(15, 'ALTBMD Workshop',3, 'TDL ALTBMDWS',3, 0, 312),
	(16, 'Link 22 Transition Workshop', 3,'TDL L22TWS',3, 0, 313),
	(18, 'LOS Comms CaT', 11,'LOS Comms',3, 0, 315),
	(19, 'NACPWS', 18,'NACPWS',3, 0, 316),
	(20, 'BLOS Comms', 18,'BLOS Comms',3, 0, 317),
	(21, 'MTF CaT', 11,'MTF',3, 0, 318),
	(22, 'SATCOM CaT', 11,'SATCOM',3, 0, 319),
	(23, 'Network AND Security', 11,'Network AND Security',3, 0, 320),
	(24, 'IIS CaT', 11,'IIS',3, 0, 321),
	(25, 'NSG', 24,'NSG',3, 0, 322),
	(26, 'CaP/2 Nav/Ident', 4,'AC/322(CP2)',2, 0, 323),
	(27, 'FFT CaT', 26,'FFT',3, 0, 324),
	(28, 'BCID CaT', 26,'BCID',3, 0, 325),
	(29, 'IFF CaT', 26,'IFF',3, 0, 326),
	(30, 'NAVWAR CaT',26, 'NAVWAR',3, 0, 327),
	(32, 'CaP/3 Civ/Mil Spectrum', 4,'AC/322(CP3)',2, 0, 329),
	(33, 'SpA CaT',32,'SpA',3, 0, 330),
	(34, 'WRC15 CaT', 32,'WRC15',3, 0, 331),
	(35, 'ISTCCT', 32,'ISTCCT',3, 0, 332),
	(36, 'UHF REORG CaT', 32,'UHF REORG',3, 0, 333),
	(37, 'CaP/4 IA & Cyber Defence', 4,'AC/322(CP4)',2, 0, 334),
	(38, 'IA CD Workshops', NULL,NULL,3, 0, 335),
	(39, 'Crypto CaT', 37,'Crypto',3, 0, 336),
	(40, 'Common Criteria CaT',37,'Common Criteria',3, 0, 337),
	(41, 'Cyber Defence CaT', 37,'Cyber Defence',3, 0, 338),
	(42, 'Interop Assessment', NULL,NULL,3, 0, NULL),
	(43, 'C3B CFI', 37,'C3B CFI',3, 0, NULL),
	(44, 'NCPAC Workshop', 37,'NCPACWS',3, 0, NULL),
	(45, 'SC (CISS)', 37,'SC (CISS)',3, 0, NULL),
	(47, 'Meta Data Harmonisation', 37,'Meta Data Harmonisation',3, 0, NULL),
	(48, 'WECDIS CaT', 37,'WECDIS',3, 0, 328),
	(0,'DUMMY',0,'DUMMY',1, 1, NULL);
	SET IDENTITY_INSERT [cms].[dbo].[Group] OFF;



INSERT INTO [cms].[dbo].[NatoBody]("Id") VALUES
(107),
(108);



INSERT INTO [cms].[dbo].[Nation] ("Id","ShortAbbreviation","CommunityId") VALUES
	(2, N'AL', 1),
	(3, N'BE', 1),
	(4, N'BG', 1),
	(5, N'CA', 1),
	(6, N'CZ', 1),
	(7, N'DA', 1),
	(8, N'EN', 1),
	(9, N'FR', 1),
	(10,N'GE', 1),
	(11,N'GR', 1),
	(12,N'HR', 1),
	(13,N'HU', 1),
	(14,N'IC', 1),
	(15,N'IT', 1),
	(16,N'LG', 1),
	(17,N'LH', 1),
	(18,N'LU', 1),
	(19,N'NL', 1),
	(20,N'NO', 1),
	(21,N'PL', 1),
	(22,N'PO', 1),
	(23,N'RO', 1),
	(24,N'LO', 1),
	(25,N'SI', 1),
	(26,N'SP', 1),
	(27,N'TU', 1),
	(28,N'UK', 1),
	(29,N'US', 1),
	(30,N'AS', 5),
	(31,N'EI', 4),
	(32,N'AM', 4),
	(33,N'AU', 4),
	(34,N'AJ', 4),
	(38,N'BY', 4),
	(40,N'FY', 4),
	(41,N'FI', 4),
	(43,N'GO', 4),
	(44,N'KZ', 4),
	(45,N'KG', 4),
	(46,N'MT', 4),
	(47,N'MD', 4),
	(49,N'ME', 4),
	(50,N'RS', 4),
	(51,N'SW', 4),
	(53,N'SZ', 4),
	(54,N'TI', 4),
	(57,N'TX', 4),
	(58,N'UP', 4),
	(60,N'UZ', 4),
	(62,N'AG', 6),
	(63,N'EG', 6),
	(66,N'IS', 6),
	(67,N'JO', 6),
	(69,N'MR', 6),
	(72,N'MO', 6),
	(74,N'TS', 6),
	(76,N'BA', 8),
	(77,N'KU', 8),
	(82,N'QA', 8),
	(83,N'TC', 8),
	(84,N'AF', 5),
	(85,N'JA', 5),
	(86,N'NZ', 5),
	(87,N'KS', 5),
	(90,N'IZ', 5),
	(91,N'PK', 5),
	(94,N'MG', 5),
	(95,N'SF', 7),
	(96,N'TN', 7),
	(97,N'ES', 7),
	(98,N'IN', 7),
	(99,N'BR', 7),
	(101,N'TW', 7),
	(104,N'SN', 7),
	(105,N'CH', 7),
	(106,N'BK', 4);

INSERT INTO [cms].[dbo].[NatoAgency]("Name","SeniorNatoBodyId","Archived") VALUES
  ('NATO HQ',107,0),
  ('International Staff', 107,0),
  ('International Military Staff',107,0),
  ('NHQC3 Staff',107,0),
  ('HQ JFC Brunssum',107,0),
  ('HQ JFC Naples',107,0),
  ('HQ Allied Air Command',107,0),
  ('HQ Allied Land Command',107,0),
  ('HQ Allied Maritime Command',107,0),
  ('NATO Military Liasion Office Belgrade',107,0),
  ('NATO HQ Sarajevo',107,0),
  ('NATO HQ Skopje',107,0),
  ('HQ ARRC',107,0),
  ('HQ Euro Corps',107,0),
  ('MN Corps Northeast',107,0),
  ('HQ RD ITA Corps',107,0),
  ('HQ RD TUR Corps',107,0),
  ('HQ RD DEU Corps',107,0),
  ('HQ RD ESP Corps',107,0),
  ('HQ RD FRA Corps',107,0),
  ('HQ RD GRC Corps',107,0),
  ('NAEW&C FC',107,0),
  ('E-3A Component',107,0),
  ('STRIKFORNATO',107,0),
  ('HQ SACT',107,0),
  ('Joint Warfare Centre',107,0),
  ('NATO Joint Force Training Centre',107,0),
  ('NATO Maritime Interdiction Operational Training Center',107,0),
  ('NATO School Oberammergau',107,0),
  ('Joint Analysis and Lessons learned Centre',107,0),
  ('NATO Support Agency',107,0),
  ('NATO Standardisation Office',107,0),
  ('NATO Communications and Information Agency',107,0);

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

	SET IDENTITY_INSERT [cms].[dbo].[FileTypes] ON

	INSERT INTO [cms].[dbo].[FileTypes] ("Id","FileExtension", "TemplateExtension", "TypeName") VALUES
	(1,'.docx','.dotx','WordDoc'),
	(2,'.pdf','.pdf','PDF'),
	(3,'.doc','.doc','OldDoc');

	SET IDENTITY_INSERT [cms].[dbo].[FileTypes] OFF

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
DECLARE @FileStatusMatcher TABLE (OldStatusId int,NewStatusId int,name nvarchar(50))
DECLARE @ReleasabilityMatcher TABLE (OldReleasabilityId int,NewReleasabilityId int,name nvarchar(50))
DECLARE @ClassificationMatcher TABLE (OldClassificationId int, NewClassificationId int)
DECLARE @tempFile TABLE (name nvarchar(max),subDate datetime, approvedDate datetime, statusid int,fileTypeId int,docId int)
DECLARE @tempRevision TABLE (classificationId int, meetingId int, title nvarchar(max), releasability int,fileId int,revision int,docId int)
DECLARE @tempChangeProposalDocument TABLE (configItemId int, number int,docId int,originator int, doctypeId int)
DECLARE @TempMovementHistory TABLE (SectionId int,MovementDate datetime,CPId int,MeetingId int)
DECLARE @tempMultiLink TABLE (changePropId int,MlNumber int)
DECLARE @IgnoreList TABLE (Id int)
DECLARE @badMeetings TABLE (id int)
DECLARE @TempCommentSheetDocument TABLE (changeProposalNumber int,id int,Linkable bit,originator int,doctypeId int)
DECLARE @TempVotingPeriod TABLE (StartDate datetime, EndDate datetime,MeetingId int,docId int,periodId int,DLCPVotingPeriodID int)
DECLARE @TempVotingHistory TABLE (DocVotingId int,nationId int, movementId int,voteDate datetime,archived bit)
DECLARE @VotingHistoryLink TABLE (DLCPVotingPeriodID int,PeriodId int)
DECLARE @TempDocument TABLE (docId int,doctypeId int,originator int)
DECLARE @MeetingId int
DECLARE @TDLCatId int
DECLARE @DefaultDate datetime
SET @DefaultDate = '1901-01-01 00:00:00.000'
SET @TDLCatId = (SELECT Id FROM [cms].[dbo].[Group] WHERE Name='TDL CaT')
--------------------------------------------------------------------------------------------------------------------------

----- populate the nation matching table ---------------------------------------------------------------------------------
INSERT INTO @TempNationMatching(newNationId,oldNationId)
SELECT NewNation.Id,OldNation.NationID
FROM [DLWGCMDB].DBO.Nation OldNation
INNER JOIN [cms].dbo.DocumentOwner NewNation
ON OldNation.[3Character] COLLATE DATABASE_DEFAULT = NewNation.Abbreviation COLLATE DATABASE_DEFAULT

INSERT INTO @TempNationMatching(newNationId,oldNationId)
VALUES (107,23),(108,22)
--------------------------------------------------------------------------------------------------------------------------

----- populate the file status matcher------------------------------------------------------------------------------------
INSERT INTO @FileStatusMatcher (OldStatusId,NewStatusId,name)
VALUES (1,1,'Draft'),(4,2,'Accepted'),(6,3,'Withdrawn'),(3,4,'ClarificationRequested'),(2,5,'Submitted'),(5,2,'Accepted')
--------------------------------------------------------------------------------------------------------------------------

----- populate the releasability matcher ---------------------------------------------------------------------------------
INSERT INTO @ReleasabilityMatcher (OldReleasabilityId,NewReleasabilityId,name)
VALUES (13,4,'Australia'),(7,4,'Australia'),(9,4,'Australia'),(10,1,'EAPC AND Australia'),(12,3,'PfP'),(11,2,'EAPC'),(1,5,'DEFAULT'),
(3,5,'DEFAULT'),(5,5,'DEFAULT'),(6,5,'DEFAULT'),(8,5,'DEFAULT'),(-1,5,'DEFAULT'),(null,5,'DEFAULT')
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

	SET IDENTITY_INSERT [cms].[dbo].[ConfigurationItem] ON;
	INSERT INTO [cms].[dbo].ConfigurationItem ("Id","Name","Abbreviation","Active","CiOrder","Dormant","CustodianId","GroupId")
	SELECT c.Id,c.Name,c.Abbreviation,c.active,c.CiOrder,c.dormant,c.custodian,c.groupId
	FROM @TempConfigurationItem c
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
	SELECT m.MeetingID,m.MeetingNumber,m.StartDate,m.EndDate,m.Location,308,@TDLCatId
	FROM [DLWGCMDB].[dbo].[DLWGMeeting] m
	WHERE m.HostNationID IS NULL
	AND m.StartDate IS NOT NULL
	AND m.StartDate IS NOT NULL
	AND m.Active=1

	INSERT INTO @TempMeeting
	SELECT m.MeetingID,m.MeetingNumber,m.StartDate,m.EndDate,m.Location,308,@TDLCatId
	FROM [DLWGCMDB].[dbo].[DLWGMeeting] m
	WHERE m.HostNationID =8
	AND m.StartDate IS NOT NULL
	AND m.StartDate IS NOT NULL
	AND M.Active=1

	INSERT INTO @TempMeeting
	SELECT m.MeetingID,m.MeetingNumber,@DefaultDate,@DefaultDate,'',308,@TDLCatId
	FROM [DLWGCMDB].[dbo].[DLWGMeeting] m
	WHERE m.HostNationID IS NULL
	AND m.StartDate IS NULL
	AND m.StartDate IS NULL
	AND m.Active=1

	SET IDENTITY_INSERT [cms].[dbo].[Meeting] ON;
	INSERT INTO [cms].[dbo].[Meeting] ("Id","Number","Start","End","Location","HostId","GroupId")
	SELECT * FROM @TempMeeting
	SET IDENTITY_INSERT [cms].[dbo].[Meeting] OFF;
END
--------------------------------------------------------------------------------------------------------------------------
INSERT INTO @badMeetings
SELECT MeetingID FROM [DLWGCMDB].[dbo].[DLWGMeeting]
WHERE MeetingID NOT IN (SELECT Id FROM [cms].[dbo].[Meeting])
INSERT INTO @badMeetings VALUES (-1)
--------------------------------------------------------------------------------------------------------------------------
-- collect DLCP data and pass to DB ----------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[ChangeProposal])
BEGIN
	INSERT INTO @tempChangeProposalDocument (configItemId,number,originator,doctypeId,docId)
	SELECT cp.ConfigurationItemID,cp.DLCPNumber,cp.SponsoringNation,2,cp.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] cp
	join @ClassificationMatcher cm
	on cp.SecurityClassification=cm.OldClassificationId
	WHERE CP.ConfigurationItemID != -1
	and cp.Active=1
	AND cp.SponsoringNation NOT IN (22,23)
	AND CP.DLCPID NOT IN (69069,69079,69081,69082,69086,69093,69106,69144,69164,69165,69166,69190,69217,69245,69246,69261,69369)

	SET IDENTITY_INSERT [cms].[dbo].[Document] ON
	INSERT INTO [cms].[dbo].[Document] (Id,DocTypeId,OriginatorId,Archived)
	SELECT cpd.docId,cpd.doctypeId,tn.newNationId,0
	FROM @tempChangeProposalDocument cpd
	JOIN @TempNationMatching tn
	ON cpd.originator = tn.oldNationId
	SET IDENTITY_INSERT [cms].[dbo].[Document] OFF

	ALTER TABLE [cms].[dbo].[ChangeProposal] NOCHECK CONSTRAINT [FK_dbo.ChangeProposal_dbo.Document_Id]
	ALTER TABLE [cms].[dbo].[ChangeProposal] NOCHECK CONSTRAINT [FK_dbo.ChangeProposal_dbo.ConfigurationItem_ConfigItemId]

	INSERT INTO [cms].[dbo].[ChangeProposal] (Id,ConfigItemId,ChangeProposalNumber)
	SELECT cpd.docId,cpd.configItemId,cpd.number
	FROM @tempChangeProposalDocument cpd

	ALTER TABLE [cms].[dbo].[ChangeProposal] CHECK CONSTRAINT [FK_dbo.ChangeProposal_dbo.Document_Id]
	ALTER TABLE [cms].[dbo].[ChangeProposal] CHECK CONSTRAINT [FK_dbo.ChangeProposal_dbo.ConfigurationItem_ConfigItemId]
END
--------------------------------------------------------------------------------------------------------------------------
-- collect revision and file data on DLCP's and migrate-------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[FileRevision])
BEGIN
INSERT INTO @IgnoreList
	SELECT d.DLCPRevisionID
	FROM [DLWGCMDB].[dbo].[DLCPRevision] d
	WHERE RevisionNumber=0
	AND  (d.ElectronicDocument LIKE '%R3%'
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

	insert into @IgnoreList values (79562),(80703),(81702),(81781),(81998),(82413),(82636),(82637),(82683),(82744),(83048),(83060),(83064),(83044),(82686),(82742),(82863),(82867),(82875),(82498),
	(82593),(82799),(82831)

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=0
	AND DR.ElectronicDocument NOT LIKE '%.PDF'
	AND DR.ElectronicDocument NOT LIKE '%.doc'
	AND DR.Active=1
	AND dr.ElectronicDocument NOT LIKE 'null'
	AND dr.ElectronicDocument NOT LIKE ''
	AND DR.ElectronicDocument IS NOT NULL
	AND dr.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),2,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=0
	AND DR.ElectronicDocument LIKE '%.PDF'
	AND DR.Active=1
	AND dr.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),3,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=0
	AND DR.ElectronicDocument LIKE '%.doc'
	AND DR.Active=1
	AND dr.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	ORDER BY D.DLCPID
	

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT CONCAT(d.DLCPLongNumber COLLATE DATABASE_DEFAULT,'-R',dr.RevisionNumber),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=0
	AND (DR.ElectronicDocument IS NULL OR dr.ElectronicDocument LIKE '')
	AND DR.Active=1
	AND dr.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	ORDER BY D.DLCPID

	update @tempFile set approvedDate=@DefaultDate where approvedDate is null

	ALTER TABLE [cms].[dbo].[FileBase] NOCHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO [cms].[dbo].[FileBase] ("Name","Status","CurrentFileTypeId","UploadedDate","AcceptedDate","AuthorId","Archived")
	SELECT tf.name,tf.statusid,tf.fileTypeId,tf.subDate,tf.approvedDate,0,0
	FROM @tempFile tf

	ALTER TABLE [cms].[dbo].[FileBase] CHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,rm.NewReleasabilityId,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	JOIN @ReleasabilityMatcher rm
	ON dr.DistributionCaveatID = rm.OldReleasabilityId
	where dr.RevisionNumber=0
	and dr.Active=1

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,5,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	where dr.RevisionNumber=0
	and dr.Active=1
	and dr.DistributionCaveatID is null

	INSERT INTO [cms].[dbo].[FileRevision] ("Id","Title","ClassificationId","MeetingId","ReleasabilityId","RevisionNumber","DocumentId")
	SELECT tr.fileId,tr.title,tr.classificationId,tr.meetingId,tr.releasability,tr.revision,tr.docId
	FROM @tempRevision tr
--------------------------------------------------------------------------------------------------------------------------
	DELETE FROM @tempFile
	DELETE FROM @tempRevision

	INSERT INTO @IgnoreList VALUES (80703),(81702),(81781),(81998),(82413),(82683),(82744),(82686),(82742),(82498)
	INSERT INTO @IgnoreList
	SELECT d.DLCPRevisionID
	FROM [DLWGCMDB].[dbo].[DLCPRevision] d
	WHERE RevisionNumber=3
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

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=1
	AND DR.ElectronicDocument NOT LIKE '%.PDF'
	AND DR.ElectronicDocument NOT LIKE '%.doc'
	AND DR.Active=1
	AND dr.ElectronicDocument NOT LIKE 'null'
	AND DR.ElectronicDocument IS NOT NULL
	AND DR.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),2,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=1
	AND DR.ElectronicDocument LIKE '%.PDF'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),3,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=1
	AND DR.ElectronicDocument LIKE '%.doc'
	AND DR.Active=1
	AND dr.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT CONCAT(d.DLCPLongNumber COLLATE DATABASE_DEFAULT,'-R',dr.RevisionNumber),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=1
	AND (DR.ElectronicDocument IS NULL OR dr.ElectronicDocument LIKE '')
	AND DR.Active=1
	ORDER BY D.DLCPID

	update @tempFile set approvedDate=@DefaultDate where approvedDate is null

	ALTER TABLE [cms].[dbo].[FileBase] NOCHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO [cms].[dbo].[FileBase] ("Name","Status","CurrentFileTypeId","UploadedDate","AcceptedDate","AuthorId","Archived")
	SELECT tf.name,tf.statusid,tf.fileTypeId,tf.subDate,tf.approvedDate,0,0
	FROM @tempFile tf

	ALTER TABLE [cms].[dbo].[FileBase] CHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,rm.NewReleasabilityId,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	JOIN @ReleasabilityMatcher rm
	ON dr.DistributionCaveatID = rm.OldReleasabilityId
	where dr.RevisionNumber=1
	and dr.Active=1

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,5,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	where dr.RevisionNumber=1
	and dr.Active=1
	and dr.DistributionCaveatID is null

	INSERT INTO [cms].[dbo].[FileRevision] ("Id","Title","ClassificationId","MeetingId","ReleasabilityId","RevisionNumber","DocumentId")
	SELECT tr.fileId,tr.title,tr.classificationId,tr.meetingId,tr.releasability,tr.revision,tr.docId
	FROM @tempRevision tr
--------------------------------------------------------------------------------------------------------------------------
DELETE FROM @tempFile
DELETE FROM @tempRevision
DELETE FROM @IgnoreList
	
	INSERT INTO @IgnoreList VALUES (82047),(80703),(81702),(81781),(81998),(82413),(82683),(82744),(82686),(82742)
	INSERT INTO @IgnoreList
	SELECT d.DLCPRevisionID
	FROM [DLWGCMDB].[dbo].[DLCPRevision] d
	WHERE RevisionNumber=3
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

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=2
	AND DR.ElectronicDocument NOT LIKE '%.PDF'
	AND DR.ElectronicDocument NOT LIKE '%.doc'
	AND DR.Active=1
	AND dr.ElectronicDocument NOT LIKE 'null'
	AND DR.ElectronicDocument IS NOT NULL
	AND dr.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),2,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=2
	AND DR.ElectronicDocument LIKE '%.PDF'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),3,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=2
	AND DR.ElectronicDocument LIKE '%.doc'
	AND DR.Active=1
	AND DR.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT CONCAT(d.DLCPLongNumber COLLATE DATABASE_DEFAULT,'-R',dr.RevisionNumber),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=2
	AND (DR.ElectronicDocument IS NULL OR dr.ElectronicDocument LIKE '')
	AND DR.Active=1
	ORDER BY D.DLCPID

	update @tempFile set approvedDate=@DefaultDate where approvedDate is null

	ALTER TABLE [cms].[dbo].[FileBase] NOCHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO [cms].[dbo].[FileBase] ("Name","Status","CurrentFileTypeId","UploadedDate","AcceptedDate","AuthorId","Archived")
	SELECT tf.name,tf.statusid,tf.fileTypeId,tf.subDate,tf.approvedDate,0,0
	FROM @tempFile tf

	ALTER TABLE [cms].[dbo].[FileBase] CHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,rm.NewReleasabilityId,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	JOIN @ReleasabilityMatcher rm
	ON dr.DistributionCaveatID = rm.OldReleasabilityId
	where dr.RevisionNumber=2
	and dr.Active=1

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,5,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	where dr.RevisionNumber=2
	and dr.Active=1
	and dr.DistributionCaveatID is null

	INSERT INTO [cms].[dbo].[FileRevision] ("Id","Title","ClassificationId","MeetingId","ReleasabilityId","RevisionNumber","DocumentId")
	SELECT tr.fileId,tr.title,tr.classificationId,tr.meetingId,tr.releasability,tr.revision,tr.docId
	FROM @tempRevision tr
	--------------------------------------------------------------------------------------------------------------------------
	DELETE FROM @tempFile
	DELETE FROM @tempRevision
	DELETE FROM @IgnoreList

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

	INSERT INTO @IgnoreList VALUES (80703),(81702),(81781),(81998),(82413),(82047)

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=3
	AND DR.ElectronicDocument NOT LIKE '%.PDF'
	AND DR.ElectronicDocument NOT LIKE '%.doc'
	AND DR.Active=1
	AND dr.ElectronicDocument NOT LIKE 'null'
	AND DR.ElectronicDocument IS NOT NULL
	AND dr.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),2,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=3
	AND DR.ElectronicDocument LIKE '%.PDF'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),3,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=3
	AND DR.ElectronicDocument LIKE '%.doc'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT CONCAT(d.DLCPLongNumber COLLATE DATABASE_DEFAULT,'-R',dr.RevisionNumber),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=3
	AND (DR.ElectronicDocument IS NULL OR dr.ElectronicDocument LIKE '')
	AND DR.Active=1
	ORDER BY D.DLCPID

	update @tempFile set approvedDate=@DefaultDate where approvedDate is null

	ALTER TABLE [cms].[dbo].[FileBase] NOCHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO [cms].[dbo].[FileBase] ("Name","Status","CurrentFileTypeId","UploadedDate","AcceptedDate","AuthorId","Archived")
	SELECT tf.name,tf.statusid,tf.fileTypeId,tf.subDate,tf.approvedDate,0,0
	FROM @tempFile tf

	ALTER TABLE [cms].[dbo].[FileBase] CHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,rm.NewReleasabilityId,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	JOIN @ReleasabilityMatcher rm
	ON dr.DistributionCaveatID = rm.OldReleasabilityId
	where dr.RevisionNumber=3
	and dr.Active=1

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,5,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	where dr.RevisionNumber=3
	and dr.Active=1
	and dr.DistributionCaveatID is null
	AND DR.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)

	INSERT INTO [cms].[dbo].[FileRevision] ("Id","Title","ClassificationId","MeetingId","ReleasabilityId","RevisionNumber","DocumentId")
	SELECT tr.fileId,tr.title,tr.classificationId,tr.meetingId,tr.releasability,tr.revision,tr.docId
	FROM @tempRevision tr
--------------------------------------------------------------------------------------------------------------------------
DELETE FROM @tempFile
DELETE FROM @tempRevision
DELETE FROM @IgnoreList
	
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
	INSERT INTO @IgnoreList VALUES (80703),(81702),(81781),(81998),(82413)

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=4
	AND DR.ElectronicDocument NOT LIKE '%.PDF'
	AND DR.ElectronicDocument NOT LIKE '%.doc'
	AND DR.Active=1
	AND dr.ElectronicDocument NOT LIKE 'null'
	AND DR.ElectronicDocument IS NOT NULL
	AND dr.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),2,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=4
	AND DR.ElectronicDocument LIKE '%.PDF'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),3,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=4
	AND DR.ElectronicDocument LIKE '%.doc'
	AND DR.Active=1
	AND dr.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT CONCAT(d.DLCPLongNumber COLLATE DATABASE_DEFAULT,'-R',dr.RevisionNumber),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=4
	AND (DR.ElectronicDocument IS NULL OR dr.ElectronicDocument LIKE '')
	AND DR.Active=1
	ORDER BY D.DLCPID

	update @tempFile set approvedDate=@DefaultDate where approvedDate is null

	ALTER TABLE [cms].[dbo].[FileBase] NOCHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO [cms].[dbo].[FileBase] ("Name","Status","CurrentFileTypeId","UploadedDate","AcceptedDate","AuthorId","Archived")
	SELECT tf.name,tf.statusid,tf.fileTypeId,tf.subDate,tf.approvedDate,0,0
	FROM @tempFile tf

	ALTER TABLE [cms].[dbo].[FileBase] CHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,rm.NewReleasabilityId,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	JOIN @ReleasabilityMatcher rm
	ON dr.DistributionCaveatID = rm.OldReleasabilityId
	where dr.RevisionNumber=4
	and dr.Active=1

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,5,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	where dr.RevisionNumber=4
	and dr.Active=1
	and dr.DistributionCaveatID is null

	INSERT INTO [cms].[dbo].[FileRevision] ("Id","Title","ClassificationId","MeetingId","ReleasabilityId","RevisionNumber","DocumentId")
	SELECT tr.fileId,tr.title,tr.classificationId,tr.meetingId,tr.releasability,tr.revision,tr.docId
	FROM @tempRevision tr
--------------------------------------------------------------------------------------------------------------------------
DELETE FROM @tempFile
DELETE FROM @tempRevision
DELETE FROM @IgnoreList
	
	INSERT INTO @IgnoreList VALUES (80703),(81702),(81781),(81998),(82413),(82068),(81823),(82068)

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=5
	AND DR.ElectronicDocument NOT LIKE '%.PDF'
	AND DR.ElectronicDocument NOT LIKE '%.doc'
	AND DR.Active=1
	AND dr.ElectronicDocument NOT LIKE 'null'
	AND DR.ElectronicDocument IS NOT NULL
	AND dr.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),2,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=5
	AND DR.ElectronicDocument LIKE '%.PDF'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),3,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=5
	AND DR.ElectronicDocument LIKE '%.doc'
	AND DR.Active=1
	AND dr.DLCPRevisionID NOT IN (SELECT * FROM @IgnoreList)
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT CONCAT(d.DLCPLongNumber COLLATE DATABASE_DEFAULT,'-R',dr.RevisionNumber),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=5
	AND (DR.ElectronicDocument IS NULL OR dr.ElectronicDocument LIKE '')
	AND DR.Active=1
	ORDER BY D.DLCPID

	update @tempFile set approvedDate=@DefaultDate where approvedDate is null

	ALTER TABLE [cms].[dbo].[FileBase] NOCHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO [cms].[dbo].[FileBase] ("Name","Status","CurrentFileTypeId","UploadedDate","AcceptedDate","AuthorId","Archived")
	SELECT tf.name,tf.statusid,tf.fileTypeId,tf.subDate,tf.approvedDate,0,0
	FROM @tempFile tf

	ALTER TABLE [cms].[dbo].[FileBase] CHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,rm.NewReleasabilityId,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	JOIN @ReleasabilityMatcher rm
	ON dr.DistributionCaveatID = rm.OldReleasabilityId
	where dr.RevisionNumber=5
	and dr.Active=1

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,5,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	where dr.RevisionNumber=5
	and dr.Active=1
	and dr.DistributionCaveatID is null

	INSERT INTO [cms].[dbo].[FileRevision] ("Id","Title","ClassificationId","MeetingId","ReleasabilityId","RevisionNumber","DocumentId")
	SELECT tr.fileId,tr.title,tr.classificationId,tr.meetingId,tr.releasability,tr.revision,tr.docId
	FROM @tempRevision tr
--------------------------------------------------------------------------------------------------------------------------
DELETE FROM @tempFile
DELETE FROM @tempRevision
	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=6
	AND DR.ElectronicDocument NOT LIKE '%.PDF'
	AND DR.ElectronicDocument NOT LIKE '%.doc'
	AND DR.Active=1
	AND dr.ElectronicDocument NOT LIKE 'null'
	AND DR.ElectronicDocument IS NOT NULL
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),2,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=6
	AND DR.ElectronicDocument LIKE '%.PDF'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),3,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=6
	AND DR.ElectronicDocument LIKE '%.doc'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT CONCAT(d.DLCPLongNumber COLLATE DATABASE_DEFAULT,'-R',dr.RevisionNumber),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=6
	AND (DR.ElectronicDocument IS NULL OR dr.ElectronicDocument LIKE '')
	AND DR.Active=1
	ORDER BY D.DLCPID

	update @tempFile set approvedDate=@DefaultDate where approvedDate is null

	ALTER TABLE [cms].[dbo].[FileBase] NOCHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO [cms].[dbo].[FileBase] ("Name","Status","CurrentFileTypeId","UploadedDate","AcceptedDate","AuthorId","Archived")
	SELECT tf.name,tf.statusid,tf.fileTypeId,tf.subDate,tf.approvedDate,0,0
	FROM @tempFile tf

	ALTER TABLE [cms].[dbo].[FileBase] CHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,rm.NewReleasabilityId,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	JOIN @ReleasabilityMatcher rm
	ON dr.DistributionCaveatID = rm.OldReleasabilityId
	where dr.RevisionNumber=6
	and dr.Active=1

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,5,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	where dr.RevisionNumber=6
	and dr.Active=1
	and dr.DistributionCaveatID is null

	INSERT INTO [cms].[dbo].[FileRevision] ("Id","Title","ClassificationId","MeetingId","ReleasabilityId","RevisionNumber","DocumentId")
	SELECT tr.fileId,tr.title,tr.classificationId,tr.meetingId,tr.releasability,tr.revision,tr.docId
	FROM @tempRevision tr
--------------------------------------------------------------------------------------------------------------------------
DELETE FROM @tempFile
DELETE FROM @tempRevision
	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=7
	AND DR.ElectronicDocument NOT LIKE '%.PDF'
	AND DR.ElectronicDocument NOT LIKE '%.doc'
	AND DR.Active=1
	AND dr.ElectronicDocument NOT LIKE 'null'
	AND DR.ElectronicDocument IS NOT NULL
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),2,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=7
	AND DR.ElectronicDocument LIKE '%.PDF'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),3,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=7
	AND DR.ElectronicDocument LIKE '%.doc'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT CONCAT(d.DLCPLongNumber COLLATE DATABASE_DEFAULT,'-R',dr.RevisionNumber),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=7
	AND (DR.ElectronicDocument IS NULL OR dr.ElectronicDocument LIKE '')
	AND DR.Active=1
	ORDER BY D.DLCPID

	update @tempFile set approvedDate=@DefaultDate where approvedDate is null

	ALTER TABLE [cms].[dbo].[FileBase] NOCHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO [cms].[dbo].[FileBase] ("Name","Status","CurrentFileTypeId","UploadedDate","AcceptedDate","AuthorId","Archived")
	SELECT tf.name,tf.statusid,tf.fileTypeId,tf.subDate,tf.approvedDate,0,0
	FROM @tempFile tf

	ALTER TABLE [cms].[dbo].[FileBase] CHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,rm.NewReleasabilityId,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	JOIN @ReleasabilityMatcher rm
	ON dr.DistributionCaveatID = rm.OldReleasabilityId
	where dr.RevisionNumber=7
	and dr.Active=1

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,5,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	where dr.RevisionNumber=7
	and dr.Active=1
	and dr.DistributionCaveatID is null

	INSERT INTO [cms].[dbo].[FileRevision] ("Id","Title","ClassificationId","MeetingId","ReleasabilityId","RevisionNumber","DocumentId")
	SELECT tr.fileId,tr.title,tr.classificationId,tr.meetingId,tr.releasability,tr.revision,tr.docId
	FROM @tempRevision tr
--------------------------------------------------------------------------------------------------------------------------
DELETE FROM @tempFile
DELETE FROM @tempRevision
	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=8
	AND DR.ElectronicDocument NOT LIKE '%.PDF'
	AND DR.ElectronicDocument NOT LIKE '%.doc'
	AND DR.Active=1
	AND dr.ElectronicDocument NOT LIKE 'null'
	AND DR.ElectronicDocument IS NOT NULL
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),2,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=8
	AND DR.ElectronicDocument LIKE '%.PDF'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),3,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=8
	AND DR.ElectronicDocument LIKE '%.doc'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT CONCAT(d.DLCPLongNumber COLLATE DATABASE_DEFAULT,'-R',dr.RevisionNumber),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=8
	AND (DR.ElectronicDocument IS NULL OR dr.ElectronicDocument LIKE '')
	AND DR.Active=1
	ORDER BY D.DLCPID

	update @tempFile set approvedDate=@DefaultDate where approvedDate is null

	ALTER TABLE [cms].[dbo].[FileBase] NOCHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO [cms].[dbo].[FileBase] ("Name","Status","CurrentFileTypeId","UploadedDate","AcceptedDate","AuthorId","Archived")
	SELECT tf.name,tf.statusid,tf.fileTypeId,tf.subDate,tf.approvedDate,0,0
	FROM @tempFile tf

	ALTER TABLE [cms].[dbo].[FileBase] CHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,rm.NewReleasabilityId,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	JOIN @ReleasabilityMatcher rm
	ON dr.DistributionCaveatID = rm.OldReleasabilityId
	where dr.RevisionNumber=8
	and dr.Active=1

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,5,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	where dr.RevisionNumber=8
	and dr.Active=1
	and dr.DistributionCaveatID is null

	INSERT INTO [cms].[dbo].[FileRevision] ("Id","Title","ClassificationId","MeetingId","ReleasabilityId","RevisionNumber","DocumentId")
	SELECT tr.fileId,tr.title,tr.classificationId,tr.meetingId,tr.releasability,tr.revision,tr.docId
	FROM @tempRevision tr
--------------------------------------------------------------------------------------------------------------------------
DELETE FROM @tempFile
DELETE FROM @tempRevision
	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=9
	AND DR.ElectronicDocument NOT LIKE '%.PDF'
	AND DR.ElectronicDocument NOT LIKE '%.doc'
	AND DR.Active=1
	AND dr.ElectronicDocument NOT LIKE 'null'
	AND DR.ElectronicDocument IS NOT NULL
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),2,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=9
	AND DR.ElectronicDocument LIKE '%.PDF'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),3,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=9
	AND DR.ElectronicDocument LIKE '%.doc'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT CONCAT(d.DLCPLongNumber COLLATE DATABASE_DEFAULT,'-R',dr.RevisionNumber),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=9
	AND (DR.ElectronicDocument IS NULL OR dr.ElectronicDocument LIKE '')
	AND DR.Active=1
	ORDER BY D.DLCPID

	update @tempFile set approvedDate=@DefaultDate where approvedDate is null

	ALTER TABLE [cms].[dbo].[FileBase] NOCHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO [cms].[dbo].[FileBase] ("Name","Status","CurrentFileTypeId","UploadedDate","AcceptedDate","AuthorId","Archived")
	SELECT tf.name,tf.statusid,tf.fileTypeId,tf.subDate,tf.approvedDate,0,0
	FROM @tempFile tf

	ALTER TABLE [cms].[dbo].[FileBase] CHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,rm.NewReleasabilityId,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	JOIN @ReleasabilityMatcher rm
	ON dr.DistributionCaveatID = rm.OldReleasabilityId
	where dr.RevisionNumber=9
	and dr.Active=1

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,5,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	where dr.RevisionNumber=9
	and dr.Active=1
	and dr.DistributionCaveatID is null

	INSERT INTO [cms].[dbo].[FileRevision] ("Id","Title","ClassificationId","MeetingId","ReleasabilityId","RevisionNumber","DocumentId")
	SELECT tr.fileId,tr.title,tr.classificationId,tr.meetingId,tr.releasability,tr.revision,tr.docId
	FROM @tempRevision tr
--------------------------------------------------------------------------------------------------------------------------
DELETE FROM @tempFile
DELETE FROM @tempRevision
	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=10
	AND DR.ElectronicDocument NOT LIKE '%.PDF'
	AND DR.ElectronicDocument NOT LIKE '%.doc'
	AND DR.Active=1
	AND dr.ElectronicDocument NOT LIKE 'null'
	AND DR.ElectronicDocument IS NOT NULL
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),2,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=10
	AND DR.ElectronicDocument LIKE '%.PDF'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),3,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=10
	AND DR.ElectronicDocument LIKE '%.doc'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT CONCAT(d.DLCPLongNumber COLLATE DATABASE_DEFAULT,'-R',dr.RevisionNumber),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=10
	AND (DR.ElectronicDocument IS NULL OR dr.ElectronicDocument LIKE '')
	AND DR.Active=1
	ORDER BY D.DLCPID

	update @tempFile set approvedDate=@DefaultDate where approvedDate is null

	ALTER TABLE [cms].[dbo].[FileBase] NOCHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO [cms].[dbo].[FileBase] ("Name","Status","CurrentFileTypeId","UploadedDate","AcceptedDate","AuthorId","Archived")
	SELECT tf.name,tf.statusid,tf.fileTypeId,tf.subDate,tf.approvedDate,0,0
	FROM @tempFile tf

	ALTER TABLE [cms].[dbo].[FileBase] CHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,rm.NewReleasabilityId,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	JOIN @ReleasabilityMatcher rm
	ON dr.DistributionCaveatID = rm.OldReleasabilityId
	where dr.RevisionNumber=10
	and dr.Active=1

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,5,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	where dr.RevisionNumber=10
	and dr.Active=1
	and dr.DistributionCaveatID is null

	INSERT INTO [cms].[dbo].[FileRevision] ("Id","Title","ClassificationId","MeetingId","ReleasabilityId","RevisionNumber","DocumentId")
	SELECT tr.fileId,tr.title,tr.classificationId,tr.meetingId,tr.releasability,tr.revision,tr.docId
	FROM @tempRevision tr
--------------------------------------------------------------------------------------------------------------------------
DELETE FROM @tempFile
DELETE FROM @tempRevision
	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=11
	AND DR.ElectronicDocument NOT LIKE '%.PDF'
	AND DR.ElectronicDocument NOT LIKE '%.doc'
	AND DR.Active=1
	AND dr.ElectronicDocument NOT LIKE 'null'
	AND DR.ElectronicDocument IS NOT NULL
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),2,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=11
	AND DR.ElectronicDocument LIKE '%.PDF'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),3,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=11
	AND DR.ElectronicDocument LIKE '%.doc'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT CONCAT(d.DLCPLongNumber COLLATE DATABASE_DEFAULT,'-R',dr.RevisionNumber),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=11
	AND (DR.ElectronicDocument IS NULL OR dr.ElectronicDocument LIKE '')
	AND DR.Active=1
	ORDER BY D.DLCPID

	update @tempFile set approvedDate=@DefaultDate where approvedDate is null

	ALTER TABLE [cms].[dbo].[FileBase] NOCHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO [cms].[dbo].[FileBase] ("Name","Status","CurrentFileTypeId","UploadedDate","AcceptedDate","AuthorId","Archived")
	SELECT tf.name,tf.statusid,tf.fileTypeId,tf.subDate,tf.approvedDate,0,0
	FROM @tempFile tf

	ALTER TABLE [cms].[dbo].[FileBase] CHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,rm.NewReleasabilityId,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	JOIN @ReleasabilityMatcher rm
	ON dr.DistributionCaveatID = rm.OldReleasabilityId
	where dr.RevisionNumber=11
	and dr.Active=1

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,5,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	where dr.RevisionNumber=11
	and dr.Active=1
	and dr.DistributionCaveatID is null

	INSERT INTO [cms].[dbo].[FileRevision] ("Id","Title","ClassificationId","MeetingId","ReleasabilityId","RevisionNumber","DocumentId")
	SELECT tr.fileId,tr.title,tr.classificationId,tr.meetingId,tr.releasability,tr.revision,tr.docId
	FROM @tempRevision tr
--------------------------------------------------------------------------------------------------------------------------
DELETE FROM @tempFile
DELETE FROM @tempRevision
	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=12
	AND DR.ElectronicDocument NOT LIKE '%.PDF'
	AND DR.ElectronicDocument NOT LIKE '%.doc'
	AND DR.Active=1
	AND dr.ElectronicDocument NOT LIKE 'null'
	AND DR.ElectronicDocument IS NOT NULL
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),2,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=12
	AND DR.ElectronicDocument LIKE '%.PDF'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),3,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=12
	AND DR.ElectronicDocument LIKE '%.doc'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT CONCAT(d.DLCPLongNumber COLLATE DATABASE_DEFAULT,'-R',dr.RevisionNumber),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=12
	AND (DR.ElectronicDocument IS NULL OR dr.ElectronicDocument LIKE '')
	AND DR.Active=1
	ORDER BY D.DLCPID

	update @tempFile set approvedDate=@DefaultDate where approvedDate is null

	ALTER TABLE [cms].[dbo].[FileBase] NOCHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO [cms].[dbo].[FileBase] ("Name","Status","CurrentFileTypeId","UploadedDate","AcceptedDate","AuthorId","Archived")
	SELECT tf.name,tf.statusid,tf.fileTypeId,tf.subDate,tf.approvedDate,0,0
	FROM @tempFile tf

	ALTER TABLE [cms].[dbo].[FileBase] CHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,rm.NewReleasabilityId,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	JOIN @ReleasabilityMatcher rm
	ON dr.DistributionCaveatID = rm.OldReleasabilityId
	where dr.RevisionNumber=12
	and dr.Active=1

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,5,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	where dr.RevisionNumber=12
	and dr.Active=1
	and dr.DistributionCaveatID is null

	INSERT INTO [cms].[dbo].[FileRevision] ("Id","Title","ClassificationId","MeetingId","ReleasabilityId","RevisionNumber","DocumentId")
	SELECT tr.fileId,tr.title,tr.classificationId,tr.meetingId,tr.releasability,tr.revision,tr.docId
	FROM @tempRevision tr
--------------------------------------------------------------------------------------------------------------------------
DELETE FROM @tempFile
DELETE FROM @tempRevision
	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=13
	AND DR.ElectronicDocument NOT LIKE '%.PDF'
	AND DR.ElectronicDocument NOT LIKE '%.doc'
	AND DR.Active=1
	AND dr.ElectronicDocument NOT LIKE 'null'
	AND DR.ElectronicDocument IS NOT NULL
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),2,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=13
	AND DR.ElectronicDocument LIKE '%.PDF'
	AND DR.Active=1
	ORDER BY D.DLCPID

		INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),3,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=13
	AND DR.ElectronicDocument LIKE '%.doc'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT CONCAT(d.DLCPLongNumber COLLATE DATABASE_DEFAULT,'-R',dr.RevisionNumber),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=13
	AND (DR.ElectronicDocument IS NULL OR dr.ElectronicDocument LIKE '')
	AND DR.Active=1
	ORDER BY D.DLCPID

	update @tempFile set approvedDate=@DefaultDate where approvedDate is null

	ALTER TABLE [cms].[dbo].[FileBase] NOCHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO [cms].[dbo].[FileBase] ("Name","Status","CurrentFileTypeId","UploadedDate","AcceptedDate","AuthorId","Archived")
	SELECT tf.name,tf.statusid,tf.fileTypeId,tf.subDate,tf.approvedDate,0,0
	FROM @tempFile tf

	ALTER TABLE [cms].[dbo].[FileBase] CHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,rm.NewReleasabilityId,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	JOIN @ReleasabilityMatcher rm
	ON dr.DistributionCaveatID = rm.OldReleasabilityId
	where dr.RevisionNumber=13
	and dr.Active=1

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,5,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	where dr.RevisionNumber=13
	and dr.Active=1
	and dr.DistributionCaveatID is null

	INSERT INTO [cms].[dbo].[FileRevision] ("Id","Title","ClassificationId","MeetingId","ReleasabilityId","RevisionNumber","DocumentId")
	SELECT tr.fileId,tr.title,tr.classificationId,tr.meetingId,tr.releasability,tr.revision,tr.docId
	FROM @tempRevision tr
--------------------------------------------------------------------------------------------------------------------------
DELETE FROM @tempFile
DELETE FROM @tempRevision
	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=14
	AND DR.ElectronicDocument NOT LIKE '%.PDF'
	AND DR.ElectronicDocument NOT LIKE '%.doc'
	AND DR.Active=1
	AND dr.ElectronicDocument NOT LIKE 'null'
	AND DR.ElectronicDocument IS NOT NULL
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),2,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=14
	AND DR.ElectronicDocument LIKE '%.PDF'
	AND DR.Active=1
	ORDER BY D.DLCPID

		INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),3,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=14
	AND DR.ElectronicDocument LIKE '%.doc'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT CONCAT(d.DLCPLongNumber COLLATE DATABASE_DEFAULT,'-R',dr.RevisionNumber),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=14
	AND (DR.ElectronicDocument IS NULL OR dr.ElectronicDocument LIKE '')
	AND DR.Active=1
	ORDER BY D.DLCPID

	update @tempFile set approvedDate=@DefaultDate where approvedDate is null

	ALTER TABLE [cms].[dbo].[FileBase] NOCHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO [cms].[dbo].[FileBase] ("Name","Status","CurrentFileTypeId","UploadedDate","AcceptedDate","AuthorId","Archived")
	SELECT tf.name,tf.statusid,tf.fileTypeId,tf.subDate,tf.approvedDate,0,0
	FROM @tempFile tf

	ALTER TABLE [cms].[dbo].[FileBase] CHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,rm.NewReleasabilityId,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	JOIN @ReleasabilityMatcher rm
	ON dr.DistributionCaveatID = rm.OldReleasabilityId
	where dr.RevisionNumber=14
	and dr.Active=1

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,5,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	where dr.RevisionNumber=14
	and dr.Active=1
	and dr.DistributionCaveatID is null

	INSERT INTO [cms].[dbo].[FileRevision] ("Id","Title","ClassificationId","MeetingId","ReleasabilityId","RevisionNumber","DocumentId")
	SELECT tr.fileId,tr.title,tr.classificationId,tr.meetingId,tr.releasability,tr.revision,tr.docId
	FROM @tempRevision tr
--------------------------------------------------------------------------------------------------------------------------
DELETE FROM @tempFile
DELETE FROM @tempRevision
	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=15
	AND DR.ElectronicDocument NOT LIKE '%.PDF'
	AND DR.ElectronicDocument NOT LIKE '%.doc'
	AND DR.Active=1
	AND dr.ElectronicDocument NOT LIKE 'null'
	AND DR.ElectronicDocument IS NOT NULL
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),2,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=15
	AND DR.ElectronicDocument LIKE '%.PDF'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT RTRIM(REVERSE(SUBSTRING(REVERSE(dr.ElectronicDocument),CHARINDEX('.',REVERSE(dr.ElectronicDocument))+1,999))),3,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=15
	AND DR.ElectronicDocument LIKE '%.doc'
	AND DR.Active=1
	ORDER BY D.DLCPID

	INSERT INTO @tempFile ("name","fileTypeId","statusid","subDate","approvedDate","docId")
	SELECT CONCAT(d.DLCPLongNumber COLLATE DATABASE_DEFAULT,'-R',dr.RevisionNumber),1,fm.NewStatusId,dr.SubmissionDate,dr.AcceptedDate,
	D.DLCPID
	FROM [DLWGCMDB].[dbo].[DLCP] d
	JOIN [cms].[dbo].[Document] doc
	ON d.DLCPID=doc.Id
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @FileStatusMatcher fm
	ON dr.SubmissionStatusID=fm.OldStatusId
	WHERE DR.RevisionNumber=15
	AND (DR.ElectronicDocument IS NULL OR dr.ElectronicDocument LIKE '')
	AND DR.Active=1
	ORDER BY D.DLCPID

	update @tempFile set approvedDate=@DefaultDate where approvedDate is null

	ALTER TABLE [cms].[dbo].[FileBase] NOCHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO [cms].[dbo].[FileBase] ("Name","Status","CurrentFileTypeId","UploadedDate","AcceptedDate","AuthorId","Archived")
	SELECT tf.name,tf.statusid,tf.fileTypeId,tf.subDate,tf.approvedDate,0,0
	FROM @tempFile tf

	ALTER TABLE [cms].[dbo].[FileBase] CHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,rm.NewReleasabilityId,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	JOIN @ReleasabilityMatcher rm
	ON dr.DistributionCaveatID = rm.OldReleasabilityId
	where dr.RevisionNumber=15
	and dr.Active=1

	INSERT INTO @tempRevision ("fileId","title","classificationId","meetingId","releasability","revision","docId")
	SELECT fb.Id,d.Title,cm.NewClassificationId,dr.SubmissionMeetingID,5,dr.RevisionNumber,tf.docId
	FROM [cms].[dbo].[FileBase] fb
	JOIN @tempFile tf
	ON fb.Name = tf.name
	JOIN [DLWGCMDB].[dbo].[DLCP] d
	ON tf.docId = d.DLCPID
	JOIN [DLWGCMDB].[dbo].[DLCPRevision] dr
	ON d.DLCPID = dr.DLCPID
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassification=cm.OldClassificationId
	where dr.RevisionNumber=15
	and dr.Active=1
	and dr.DistributionCaveatID is null

	INSERT INTO [cms].[dbo].[FileRevision] ("Id","Title","ClassificationId","MeetingId","ReleasabilityId","RevisionNumber","DocumentId")
	SELECT tr.fileId,tr.title,tr.classificationId,tr.meetingId,tr.releasability,tr.revision,tr.docId
	FROM @tempRevision tr
--------------------------------------------------------------------------------------------------------------------------
END
--------------------------------------------------------------------------------------------------------------------------
-- migrate the data for ML Documents  ------------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[MultiLinkDocuments]) AND EXISTS (SELECT * FROM [cms].[dbo].[ChangeProposal])
BEGIN
	insert into [cms].[dbo].[MultiLinkDocuments] ("MlNumber","Id")
	select ml.MultilinkNumber,cp.Id
	from [DLWGCMDB].[dbo].[Multilink] ml
	join [DLWGCMDB].[dbo].[MultilinkMembership] mlm
	on ml.MultilinkID = mlm.MultilinkID
	join [cms].[dbo].[ChangeProposal] cp
	on mlm.DLCPID = cp.Id
END
--------------------------------------------------------------------------------------------------------------------------
-- migrate the comment sheet data ----------------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[CommentSheet]) AND EXISTS  (SELECT * FROM [cms].[dbo].[ChangeProposal])
BEGIN
	IF EXISTS (SELECT * FROM @tempFile)
	BEGIN
		DELETE FROM @tempFile
		DELETE FROM @tempRevision
	END

	INSERT INTO @TempCommentSheetDocument ("id","doctypeId","Linkable","originator","changeProposalNumber")
	SELECT c.DLCPCommentSheetID,3,c.MultilinkApplicationFlag,nm.newNationId,c.DLCPID
	FROM [DLWGCMDB].[dbo].DLCPCommentSheet c
	JOIN [cms].[dbo].ChangeProposal d
	ON c.DLCPID = d.Id
	JOIN @TempNationMatching nm
	ON c.OriginatingNationID = nm.oldNationId
	JOIN @ClassificationMatcher cm
	ON c.SecurityClassification=cm.OldClassificationId
	join @ReleasabilityMatcher rm
	on c.DistributionCaveat=rm.OldReleasabilityId
	WHERE C.ElectronicDocument NOT LIKE '%.pdf'
	AND c.ElectronicDocument NOT LIKE '%.doc'
	AND c.Active=1

	INSERT INTO @tempFile ("docId","name","fileTypeId","statusid","subDate","approvedDate")
	SELECT c.DLCPCommentSheetID, RTRIM(REVERSE(SUBSTRING(REVERSE(c.ElectronicDocument),CHARINDEX('.',REVERSE(c.ElectronicDocument))+1,999))),1,fm.NewStatusId,c.DateCreated,c.AcceptedDate
	FROM [DLWGCMDB].[dbo].[DLCPCommentSheet] c
	JOIN [cms].[dbo].ChangeProposal d
	ON c.DLCPID = d.Id
	join @FileStatusMatcher fm
	on c.SubmissionStatusID=fm.OldStatusId
	JOIN @TempNationMatching nm
	ON c.OriginatingNationID = nm.oldNationId
	JOIN @ClassificationMatcher cm
	ON c.SecurityClassification=cm.OldClassificationId
	join @ReleasabilityMatcher rm
	on c.DistributionCaveat=rm.OldReleasabilityId
	WHERE C.ElectronicDocument NOT LIKE '%.pdf'
	AND c.ElectronicDocument NOT LIKE '%.doc'
	AND c.Active=1

	INSERT INTO @TempCommentSheetDocument ("id","doctypeId","Linkable","originator","changeProposalNumber")
	SELECT c.DLCPCommentSheetID,3,c.MultilinkApplicationFlag,nm.newNationId,c.DLCPID
	FROM [DLWGCMDB].[dbo].DLCPCommentSheet c
	JOIN [cms].[dbo].ChangeProposal d
	ON c.DLCPID = d.Id
	JOIN @TempNationMatching nm
	ON c.OriginatingNationID = nm.oldNationId
	JOIN @ClassificationMatcher cm
	ON c.SecurityClassification=cm.OldClassificationId
	join @ReleasabilityMatcher rm
	on c.DistributionCaveat=rm.OldReleasabilityId
	WHERE C.ElectronicDocument  LIKE '%.pdf'
	AND c.Active=1

	INSERT INTO @tempFile ("docId","name","fileTypeId","statusid","subDate","approvedDate")
	SELECT c.DLCPCommentSheetID,RTRIM(REVERSE(SUBSTRING(REVERSE(c.ElectronicDocument),CHARINDEX('.',REVERSE(c.ElectronicDocument))+1,999))),2,fm.NewStatusId,c.DateCreated,c.AcceptedDate
	FROM [DLWGCMDB].[dbo].[DLCPCommentSheet] c
	JOIN [cms].[dbo].ChangeProposal d
	ON c.DLCPID = d.Id
	join @FileStatusMatcher fm
	on c.SubmissionStatusID=fm.OldStatusId
	JOIN @TempNationMatching nm
	ON c.OriginatingNationID = nm.oldNationId
	JOIN @ClassificationMatcher cm
	ON c.SecurityClassification=cm.OldClassificationId
	join @ReleasabilityMatcher rm
	on c.DistributionCaveat=rm.OldReleasabilityId
	WHERE C.ElectronicDocument  LIKE '%.pdf'
	AND c.Active=1

	INSERT INTO @TempCommentSheetDocument ("id","doctypeId","Linkable","originator","changeProposalNumber")
	SELECT c.DLCPCommentSheetID,3,c.MultilinkApplicationFlag,nm.newNationId,c.DLCPID
	FROM [DLWGCMDB].[dbo].DLCPCommentSheet c
	JOIN [cms].[dbo].ChangeProposal d
	ON c.DLCPID = d.Id
	JOIN @TempNationMatching nm
	ON c.OriginatingNationID = nm.oldNationId
	JOIN @ClassificationMatcher cm
	ON c.SecurityClassification=cm.OldClassificationId
	join @ReleasabilityMatcher rm
	on c.DistributionCaveat=rm.OldReleasabilityId
	WHERE C.ElectronicDocument  LIKE '%.doc'
	AND c.Active=1

	INSERT INTO @tempFile ("docId","name","fileTypeId","statusid","subDate","approvedDate")
	SELECT c.DLCPCommentSheetID,RTRIM(REVERSE(SUBSTRING(REVERSE(c.ElectronicDocument),CHARINDEX('.',REVERSE(c.ElectronicDocument))+1,999))),3,fm.NewStatusId,c.DateCreated,c.AcceptedDate
	FROM [DLWGCMDB].[dbo].[DLCPCommentSheet] c
	JOIN [cms].[dbo].ChangeProposal d
	ON c.DLCPID = d.Id
	join @FileStatusMatcher fm
	on c.SubmissionStatusID=fm.OldStatusId
	JOIN @TempNationMatching nm
	ON c.OriginatingNationID = nm.oldNationId
	JOIN @ClassificationMatcher cm
	ON c.SecurityClassification=cm.OldClassificationId
	join @ReleasabilityMatcher rm
	on c.DistributionCaveat=rm.OldReleasabilityId
	WHERE C.ElectronicDocument  LIKE '%.doc'
	AND c.Active=1

	update @tempFile set subDate=@DefaultDate where subDate is null
	update @tempFile set approvedDate=@DefaultDate where approvedDate is null

	SET IDENTITY_INSERT [cms].[dbo].[Document] ON

	INSERT INTO [cms].[dbo].[Document]("Id","DocTypeId","OriginatorId","Archived")
	SELECT c.id,c.doctypeId,c.originator,0
	FROM @TempCommentSheetDocument c

	SET IDENTITY_INSERT [cms].[dbo].[Document] OFF

	INSERT INTO [cms].[dbo].[CommentSheet]("Id","ChangePropId","Linkable")
	SELECT c.id,c.changeProposalNumber,c.Linkable
	FROM @TempCommentSheetDocument c

	ALTER TABLE [cms].[dbo].[FileBase] NOCHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO [cms].[dbo].[FileBase] ("UploadedDate","AcceptedDate","AuthorId","Archived","CurrentFileTypeId","Name","Status")
	SELECT f.subDate,f.approvedDate,'',0,f.fileTypeId,f.name,f.statusid
	FROM @tempFile f
	
	ALTER TABLE [cms].[dbo].[FileBase] CHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO @tempRevision ("docId","fileId","classificationId","meetingId","releasability","revision","title")
	SELECT c.DLCPCommentSheetID,fb.Id,c.SecurityClassification,c.MeetingID,rm.NewReleasabilityId,0,''
	from [DLWGCMDB].[dbo].[DLCPCommentSheet] c
	join @tempFile tf
	on c.DLCPCommentSheetID=tf.docId
	join [cms].[dbo].[FileBase] fb
	on (tf.name=fb.Name
	and tf.approvedDate=fb.AcceptedDate
	and tf.subDate=fb.UploadedDate
	and tf.statusid=fb.[Status]
	and tf.fileTypeId=fb.CurrentFileTypeId)
	join @ReleasabilityMatcher rm
	on c.DistributionCaveat=rm.OldReleasabilityId
	AND c.Active=1

	INSERT INTO @tempRevision ("docId","fileId","classificationId","meetingId","releasability","revision","title")
	SELECT c.DLCPCommentSheetID,fb.Id,c.SecurityClassification,c.MeetingID,5,0,''
	from [DLWGCMDB].[dbo].[DLCPCommentSheet] c
	join @tempFile tf
	on c.DLCPCommentSheetID=tf.docId
	join [cms].[dbo].[FileBase] fb
	on (tf.name=fb.Name
	and tf.approvedDate=fb.AcceptedDate
	and tf.subDate=fb.UploadedDate
	and tf.statusid=fb.[Status]
	and tf.fileTypeId=fb.CurrentFileTypeId)
	where c.DistributionCaveat is null
	AND c.Active=1

	ALTER TABLE [cms].[dbo].[FileRevision] NoCHECK CONSTRAINT [FK_dbo.FileRevision_dbo.Document_DocumentId]

	INSERT INTO [cms].[dbo].[FileRevision] ("Id","ClassificationId","DocumentId","MeetingId","ReleasabilityId","RevisionNumber","Title")
	SELECT r.fileId,cm.NewClassificationId,r.docId,r.meetingId,r.releasability,r.revision,r.title
	FROM @tempRevision r
	JOIN @ClassificationMatcher cm
	ON r.classificationId=cm.OldClassificationId

ALTER TABLE [cms].[dbo].[FileRevision] CHECK CONSTRAINT [FK_dbo.FileRevision_dbo.Document_DocumentId]

END
--------------------------------------------------------------------------------------------------------------------------
-- migrate the movement history data -------------------------------------------------------------------------------------
IF NOT EXISTS (SELECT Id FROM [cms].[dbo].[MovementHistory])
BEGIN
	DECLARE @i int
	SET @i=0
	WHILE(@i<16)
	BEGIN
		INSERT INTO @TempMovementHistory("SectionId","CPId","MeetingId","MovementDate")
		SELECT om.SectionID,rh.DocumentId,om.MeetingID,om.MovementDate
		FROM [DLWGCMDB].[dbo].[DLCPMovement] om
		JOIN [DLWGCMDB].[dbo].[Section] os
		ON om.SectionID=os.SectionID
		JOIN [DLWGCMDB].[dbo].DLCP od
		ON om.DLCPID = od.DLCPID
		JOIN [DLWGCMDB].[dbo].[DLCPRevision] olr
		ON od.DLCPID = olr.DLCPID
		JOIN [cms].[dbo].[FileRevision] rh
		ON olr.DLCPID = rh.DocumentId
		where rh.DocumentId IN (select id from [cms].[dbo].[ChangeProposal])
		AND om.MeetingID IN (select id from [cms].[dbo].[Meeting])
		AND olr.RevisionNumber=@i
		AND rh.RevisionNumber=@i
		and om.Active=1
		ORDER BY OM.DLCPMovementID

		SET @i=@i+1
	END

	INSERT INTO [cms].[dbo].[MovementHistory] ("ChangePropId","MovementId","MovedTime" ,"MeetingId")
	SELECT mh.CPId,mh.SectionId,mh.MovementDate,mh.MeetingId FROM @TempMovementHistory mh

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
		SELECT vp.StartDate, vp.EndDate, (@MeetingId+1),rh.Id,@PeriodID,vp.DLCPVotingPeriodID
		FROM [DLWGCMDB].[dbo].[VotingPeriod] vp
		JOIN [DLWGCMDB].[dbo].[DLCPRevision] r
		ON vp.DLCPRevisionID = r.DLCPRevisionID
		join [cms].[dbo].[FileRevision] rh on (rh.RevisionNumber=r.RevisionNumber AND rh.DocumentId=r.DLCPID)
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

			INSERT INTO [cms].[dbo].[DocumentVotingLink] ("RevisionId","VotingPeriodId","VotingStarted","VotingEnded","Archived")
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
	JOIN [cms].[dbo].[FileRevision] rh ON r.DLCPID = rh.DocumentId
	JOIN [cms].[dbo].[DocumentVotingLink] dl
	ON rh.Id=dl.RevisionId
	JOIN [cms].[dbo].[VotingPeriod] nvp ON dl.VotingPeriodId=nvp.Id
	WHERE rh.RevisionNumber=r.RevisionNumber  AND rh.DocumentId=r.DLCPID AND nvp.Id =vhl.PeriodId


	INSERT INTO [cms].[dbo].[VotingHistory] ("DocumentVotingId","NationId","MovementId","VoteDate","Archived")
	SELECT * FROM @TempVotingHistory

	UPDATE [cms].[dbo].[VotingPeriod] SET MeetingId=7126 WHERE MeetingId=7123

END
--------------------------------------------------------------------------------------------------------------------------
-- migrate working papers ------------------------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[Document] WHERE DocTypeId=1)
BEGIN
	IF EXISTS (SELECT * FROM @tempFile)
	BEGIN
		DELETE FROM @tempFile
		DELETE FROM @tempRevision
	END

	INSERT INTO @tempFile ("docId","name","fileTypeId","statusid","subDate","approvedDate")	
	SELECT d.DocumentID,REVERSE(SUBSTRING(REVERSE(d.[Filename]),CHARINDEX('.',REVERSE(d.[Filename]))+1,999)),1,fm.NewStatusId,d.DateCreated,d.DateCreated
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON d.ReleasabilityID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassificationID = cm.OldClassificationId
	WHERE d.DocumentType = 'Working Paper'
	AND d.Active=1
	AND D.ReleasabilityID IS NOT NULL
	AND D.[Filename] NOT LIKE '%.pdf'
	AND d.[Filename] NOT LIKE '%.doc'
	AND d.DocumentID != 20636

	INSERT INTO @TempDocument ("docId","doctypeId","originator")
	SELECT d.DocumentID,1,nm.newNationId
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON d.ReleasabilityID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassificationID = cm.OldClassificationId
	WHERE d.DocumentType = 'Working Paper'
	AND d.Active=1
	AND D.ReleasabilityID IS NOT NULL
	AND D.[Filename] NOT LIKE '%.pdf'
	AND d.[Filename] NOT LIKE '%.doc'
	AND d.DocumentID != 20636

	INSERT INTO @tempFile ("docId","name","fileTypeId","statusid","subDate","approvedDate")	
	SELECT d.DocumentID,REVERSE(SUBSTRING(REVERSE(d.[Filename]),CHARINDEX('.',REVERSE(d.[Filename]))+1,999)),1,fm.NewStatusId,d.DateCreated,d.DateCreated
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassificationID = cm.OldClassificationId
	WHERE d.DocumentType = 'Working Paper'
	AND d.Active=1
	AND d.ReleasabilityID IS NULL
	AND d.DocumentID != 20636
	AND D.[Filename] NOT LIKE '%.pdf'
	AND d.[Filename] NOT LIKE '%.doc'

	INSERT INTO @TempDocument ("docId","doctypeId","originator")
	SELECT d.DocumentID,1,nm.newNationId
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassificationID = cm.OldClassificationId
	WHERE d.DocumentType = 'Working Paper'
	AND d.Active=1
	AND d.ReleasabilityID IS NULL
	AND d.DocumentID != 20636
	AND D.[Filename] NOT LIKE '%.pdf'
	AND d.[Filename] NOT LIKE '%.doc'


	INSERT INTO @tempFile ("docId","name","fileTypeId","statusid","subDate","approvedDate")	
	SELECT d.DocumentID,REVERSE(SUBSTRING(REVERSE(d.[Filename]),CHARINDEX('.',REVERSE(d.[Filename]))+1,999)),2,fm.NewStatusId,d.DateCreated,d.DateCreated
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON d.ReleasabilityID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassificationID = cm.OldClassificationId
	WHERE d.DocumentType = 'Working Paper'
	AND d.Active=1
	AND D.ReleasabilityID IS NOT NULL
	AND d.DocumentID != 20636
	AND D.[Filename] LIKE '%.pdf'

	INSERT INTO @TempDocument ("docId","doctypeId","originator")
	SELECT d.DocumentID,1,nm.newNationId
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON d.ReleasabilityID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassificationID = cm.OldClassificationId
	WHERE d.DocumentType = 'Working Paper'
	AND d.Active=1
	AND D.ReleasabilityID IS NOT NULL	
	AND d.DocumentID != 20636
	AND D.[Filename] LIKE '%.pdf'

	INSERT INTO @tempFile ("docId","name","fileTypeId","statusid","subDate","approvedDate")	
	SELECT d.DocumentID,REVERSE(SUBSTRING(REVERSE(d.[Filename]),CHARINDEX('.',REVERSE(d.[Filename]))+1,999)),2,fm.NewStatusId,d.DateCreated,d.DateCreated
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassificationID = cm.OldClassificationId
	WHERE d.DocumentType = 'Working Paper'
	AND d.Active=1
	AND d.ReleasabilityID IS NULL
	AND d.DocumentID != 20636
	AND D.[Filename] LIKE '%.pdf'

	INSERT INTO @TempDocument ("docId","doctypeId","originator")
	SELECT d.DocumentID,1,nm.newNationId
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassificationID = cm.OldClassificationId
	WHERE d.DocumentType = 'Working Paper'
	AND d.Active=1
	AND d.ReleasabilityID IS NULL
	AND D.[Filename] LIKE '%.pdf'
	AND d.DocumentID != 20636

	INSERT INTO @tempFile ("docId","name","fileTypeId","statusid","subDate","approvedDate")	
	SELECT d.DocumentID,REVERSE(SUBSTRING(REVERSE(d.[Filename]),CHARINDEX('.',REVERSE(d.[Filename]))+1,999)),3,fm.NewStatusId,d.DateCreated,d.DateCreated
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON d.ReleasabilityID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassificationID = cm.OldClassificationId
	WHERE d.DocumentType = 'Working Paper'
	AND d.Active=1
	AND D.ReleasabilityID IS NOT NULL
	AND d.DocumentID != 20636
	AND D.[Filename] LIKE '%.doc'

	INSERT INTO @TempDocument ("docId","doctypeId","originator")
	SELECT d.DocumentID,1,nm.newNationId
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON d.ReleasabilityID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassificationID = cm.OldClassificationId
	WHERE d.DocumentType = 'Working Paper'
	AND d.Active=1
	AND D.ReleasabilityID IS NOT NULL	
	AND d.DocumentID != 20636
	AND D.[Filename] LIKE '%.doc'

	INSERT INTO @tempFile ("docId","name","fileTypeId","statusid","subDate","approvedDate")	
	SELECT d.DocumentID,REVERSE(SUBSTRING(REVERSE(d.[Filename]),CHARINDEX('.',REVERSE(d.[Filename]))+1,999)),3,fm.NewStatusId,d.DateCreated,d.DateCreated
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassificationID = cm.OldClassificationId
	WHERE d.DocumentType = 'Working Paper'
	AND d.Active=1
	AND d.ReleasabilityID IS NULL
	AND d.DocumentID != 20636
	AND D.[Filename] LIKE '%.doc'

	INSERT INTO @TempDocument ("docId","doctypeId","originator")
	SELECT d.DocumentID,1,nm.newNationId
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassificationID = cm.OldClassificationId
	WHERE d.DocumentType = 'Working Paper'
	AND d.Active=1
	AND d.ReleasabilityID IS NULL
	AND D.[Filename] LIKE '%.doc'
	AND d.DocumentID != 20636

	SET IDENTITY_INSERT [cms].[dbo].[Document] ON
	INSERT INTO [cms].[dbo].[Document]("Id","DocTypeId","OriginatorId","Archived")
	SELECT d.docId,d.doctypeId,d.originator,0
	FROM @TempDocument d
	SET IDENTITY_INSERT [cms].[dbo].[Document] OFF

	ALTER TABLE [cms].[dbo].[FileBase] NOCHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO [cms].[dbo].[FileBase] ("UploadedDate","AcceptedDate","AuthorId","Archived","CurrentFileTypeId","Name","Status")
	SELECT f.subDate,f.approvedDate,'',0,f.fileTypeId,f.name,f.statusid
	FROM @tempFile f

	ALTER TABLE [cms].[dbo].[FileBase] CHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO @tempRevision ("docId","fileId","classificationId","meetingId","releasability","revision","title")
	SELECT tf.docId,fb.Id,1,d.MeetingID,5,0,d.DocumentTitle
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @tempFile tf
	ON d.DocumentID = tf.docId
	JOIN [cms].[dbo].[FileBase] fb
	ON (tf.name=fb.Name
	AND tf.approvedDate=fb.AcceptedDate
	AND	tf.fileTypeId=fb.CurrentFileTypeId
	AND	tf.subDate=fb.UploadedDate
	AND tf.statusid=fb.[Status]	)
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassificationID = cm.OldClassificationId
	WHERE d.ReleasabilityID IS NULL

	INSERT INTO @tempRevision ("docId","fileId","classificationId","meetingId","releasability","revision","title")
	SELECT tf.docId,fb.Id,cm.NewClassificationId,d.MeetingID,rm.NewReleasabilityId,0,d.DocumentTitle
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @tempFile tf
	ON d.DocumentID = tf.docId
	JOIN [cms].[dbo].[FileBase] fb
	ON (tf.name=fb.Name
	AND tf.approvedDate=fb.AcceptedDate
	AND	tf.fileTypeId=fb.CurrentFileTypeId
	AND	tf.subDate=fb.UploadedDate
	AND tf.statusid=fb.[Status]	)
	JOIN @ReleasabilityMatcher rm
	ON d.ReleasabilityID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassificationID = cm.OldClassificationId
	WHERE d.ReleasabilityID IS NOT NULL

	ALTER TABLE [cms].[dbo].[FileRevision] NoCHECK CONSTRAINT [FK_dbo.FileRevision_dbo.Document_DocumentId]

	INSERT INTO [cms].[dbo].[FileRevision] ("Id","ClassificationId","DocumentId","MeetingId","ReleasabilityId","RevisionNumber","Title")
	SELECT r.fileId,r.classificationId,r.docId,r.meetingId,r.releasability,r.revision,r.title
	FROM @tempRevision r

	ALTER TABLE [cms].[dbo].[FileRevision] CHECK CONSTRAINT [FK_dbo.FileRevision_dbo.Document_DocumentId]
END
--------------------------------------------------------------------------------------------------------------------------

-- migrate Information papers ------------------------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[Document] WHERE DocTypeId=4)
BEGIN
	IF EXISTS (SELECT * FROM @tempFile)
	BEGIN
		DELETE FROM @tempFile
		DELETE FROM @tempRevision
		DELETE FROM @TempDocument
	END

	INSERT INTO @tempFile ("docId","name","fileTypeId","statusid","subDate","approvedDate")	
	SELECT d.DocumentID,REVERSE(SUBSTRING(REVERSE(d.[Filename]),CHARINDEX('.',REVERSE(d.[Filename]))+1,999)),1,fm.NewStatusId,d.DateCreated,d.DateCreated
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON d.ReleasabilityID = rm.OldReleasabilityId
	WHERE d.DocumentType = 'Information Paper'
	AND d.Active=1
	AND D.ReleasabilityID IS NOT NULL
	AND D.[Filename] NOT LIKE '%.pdf'
	AND d.[Filename] NOT LIKE '%.doc'
	AND d.DocumentID != 647

	INSERT INTO @TempDocument ("docId","doctypeId","originator")
	SELECT d.DocumentID,4,nm.newNationId
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON d.ReleasabilityID = rm.OldReleasabilityId
	WHERE d.DocumentType = 'Information Paper'
	AND d.Active=1
	AND D.ReleasabilityID IS NOT NULL
	AND D.[Filename] NOT LIKE '%.pdf'
	AND d.[Filename] NOT LIKE '%.doc'
	AND d.DocumentID != 647

	INSERT INTO @tempFile ("docId","name","fileTypeId","statusid","subDate","approvedDate")	
	SELECT d.DocumentID,REVERSE(SUBSTRING(REVERSE(d.[Filename]),CHARINDEX('.',REVERSE(d.[Filename]))+1,999)),1,fm.NewStatusId,d.DateCreated,d.DateCreated
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	WHERE d.DocumentType = 'Information Paper'
	AND d.Active=1
	AND d.ReleasabilityID IS NULL
	AND D.[Filename] NOT LIKE '%.pdf'
	AND d.[Filename] NOT LIKE '%.doc'
	AND d.DocumentID != 647

	INSERT INTO @TempDocument ("docId","doctypeId","originator")
	SELECT d.DocumentID,4,nm.newNationId
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	WHERE d.DocumentType = 'Information Paper'
	AND d.Active=1
	AND d.ReleasabilityID IS NULL
	AND D.[Filename] NOT LIKE '%.pdf'
	AND d.[Filename] NOT LIKE '%.doc'
	AND d.DocumentID != 647

	INSERT INTO @tempFile ("docId","name","fileTypeId","statusid","subDate","approvedDate")	
	SELECT d.DocumentID,REVERSE(SUBSTRING(REVERSE(d.[Filename]),CHARINDEX('.',REVERSE(d.[Filename]))+1,999)),2,fm.NewStatusId,d.DateCreated,d.DateCreated
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON d.ReleasabilityID = rm.OldReleasabilityId
	WHERE d.DocumentType = 'Information Paper'
	AND d.Active=1
	AND D.ReleasabilityID IS NOT NULL
	AND D.[Filename] LIKE '%.pdf'
	AND d.DocumentID != 647

	INSERT INTO @TempDocument ("docId","doctypeId","originator")
	SELECT d.DocumentID,4,nm.newNationId
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON d.ReleasabilityID = rm.OldReleasabilityId
	WHERE d.DocumentType = 'Information Paper'
	AND d.Active=1
	AND D.ReleasabilityID IS NOT NULL
	AND D.[Filename] LIKE '%.pdf'
	AND d.DocumentID != 647

	INSERT INTO @tempFile ("docId","name","fileTypeId","statusid","subDate","approvedDate")	
	SELECT d.DocumentID,REVERSE(SUBSTRING(REVERSE(d.[Filename]),CHARINDEX('.',REVERSE(d.[Filename]))+1,999)),2,fm.NewStatusId,d.DateCreated,d.DateCreated
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	WHERE d.DocumentType = 'Information Paper'
	AND d.Active=1
	AND d.ReleasabilityID IS NULL
	AND D.[Filename] LIKE '%.pdf'
	AND d.DocumentID != 647

	INSERT INTO @TempDocument ("docId","doctypeId","originator")
	SELECT d.DocumentID,4,nm.newNationId
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	WHERE d.DocumentType = 'Information Paper'
	AND d.Active=1
	AND d.ReleasabilityID IS NULL
	AND D.[Filename] LIKE '%.pdf'
	AND d.DocumentID != 647

	INSERT INTO @tempFile ("docId","name","fileTypeId","statusid","subDate","approvedDate")	
	SELECT d.DocumentID,REVERSE(SUBSTRING(REVERSE(d.[Filename]),CHARINDEX('.',REVERSE(d.[Filename]))+1,999)),3,fm.NewStatusId,d.DateCreated,d.DateCreated
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON d.ReleasabilityID = rm.OldReleasabilityId
	WHERE d.DocumentType = 'Information Paper'
	AND d.Active=1
	AND D.ReleasabilityID IS NOT NULL
	AND D.[Filename] LIKE '%.doc'
	AND d.DocumentID != 647

	INSERT INTO @TempDocument ("docId","doctypeId","originator")
	SELECT d.DocumentID,4,nm.newNationId
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	JOIN @ReleasabilityMatcher rm
	ON d.ReleasabilityID = rm.OldReleasabilityId
	WHERE d.DocumentType = 'Information Paper'
	AND d.Active=1
	AND D.ReleasabilityID IS NOT NULL
	AND D.[Filename] LIKE '%.doc'
	AND d.DocumentID != 647

	INSERT INTO @tempFile ("docId","name","fileTypeId","statusid","subDate","approvedDate")	
	SELECT d.DocumentID,REVERSE(SUBSTRING(REVERSE(d.[Filename]),CHARINDEX('.',REVERSE(d.[Filename]))+1,999)),3,fm.NewStatusId,d.DateCreated,d.DateCreated
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	WHERE d.DocumentType = 'Information Paper'
	AND d.Active=1
	AND d.ReleasabilityID IS NULL
	AND D.[Filename] LIKE '%.doc'
	AND d.DocumentID != 647

	INSERT INTO @TempDocument ("docId","doctypeId","originator")
	SELECT d.DocumentID,4,nm.newNationId
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @TempNationMatching nm
	ON d.SubmittingNation = nm.oldNationId
	JOIN @FileStatusMatcher fm
	ON d.SubmissionStatusID = fm.OldStatusId
	WHERE d.DocumentType = 'Information Paper'
	AND d.Active=1
	AND d.ReleasabilityID IS NULL
	AND D.[Filename] LIKE '%.doc'
	AND d.DocumentID != 647

	SET IDENTITY_INSERT [cms].[dbo].[Document] ON
	INSERT INTO [cms].[dbo].[Document]("Id","DocTypeId","OriginatorId","Archived")
	SELECT d.docId,d.doctypeId,d.originator,0
	FROM @TempDocument d
	SET IDENTITY_INSERT [cms].[dbo].[Document] OFF

	ALTER TABLE [cms].[dbo].[FileBase] NOCHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO [cms].[dbo].[FileBase] ("UploadedDate","AcceptedDate","AuthorId","Archived","CurrentFileTypeId","Name","Status")
	SELECT f.subDate,f.approvedDate,'',0,f.fileTypeId,f.name,f.statusid
	FROM @tempFile f

	ALTER TABLE [cms].[dbo].[FileBase] CHECK CONSTRAINT [FK_dbo.FileBase_dbo.User_AuthorId]

	INSERT INTO @tempRevision ("docId","fileId","classificationId","meetingId","releasability","revision","title")
	SELECT tf.docId,fb.Id,1,d.MeetingID,5,0,d.DocumentTitle
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @tempFile tf
	ON d.DocumentID = tf.docId
	JOIN [cms].[dbo].[FileBase] fb
	ON (tf.name=fb.Name
	AND tf.approvedDate=fb.AcceptedDate
	AND	tf.fileTypeId=fb.CurrentFileTypeId
	AND	tf.subDate=fb.UploadedDate
	AND tf.statusid=fb.[Status]	)
	WHERE d.ReleasabilityID IS NULL

	INSERT INTO @tempRevision ("docId","fileId","classificationId","meetingId","releasability","revision","title")
	SELECT tf.docId,fb.Id,cm.NewClassificationId,d.MeetingID,rm.NewReleasabilityId,0,d.DocumentTitle
	FROM [DLWGCMDB].[dbo].[Document] d
	JOIN @tempFile tf
	ON d.DocumentID = tf.docId
	JOIN [cms].[dbo].[FileBase] fb
	ON (tf.name=fb.Name
	AND tf.approvedDate=fb.AcceptedDate
	AND	tf.fileTypeId=fb.CurrentFileTypeId
	AND	tf.subDate=fb.UploadedDate
	AND tf.statusid=fb.[Status]	)
	JOIN @ReleasabilityMatcher rm
	ON d.ReleasabilityID = rm.OldReleasabilityId
	JOIN @ClassificationMatcher cm
	ON d.SecurityClassificationID = cm.OldClassificationId
	WHERE d.ReleasabilityID IS NOT NULL

	ALTER TABLE [cms].[dbo].[FileRevision] NoCHECK CONSTRAINT [FK_dbo.FileRevision_dbo.Document_DocumentId]

	INSERT INTO [cms].[dbo].[FileRevision] ("Id","ClassificationId","DocumentId","MeetingId","ReleasabilityId","RevisionNumber","Title")
	SELECT r.fileId,r.classificationId,r.docId,r.meetingId,r.releasability,r.revision,r.title
	FROM @tempRevision r

	ALTER TABLE [cms].[dbo].[FileRevision] CHECK CONSTRAINT [FK_dbo.FileRevision_dbo.Document_DocumentId]
END
--------------------------------------------------------------------------------------------------------------------------
