SET NOCOUNT ON
Print 'CMDB Migration beginning...'
Print 'Adding temporary migration columns...'
ALTER TABLE [cms].[dbo].[File]
    ADD cmdbId INT

ALTER TABLE [cms].[dbo].[Document]
    ADD cmdbId INT


ALTER TABLE [cms].[dbo].[ChangeProposalGroup]
    ADD cmdbid INT

ALTER TABLE [cms].[dbo].[ChangeProposal]
    ADD cmdbid INT

ALTER TABLE [cms].[dbo].[Revision]
    ADD cmdbid INT

GO
BEGIN TRY


---- INSERT standard data INTO the new DB  --------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[Classification])
BEGIN
    Print 'Importing Refernce List Data from CMDB...'
    SET IDENTITY_INSERT [cms].[dbo].[Classification] ON;
    INSERT INTO [cms].[dbo].[Classification] ("Id", "Name", Archived) VALUES
    (1, 'NATO Unclassified',0),
    (2, 'NATO/EAPC Unclassified', 0),
    (3, 'NATO RESTRICTED', 1);
    SET IDENTITY_INSERT [cms].[dbo].[Classification] OFF;

    SET IDENTITY_INSERT [cms].[dbo].[Community] ON;
    INSERT [cms].[dbo].[Community] ([Id], [Name], [Abbreviation], [Archived], [IsNatoCommunity]) VALUES (1, N'North Atlantic Treaty Organisation', N'NATO', 0, 1);
    INSERT [cms].[dbo].[Community] ([Id], [Name], [Abbreviation], [Archived], [IsNatoCommunity]) VALUES (3, N'European Atlantic Partnership Council', N'EAPC', 0, 0);
    INSERT [cms].[dbo].[Community] ([Id], [Name], [Abbreviation], [Archived], [IsNatoCommunity]) VALUES (4, N'Partnership for Peace', N'PfP', 0, 0);
    INSERT [cms].[dbo].[Community] ([Id], [Name], [Abbreviation], [Archived], [IsNatoCommunity]) VALUES (5, N'Partners Across the Globe', N'PatG', 0, 0);
    INSERT [cms].[dbo].[Community] ([Id], [Name], [Abbreviation], [Archived], [IsNatoCommunity]) VALUES (6, N'Mediterranean Dialouge', N'Med D', 0, 0);
    INSERT [cms].[dbo].[Community] ([Id], [Name], [Abbreviation], [Archived], [IsNatoCommunity]) VALUES (7, N'Contact Countries', N'CC', 0, 0);
    INSERT [cms].[dbo].[Community] ([Id], [Name], [Abbreviation], [Archived], [IsNatoCommunity]) VALUES (8, N'Istanbul Cooperation Initiative', N'ICI', 0, 0);
    SET IDENTITY_INSERT [cms].[dbo].[Community] OFF;

    SET IDENTITY_INSERT [cms].[dbo].[NatoWorkingStructure] ON;
    INSERT INTO [cms].[dbo].[NatoWorkingStructure] ("Id", "Name", "Archived") VALUES
        (2, N'Albania', 0),
        (3, N'Belgium', 0),
        (4, N'Bulgaria', 0),
        (5, N'Canada', 0),
        (6, N'Czech Republic', 0),
        (7, N'Denmark', 0),
        (8, N'Estonia', 0),
        (9, N'France', 0),
        (10, N'Germany', 0),
        (11, N'Greece', 0),
        (12, N'Croatia', 0),
        (13, N'Hungary', 0),
        (14, N'Iceland', 0),
        (15, N'Italy', 0),
        (16, N'Latvia', 0),
        (17, N'Lithuania', 0),
        (18, N'Luxembourg', 0),
        (19, N'Netherlands', 0),
        (20, N'Norway', 0),
        (21, N'Poland', 0),
        (22, N'Portugal', 0),
        (23, N'Romania', 0),
        (24, N'Slovakia', 0),
        (25, N'Slovenia', 0),
        (26, N'Spain', 0),
        (27, N'Turkey', 0),
        (28, N'United Kingdom', 0),
        (29, N'United States', 0),
        (30, N'Australia', 0),
        (31, N'Ireland', 0),
        (32, N'Armenia', 0),
        (33, N'Austria', 0),
        (34, N'Azerbaijan', 0),
        (38, N'Belarus', 0),
        (40, N'the former Yugoslav Republic of Macedonia', 0),
        (41, N'Finland', 0),
        (43, N'Georgia', 0),
        (44, N'Kazakhstan', 0),
        (45, N'Kyrgizstan', 0),
        (46, N'Malta', 0),
        (47, N'Moldova', 0),
        (49, N'Montenegro', 0),
        (50, N'Serbia', 0),
        (51, N'Sweden', 0),
        (53, N'Switzerland', 0),
        (54, N'Tajikistan', 0),
        (57, N'Turkmenistan', 0),
        (58, N'Ukraine', 0),
        (60, N'Uzbekistan', 0),
        (62, N'Algeria', 0),
        (63, N'Egypt', 0),
        (66, N'Israel', 0),
        (67, N'Jordan', 0),
        (69, N'Mauritania', 0),
        (72, N'Morocco', 0),
        (74, N'Tunesia', 0),
        (76, N'Bahrain', 0),
        (77, N'Kuwait', 0),
        (82, N'Qatar', 0),
        (83, N'United Arab Emirates', 0),
        (84, N'Afghanistan', 0),
        (85, N'Japan', 0),
        (86, N'New Zealand', 0),
        (87, N'South Korea', 0),
        (90, N'Irak', 0),
        (91, N'Pakistan', 0),
        (94, N'Mongolia', 0),
        (95, N'South Africa', 0),
        (96, N'Tonga', 0),
        (97, N'El Salvadore', 0),
        (98, N'India', 0),
        (99, N'Brazil', 0),
        (101, N'Taiwan', 0),
        (104, N'Singapore', 0),
        (105, N'China', 0),
        (106, N'Bosnia Herzigovina', 0),
        (107, N'Allied Command Operations', 0),
        (108, N'Allied Command Transformation', 0),
        (300, N'C3S Support Staff', 0),
        (301, N'MC3 Support Staff', 0),
        (302, N'NIMA Support Staff', 0),
        (303, N'Arcitecture CaT', 0),
        (304, N'Interop Profiles CaT', 0),
        (306, N'NPMA-NPAG Support Staff', 0),
        (307, N'CaP/1 CIS Support Staff', 0),
        (308, N'Data Link Support Staff', 0),
        (309, N'ITS Support Staff', 0),
        (310, N'NMS Support Staff', 0),
        (311, N'XML Support Staff', 0),
        (312, N'ALTBMD Support Staff', 0),
        (313, N'Link 22 TWS Support Staff', 0),
        (315, N'LOS Comms CaT Support Staff', 0),
        (316, N'NACPWS Support Staff', 0),
        (317, N'BLOS Comms Support Staff', 0),
        (318, N'MTF CaT Support Staff', 0),
        (319, N'SATCOM CaT Support Staff', 0),
        (320, N'Network and Security Support Staff', 0),
        (321, N'IIS CaT Support Staff', 0),
        (322, N'NSG Support Staff', 0),
        (323, N'CaP/2 Nav/Ident Support Staff', 0),
        (324, N'FFT CaT Support Staff', 0),
        (325, N'BCID CaT Support Staff', 0),
        (326, N'IFF CaT Support Staff', 0),
        (327, N'NAVWAR CaT Support Staff', 0),
        (328, N'WECDIS CaT Support Staff', 0),
        (329, N'CaP/3 Civ/Mil Spectrum', 0),
        (330, N'SpA CaT Support Staff', 0),
        (331, N'WRC15 CaT Support Staff', 0),
        (332, N'ISTCCT Support Staff', 0),
        (333, N'UHF REORG  CaT Support Staff', 0),
        (334, N'CaP/4 IA & Cyber Defense Support Staff', 0),
        (335, N'IA CD Workshops Support Staff', 0),
        (336, N'Crypto CaT Support Staff', 0),
        (337, N'Common Criteria CaT Support Staff', 0),
        (338, N'Cyber Defence CaT Support Staff', 0),
        (339, N'CFI Support Staff', 0),
        (340, N'Interop Assessment Staff', 0),
        (341, N'Meta Data Harminisation Support Staff', 0),
        (342, N'NCPAC Workshop Support Staff', 0),
        (343, N'SC CI Support Staff', 0),
        (400, N'NATO HQ',0),
        (401, N'International Staff', 0),
        (402, N'International Military Staff',0),
        (403, N'HQ JFC Brunssum',0),
        (404, N'HQ JFC Naples',0),
        (405, N'HQ Allied Air Command',0),
        (406, N'HQ Allied Land Command',0),
        (407, N'HQ Allied Maritime Command',0),
        (408, N'NATO Military Liasion Office Belgrade',0),
        (409, N'NATO HQ Sarajevo',0),
        (410, N'NATO HQ Skopje',0),
        (411, N'HQ ARRC',0),
        (412, N'HQ Euro Corps',0),
        (413, N'MN Corps Northeast',0),
        (414, N'HQ RD ITA Corps',0),
        (415, N'HQ RD TUR Corps',0),
        (416, N'HQ RD DEU Corps',0),
        (417, N'HQ RD ESP Corps',0),
        (418, N'HQ RD FRA Corps',0),
        (419, N'HQ RD GRC Corps',0),
        (420, N'NAEW&C FC',0),
        (421, N'E-3A Component',0),
        (422, N'STRIKFORNATO',0),
        (423, N'Joint Warfare Centre',0),
        (424, N'NATO Joint Force Training Centre',0),
        (425, N'NATO Maritime Interdiction Operational Training Center',0),
        (426, N'NATO School Oberammergau',0),
        (427, N'Joint Analysis and Lessons learned Centre',0),
        (428, N'NATO Support Agency',0),
        (429, N'NATO Standardisation Office',0),
        (430, N'NATO Communications and Information Agency',0);
    SET IDENTITY_INSERT [cms].[dbo].[NatoWorkingStructure] OFF;

    SET IDENTITY_INSERT [cms].[dbo].[DocumentOwner] ON;
    INSERT INTO [cms].[dbo].[DocumentOwner] ("Id", "Abbreviation") VALUES
        (2, N'ALB'),
        (3, N'BEL'),
        (4, N'BGR'),
        (5, N'CAN'),
        (6, N'CZE'),
        (7, N'DNK'),
        (8, N'EST'),
        (9, N'FRA'),
        (10, N'DEU'),
        (11, N'GRC'),
        (12, N'HRV'),
        (13, N'HUN'),
        (14, N'ISL'),
        (15, N'ITA'),
        (16, N'LVA'),
        (17, N'LTU'),
        (18, N'LUX'),
        (19, N'NLD'),
        (20, N'NOR'),
        (21, N'POL'),
        (22, N'PRT'),
        (23, N'ROU'),
        (24, N'SVK'),
        (25, N'SVN'),
        (26, N'ESP'),
        (27, N'TUR'),
        (28, N'GBR'),
        (29, N'USA'),
        (30, N'AUS'),
        (31, N'IRL'),
        (32, N'ARM'),
        (33, N'AUT'),
        (34, N'AZE'),
        (38, N'BLR'),
        (40, N'FYR'),
        (41, N'FIN'),
        (43, N'GEO'),
        (44, N'KAZ'),
        (45, N'KGZ'),
        (46, N'MLT'),
        (47, N'MDA'),
        (49, N'MNE'),
        (50, N'SRB'),
        (51, N'SWE'),
        (53, N'CHE'),
        (54, N'TJK'),
        (57, N'TKM'),
        (58, N'UKR'),
        (60, N'UZB'),
        (62, N'DZA'),
        (63, N'EGY'),
        (66, N'ISR'),
        (67, N'JOR'),
        (69, N'MRT'),
        (72, N'MAR'),
        (74, N'TUN'),
        (76, N'BHR'),
        (77, N'KWT'),
        (82, N'OAT'),
        (83, N'ARE'),
        (84, N'AFG'),
        (85, N'JPN'),
        (86, N'NZL'),
        (87, N'KOR'),
        (90, N'IRQ'),
        (91, N'PAK'),
        (94, N'MNG'),
        (95, N'ZAF'),
        (96, N'TON'),
        (97, N'SLV'),
        (98, N'IND'),
        (99, N'BRA'),
        (101, N'TWN'),
        (104, N'SGP'),
        (105, N'CHN'),
        (106, N'BIH'),
        (107, N'ACO'),
        (108, N'ACT'),
        (300, N'C3S'),
        (301, N'MCS'),
        (302, N'NIS'),
        (303, N'ARS'),
        (304, N'IPS'),
        (306, N'NPS'),
        (307, N'CIS'),
        (308, N'DLS'),
        (309, N'ITS'),
        (310, N'NMS'),
        (311, N'XMS'),
        (312, N'ALS'),
        (313, N'TWS'),
        (315, N'LCS'),
        (316, N'NAS'),
        (317, N'BCS'),
        (318, N'MTS'),
        (319, N'SCS'),
        (320, N'NSS'),
        (321, N'IIS'),
        (322, N'SGS'),
        (323, N'C2S'),
        (324, N'FFS'),
        (325, N'BIS'),
        (326, N'IFS'),
        (327, N'NWS'),
        (328, N'WES'),
        (329, N'CSS'),
        (330, N'SAS'),
        (331, N'WRS'),
        (332, N'ICS'),
        (333, N'URS'),
        (334, N'C4S'),
        (335, N'IAS'),
        (336, N'CYS'),
        (337, N'CCS'),
        (338, N'CDS'),
        (339, N'CFI'),
        (340, N'IOA'),
        (341, N'MDH'),
        (342, N'NCP'),
        (343, N'SCC');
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
        (309),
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
        (338),
        (339),
        (340),
        (341),
        (342),
        (343);

    SET IDENTITY_INSERT [cms].[dbo].[Group] ON;
    INSERT INTO [cms].[dbo].[Group] ("Id", "Name", "Parent_Id", "GroupType", "DocumentPrefix", "Archived", "SupportStaff_Id", "GroupLogoLocation", "FullName") VALUES
        (3, N'TDL CaT', 11, 3, N'TDL', 0, 308, N'6c0d2ed2-c5b3-4ddd-baa3-026b7f52cb9a.png', N'TACTICAL DATA LINK CAPABILITY TEAM (TDL CaT)'),
        (4, N'C3 Board', NULL, 1, N'AC/322', 0, 300, N'5917f8c7-b166-4f4b-9d55-b50556869ada.png', N'CONSULTATION, COMMAND AND CONTROL BOARD (C3B)'),
        (5, N'MC3 CaT', 4, 3, N'MC3', 0, 301, N'920e9e61-cad2-4bc7-bb12-75e7301f9aef.png', NULL),
        (6, N'NIMA', 4, 3, N'NIMA', 0, 302, N'16e9d29a-8d06-4d13-a3d6-49a1bbd13a7a.png', NULL),
        (7, N'Architecture CaT', 4, 3, N'Architecture', 0, 303, N'dfd17272-a940-40bf-95d0-fd02db0620d4.png', NULL),
        (8, N'Interop Profiles CaT', 4, 3, N'Interop Profiles', 0, 304, N'd2139c2c-e1c4-4ecb-a39a-a273097b20dc.png', NULL),
        (10, N'NPMA-NPAG', 4, 3, N'NPMA-NPAG', 0, 306, N'9adf987b-d392-4b7d-bbd2-f3d864e9a2a2.png', NULL),
        (11, N'CaP/1 CIS', 4, 2, N'AC/322(CP/1)', 0, 307, N'cc7ed877-30a3-42b4-a721-826dd9d5da47.png', N'COMMUNICATION AND INFORMATION SERVICES CAPABILITY PANEL (CIS CaP)'),
        (13, N'TDL CaT NMS', 3, 3, N'TDL NMS', 0, 310, NULL, NULL),
        (14, N'TDL CaT XMLS', 3, 3, N'TDL XMLS', 0, 311, NULL, N'EXTENSIBLE MARKUP LANGUAGE SYNDICATE (XMLS)'),
        (15, N'ALTBMD Workshop', 3, 3, N'TDL ALTBMDWS', 0, 312, NULL, NULL),
        (16, N'Link 22 Transition Workshop', 3, 3, N'TDL L22TWS', 0, 313, NULL, NULL),
        (18, N'LOS Comms CaT', 11, 3, N'LOS Comms', 0, 315, N'2858e2b6-6c89-4aeb-bbea-b5c639c0bee5.png', NULL),
        (19, N'NACPWS', 18, 3, N'NACPWS', 0, 316, NULL, NULL),
        (20, N'BLOS Comms', 18, 3, N'BLOS Comms', 0, 317, N'ebf99aa1-48e1-4fce-832d-ccb02fddd977.png', NULL),
        (21, N'MTF CaT', 11, 3, N'MTF', 0, 318, N'd5dc153e-ac9b-44d0-9d2c-431af6e8cab4.png', NULL),
        (22, N'SATCOM CaT', 11, 3, N'SATCOM', 0, 319, N'7580bad7-7ea1-499f-9fbd-26dcaf7fc8d7.png', NULL),
        (23, N'Network AND Security', 11, 3, N'Network AND Security', 0, 320, NULL, NULL),
        (24, N'IIS CaT', 11, 3, N'IIS', 0, 321, N'563e1a13-0b65-4a5a-a54d-84a708f347fe.png', NULL),
        (25, N'NSG', 24, 3, N'NSG', 0, 322, NULL, NULL),
        (26, N'CaP/2 Nav/Ident', 4, 2, N'AC/322(CP/2)', 0, 323, N'3367d19d-d7e6-4134-b8ef-d0dc68901693.png', N'NAVIGATION AND IDENTIFICATION CAPABILITY PANEL (NAV/IDENT CaP)'),
        (27, N'FFT CaT', 26, 3, N'FFT', 0, 324, N'e01b3990-4872-4055-8dae-cb0e83cbb26b.png', NULL),
        (28, N'BCID CaT', 26, 3, N'BCID', 0, 325, N'efdb55d1-b49b-45e7-98e4-623bd63e020a.png', NULL),
        (29, N'IFF CaT', 26, 3, N'IFF', 0, 326, N'ff4946fd-7711-469d-abfe-0371d32e019a.png', NULL),
        (30, N'NAVWAR CaT', 26, 3, N'NAVWAR', 0, 327, N'2d0c8b11-e887-4ee0-8403-82a3bd8f7f3e.png', NULL),
        (32, N'CaP/3 Civ/Mil Spectrum', 4, 2, N'AC/322(CP/3)', 0, 329, N'eae4b48f-9764-45e6-855b-a42e8618d552.png', N'CIVIL/MILITARY SPECTRUM CAPABILITY PANEL'),
        (33, N'SpA CaT', 32, 3, N'SpA', 0, 330, N'0a56dc7e-cb6a-4060-a8c7-b137acb4d2d1.png', NULL),
        (34, N'WRC15 CaT', 32, 3, N'WRC15', 0, 331, N'b93b80e6-313f-4006-82fa-8326fadb5c94.png', NULL),
        (35, N'ISTCCT', 32, 3, N'ISTCCT', 0, 332, N'fadf714d-b25d-4374-9823-9799311b8c2b.png', NULL),
        (36, N'UHF REORG CaT', 32, 3, N'UHF REORG', 0, 333, N'8d8a7a9a-e152-47b6-8e27-0971467fd169.png', NULL),
        (37, N'CaP/4 IA & Cyber Defence', 4, 2, N'AC/322(CP/4)', 0, 334, NULL, N'INFORMATION ASSURANCE AND CYBER DEFENCE CAPABILITY PANEL (IACD CaP)'),
        (38, N'IA CD Workshops', NULL, 3, NULL, 0, 335, N'102b16b1-a483-4675-92e4-9f2474a6d6f7.png', NULL),
        (39, N'Crypto CaT', 37, 3, N'Crypto', 0, 336, N'e6c8d9fc-fef6-4a21-866f-98be28d757f6.png', NULL),
        (40, N'Common Criteria CaT', 37, 3, N'Common Criteria', 0, 337, N'f0b50be0-5d40-44ad-bea2-6183454f7c55.png', NULL),
        (41, N'Cyber Defence CaT', 37, 3, N'Cyber Defence', 0, 338, N'8964efc2-c51d-4ec9-af3a-b9f23e130461.png', NULL),
        (42, N'Interop Assessment', NULL, 3, NULL, 0, 340, NULL, NULL),
        (43, N'C3B CFI', 37, 3, N'C3B CFI', 0, 339, NULL, NULL),
        (44, N'NCPAC Workshop', 37, 3, N'NCPACWS', 0, 342, NULL, NULL),
        (45, N'SC (CISS)', 37, 3, N'SC (CISS)', 0, 343, NULL, NULL),
        (47, N'Meta Data Harmonisation', 37, 3, N'Meta Data Harmonisation', 0, 341, NULL, NULL),
        (48, N'WECDIS CaT', 37, 3, N'WECDIS', 0, 328, N'a77e5f4a-8e48-4af4-8c68-e7a8e8731480.png', NULL);
    SET IDENTITY_INSERT [cms].[dbo].[Group] OFF;



    INSERT INTO [cms].[dbo].[NatoBody]("Id") VALUES
        (107),
        (108);

    INSERT INTO [cms].[dbo].[Nation] ("Id","ShortAbbreviation") VALUES
        (2, N'AL'),
        (3, N'BE'),
        (4, N'BG'),
        (5, N'CA'),
        (6, N'CZ'),
        (7, N'DA'),
        (8, N'EN'),
        (9, N'FR'),
        (10, N'GE'),
        (11, N'GR'),
        (12, N'HR'),
        (13, N'HU'),
        (14, N'IC'),
        (15, N'IT'),
        (16, N'LG'),
        (17, N'LH'),
        (18, N'LU'),
        (19, N'NL'),
        (20, N'NO'),
        (21, N'PL'),
        (22, N'PO'),
        (23, N'RO'),
        (24, N'LO'),
        (25, N'SI'),
        (26, N'SP'),
        (27, N'TU'),
        (28, N'UK'),
        (29, N'US'),
        (30, N'AS'),
        (31, N'EI'),
        (32, N'AM'),
        (33, N'AU'),
        (34, N'AJ'),
        (38, N'BY'),
        (40, N'FY'),
        (41, N'FI'),
        (43, N'GO'),
        (44, N'KZ'),
        (45, N'KG'),
        (46, N'MT'),
        (47, N'MD'),
        (49, N'ME'),
        (50, N'RS'),
        (51, N'SW'),
        (53, N'SZ'),
        (54, N'TI'),
        (57, N'TX'),
        (58, N'UP'),
        (60, N'UZ'),
        (62, N'AG'),
        (63, N'EG'),
        (66, N'IS'),
        (67, N'JO'),
        (69, N'MR'),
        (72, N'MO'),
        (74, N'TS'),
        (76, N'BA'),
        (77, N'KU'),
        (82, N'QA'),
        (83, N'TC'),
        (84, N'AF'),
        (85, N'JA'),
        (86, N'NZ'),
        (87, N'KS'),
        (90, N'IZ'),
        (91, N'PK'),
        (94, N'MG'),
        (95, N'SF'),
        (96, N'TN'),
        (97, N'ES'),
        (98, N'IN'),
        (99, N'BR'),
        (101, N'TW'),
        (104, N'SN'),
        (105, N'CH'),
        (106, N'BK');

    INSERT INTO [cms].[dbo].[CommunityNations] ("Nation_Id", "Community_Id") VALUES
        (2,  1),
        (3,  1),
        (4,  1),
        (5,  1),
        (6,  1),
        (7,  1),
        (8,  1),
        (9,  1),
        (10, 1),
        (11, 1),
        (12, 1),
        (13, 1),
        (14, 1),
        (15, 1),
        (16, 1),
        (17, 1),
        (18, 1),
        (19, 1),
        (20, 1),
        (21, 1),
        (22, 1),
        (23, 1),
        (24, 1),
        (25, 1),
        (26, 1),
        (27, 1),
        (28, 1),
        (29, 1),
        (30, 5),
        (31, 4),
        (32, 4),
        (33, 4),
        (34, 4),
        (38, 4),
        (40, 4),
        (41, 4),
        (43, 4),
        (44, 4),
        (45, 4),
        (46, 4),
        (47, 4),
        (49, 4),
        (50, 4),
        (51, 4),
        (53, 4),
        (54, 4),
        (57, 4),
        (58, 4),
        (60, 4),
        (62, 6),
        (63, 6),
        (66, 6),
        (67, 6),
        (69, 6),
        (72, 6),
        (74, 6),
        (76, 8),
        (77, 8),
        (82, 8),
        (83, 8),
        (84, 5),
        (85, 5),
        (86, 5),
        (87, 5),
        (90, 5),
        (91, 5),
        (94, 5),
        (95, 7),
        (96, 7),
        (97, 7),
        (98, 7),
        (99, 7),
        (101, 7),
        (104, 7),
        (105, 7),
        (106, 4);


    SET IDENTITY_INSERT [cms].[dbo].[NatoAgency] ON;
    INSERT INTO [cms].[dbo].[NatoAgency]("Id","SeniorNatoBody_Id") VALUES
        (400, 107),
        (401, 107),
        (402, 107),
        (403, 107),
        (404, 107),
        (405, 107),
        (406, 107),
        (407, 107),
        (408, 107),
        (409, 107),
        (410, 107),
        (411, 107),
        (412, 107),
        (413, 107),
        (414, 107),
        (415, 107),
        (416, 107),
        (417, 107),
        (418, 107),
        (419, 107),
        (420, 107),
        (421, 107),
        (422, 107),
        (423, 108),
        (424, 108),
        (425, 108),
        (426, 108),
        (427, 108),
        (428, 108),
        (429, 108),
        (430, 108);
    SET IDENTITY_INSERT [cms].[dbo].[NatoAgency] OFF;

    SET IDENTITY_INSERT [cms].[dbo].[NatoRankTitle] ON;
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (1, N'Mr', 1, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (2, N'Mrs', 1, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (12, N'WO', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (24, N'Dr', 1, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (25, N'Prof', 1, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (26, N'B1', 2, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (27, N'B2', 2, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (28, N'B3', 2, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (29, N'B4', 2, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (30, N'B5', 2, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (31, N'B6', 2, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (32, N'A1', 2, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (33, N'A2', 2, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (34, N'A3', 2, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (35, N'A4', 2, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (36, N'A5', 2, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (37, N'A6', 2, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (38, N'A7', 2, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (39, N'Sgt', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (40, N'MSgt', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (41, N'Cdr', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (42, N'LtCdr', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (43, N'Lt', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (44, N'Ens', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (45, N'Capt', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (46, N'SSgt', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (47, N'Flt Lt', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (48, N'WgCdr', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (49, N'Miss', 1, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (50, N'1st Lt', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (51, N'2nd Lt', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (52, N'Adm', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (53, N'Air Cdre', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (54, N'Air Mshl', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (55, N'Air Chf Mshl', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (56, N'AVM', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (57, N'BrigGen', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (58, N'Cdre', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (59, N'Cdte', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (60, N'Col', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (61, N'CPO', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (62, N'Gen', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (63, N'LtCol', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (64, N'LtGen', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (65, N'Maj', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (66, N'MajGen', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (67, N'MCPO', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (68, N'PO', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (69, N'RAdm', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (70, N'SCPO', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (71, N'SFC', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (72, N'SGM', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (73, N'SMSgt', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (74, N'Sqn Ldr', 0, 0);
    INSERT [cms].[dbo].[NatoRankTitle] ([Id], [Name], [RankOrTitle], [Archived]) VALUES (75, N'VAdm', 0, 0);
    SET IDENTITY_INSERT [cms].[dbo].[NatoRankTitle] OFF;

    SET IDENTITY_INSERT [cms].[dbo].[Releasability] ON;
    INSERT [cms].[dbo].[Releasability] ([Id], [Name], [OriginatorsChoice], [Archived]) VALUES (1, N'EAPC and Australia', 0, 0);
    INSERT [cms].[dbo].[Releasability] ([Id], [Name], [OriginatorsChoice], [Archived]) VALUES (2, N'EAPC', 0, 0);
    INSERT [cms].[dbo].[Releasability] ([Id], [Name], [OriginatorsChoice], [Archived]) VALUES (3, N'PfP', 0, 0);
    INSERT [cms].[dbo].[Releasability] ([Id], [Name], [OriginatorsChoice], [Archived]) VALUES (4, N'Australia', 0, 0);
    INSERT [cms].[dbo].[Releasability] ([Id], [Name], [OriginatorsChoice], [Archived]) VALUES (5, N'NATO Only', 0, 0);
    INSERT [cms].[dbo].[Releasability] ([Id], [Name], [OriginatorsChoice], [Archived]) VALUES (6, N'Contact Countries', 0, 0);
    INSERT [cms].[dbo].[Releasability] ([Id], [Name], [OriginatorsChoice], [Archived]) VALUES (7, N'ICI', 0, 0);
    INSERT [cms].[dbo].[Releasability] ([Id], [Name], [OriginatorsChoice], [Archived]) VALUES (8, N'MD', 0, 0);
    INSERT [cms].[dbo].[Releasability] ([Id], [Name], [OriginatorsChoice], [Archived]) VALUES (9, N'Partners Around the Globe', 0, 0);
    INSERT [cms].[dbo].[Releasability] ([Id], [Name], [OriginatorsChoice], [Archived]) VALUES (10, N'Originators Choice', 0, 0);
    INSERT [cms].[dbo].[Releasability] ([Id], [Name], [OriginatorsChoice], [Archived]) VALUES (11, N'None', 0, 0);
    INSERT [cms].[dbo].[Releasability] ([Id], [Name], [OriginatorsChoice], [Archived]) VALUES (12, N'Australia, Austria, Finland, Sweden, Switzerland', 0, 0);
    INSERT [cms].[dbo].[Releasability] ([Id], [Name], [OriginatorsChoice], [Archived]) VALUES (13, N'Australia, Austria, Finland, Montenegro, Sweden, Switzerland', 0, 0);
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
    INSERT [cms].[dbo].[ReleasabilityCommunities] ([Releasability_Id], [Community_Id]) VALUES (11, 1);
    INSERT [cms].[dbo].[ReleasabilityNations] ([Releasability_Id], [Nation_Id]) VALUES (12, 30);
    INSERT [cms].[dbo].[ReleasabilityNations] ([Releasability_Id], [Nation_Id]) VALUES (12, 33);
    INSERT [cms].[dbo].[ReleasabilityNations] ([Releasability_Id], [Nation_Id]) VALUES (12, 41);
    INSERT [cms].[dbo].[ReleasabilityNations] ([Releasability_Id], [Nation_Id]) VALUES (12, 51);
    INSERT [cms].[dbo].[ReleasabilityNations] ([Releasability_Id], [Nation_Id]) VALUES (12, 53);
    INSERT [cms].[dbo].[ReleasabilityNations] ([Releasability_Id], [Nation_Id]) VALUES (13, 30);
    INSERT [cms].[dbo].[ReleasabilityNations] ([Releasability_Id], [Nation_Id]) VALUES (13, 33);
    INSERT [cms].[dbo].[ReleasabilityNations] ([Releasability_Id], [Nation_Id]) VALUES (13, 41);
    INSERT [cms].[dbo].[ReleasabilityNations] ([Releasability_Id], [Nation_Id]) VALUES (13, 49);
    INSERT [cms].[dbo].[ReleasabilityNations] ([Releasability_Id], [Nation_Id]) VALUES (13, 51);
    INSERT [cms].[dbo].[ReleasabilityNations] ([Releasability_Id], [Nation_Id]) VALUES (13, 53);

    SET IDENTITY_INSERT [cms].[dbo].[FileType] ON
    INSERT INTO [cms].[dbo].[FileType] ("Id","Extension","Description","ContentType", "Archived") VALUES
    (1,'docx','Modern Word Document','application/vnd.openxmlformats-officedocument.wordprocessingml.document', 0),
    (2,'pdf','PDF','application/pdf', 0),
    (3,'dotx','Modern Word Document Template','application/vnd.openxmlformats-officedocument.wordprocessingml.template', 0),
    (4,'doc','Legacy Word Document','application/msword', 0),
    (5,'ppt','Legacy PowerPoint Presentation','application/vnd.ms-powerpoint', 0),
    (6,'pptx','Modern PowerPoint Presentation','application/vnd.openxmlformats-officedocument.presentationml.presentation', 0),
    (7,'jpg','Image File','image/jpeg', 0),
    (8,'rtf','Rich Text File','application/rtf', 0),
    (9,'sqm','Unknown','application/octet-stream', 0),
    (10,'txt','Text File','text/plain', 0),
    (11,'xls','Legacy Excel SpreadSheet','application/vnd.ms-excel', 0),
    (12,'xlsx','Modern Excel SpreadSheet','application/vnd.openxmlformats-officedocument.spreadsheetml.sheet', 0),
    (13,'zip','Compressed Archive','application/zip', 0);
    SET IDENTITY_INSERT [cms].[dbo].[FileType] OFF

    SET IDENTITY_INSERT [cms].[dbo].[DocumentType] ON
    INSERT INTO [cms].[dbo].[DocumentType] ("Id","Name","IsDeprecated","Discriminator","Archived","CanCreate","PaperTypeAbbreviaton","GroupTypeSubmissibleTo") VALUES
        (1,'Working Paper',0,'PaperDocumentType',0,1,'WP',3),
        (2,'Information Paper',0,'PaperDocumentType',0,1,'IP',3),
        (3,'Document',1,'PaperDocumentType',0,0,null,3),
        (4,'Note',1,'PaperDocumentType',0,0,null,3),
        (5,'Presentation',0,'PaperDocumentType',0,1,'PT',3),
        (6,'Change Proposal',0,'CapabilityTeamDocumentType',0,1,null,3),
        (7,'Comment Sheet',0,'CapabilityTeamDocumentType',0,0,null,3),
        (8,'AC/322',0,'ImsDocumentType',0,1,NULL,NULL);
    SET IDENTITY_INSERT [cms].[dbo].[DocumentType] OFF


    SET IDENTITY_INSERT [cms].[dbo].[DocumentNumberComponentOrdering] ON;
    INSERT INTO [cms].[dbo].[DocumentNumberComponentOrdering] ("Id","Order", "Archived")
    VALUES (1,'Group|-|Nation|-|Meeting|-|DocType|-|Number|-|Title', 0),
    (2,'Group|-|Relevancy|-|Number|-|ConfigurationItem|-|Nation|-|Meeting|-|Revision', 0),
    (3,'CPNumber|-|Nation|-|DocType|-|Meeting', 0)
    SET IDENTITY_INSERT [cms].[dbo].[DocumentNumberComponentOrdering] OFF;

    SET IDENTITY_INSERT [cms].[dbo].[GlobalPermission] ON
    INSERT [cms].[dbo].[GlobalPermission] ([Id], [Role], [Permission], [Archived]) VALUES
        (1, 0, 100, 0),
        (2, 1, 100, 0),
        (3, 2, 100, 0),
        (4, 3, 100, 0),
        (5, 4, 100, 0),
        (6, 5, 100, 0),
        (7, 6, 100, 0),
        (8, 0, 101, 0),
        (9, 1, 101, 0),
        (10, 2, 101, 0),
        (11, 4, 101, 0),
        (12, 0, 102, 0),
        (13, 1, 102, 0),
        (14, 2, 102, 0),
        (15, 3, 102, 0),
        (16, 4, 102, 0),
        (17, 5, 102, 0),
        (18, 6, 102, 0),
        (19, 0, 200, 0),
        (20, 1, 200, 0),
        (21, 2, 200, 0),
        (22, 3, 200, 0),
        (23, 4, 200, 0),
        (24, 5, 200, 0),
        (25, 6, 200, 0),
        (26, 0, 300, 0),
        (27, 1, 300, 0),
        (28, 2, 300, 0),
        (29, 3, 300, 0),
        (30, 4, 300, 0),
        (31, 5, 300, 0),
        (32, 1, 301, 0),
        (33, 2, 301, 0),
        (34, 3, 301, 0),
        (35, 0, 302, 0),
        (36, 1, 302, 0),
        (37, 2, 302, 0),
        (38, 3, 302, 0),
        (39, 1, 303, 0),
        (40, 2, 303, 0),
        (41, 1, 304, 0),
        (42, 1, 305, 0),
        (43, 0, 306, 0),
        (44, 1, 306, 0),
        (45, 2, 306, 0),
        (46, 3, 306, 0),
        (47, 1, 307, 0),
        (48, 2, 307, 0),
        (49, 3, 307, 0),
        (50, 1, 308, 0),
        (51, 2, 308, 0),
        (52, 3, 308, 0),
        (53, 3, 309, 0),
        (54, 1, 310, 0),
        (55, 2, 310, 0),
        (56, 3, 310, 0),
        (57, 1, 400, 0),
        (58, 2, 400, 0),
        (59, 3, 400, 0),
        (60, 1, 401, 0),
        (61, 2, 401, 0),
        (62, 1, 402, 0),
        (63, 2, 402, 0),
        (64, 3, 402, 0),
        (65, 1, 403, 0),
        (66, 2, 403, 0),
        (67, 3, 403, 0),
        (68, 1, 404, 0),
        (69, 2, 404, 0),
        (70, 3, 404, 0),
        (71, 1, 405, 0),
        (72, 2, 405, 0),
        (73, 3, 405, 0),
        (74, 1, 406, 0),
        (75, 2, 406, 0),
        (76, 3, 406, 0),
        (77, 3, 407, 0),
        (78, 0, 500, 0),
        (79, 1, 500, 0),
        (80, 2, 500, 0),
        (81, 3, 500, 0),
        (82, 4, 500, 0),
        (83, 5, 500, 0),
        (84, 6, 500, 0),
        (85, 0, 501, 0),
        (86, 1, 501, 0),
        (87, 2, 501, 0),
        (88, 3, 501, 0),
        (89, 4, 501, 0),
        (90, 5, 501, 0),
        (91, 0, 502, 0),
        (92, 1, 502, 0),
        (93, 2, 502, 0),
        (94, 3, 502, 0),
        (95, 4, 502, 0),
        (96, 5, 502, 0),
        (97, 1, 503, 0),
        (98, 2, 503, 0),
        (99, 3, 503, 0),
        (100, 4, 503, 0),
        (101, 5, 503, 0),
        (102, 1, 504, 0),
        (103, 2, 504, 0),
        (104, 0, 505, 0),
        (105, 1, 505, 0),
        (106, 2, 505, 0),
        (107, 3, 505, 0),
        (108, 4, 505, 0),
        (109, 5, 505, 0),
        (110, 6, 505, 0),
        (111, 0, 506, 0),
        (112, 1, 506, 0),
        (113, 2, 506, 0),
        (114, 3, 506, 0),
        (115, 4, 506, 0),
        (116, 5, 506, 0),
        (117, 6, 506, 0),
        (118, 0, 507, 0),
        (119, 1, 507, 0),
        (120, 2, 507, 0),
        (121, 3, 507, 0),
        (122, 4, 507, 0),
        (123, 5, 507, 0),
        (124, 6, 507, 0),
        (125, 0, 508, 0),
        (126, 1, 508, 0),
        (127, 2, 508, 0),
        (128, 3, 508, 0),
        (129, 4, 508, 0),
        (130, 5, 508, 0),
        (131, 1, 509, 0),
        (132, 2, 509, 0),
        (133, 3, 509, 0),
        (134, 4, 509, 0),
        (135, 5, 509, 0),
        (136, 1, 510, 0),
        (137, 2, 510, 0),
        (138, 3, 510, 0),
        (139, 4, 510, 0),
        (140, 5, 510, 0),
        (141, 3, 511, 0),
        (142, 1, 600, 0),
        (143, 1, 601, 0),
        (144, 2, 601, 0),
        (145, 0, 602, 0),
        (146, 1, 602, 0),
        (147, 2, 602, 0),
        (148, 3, 602, 0),
        (149, 4, 602, 0),
        (150, 5, 602, 0),
        (151, 6, 602, 0),
        (152, 0, 700, 0),
        (153, 1, 700, 0),
        (154, 2, 700, 0),
        (155, 3, 700, 0),
        (156, 4, 700, 0),
        (157, 5, 700, 0),
        (158, 6, 700, 0),
        (159, 1, 701, 0),
        (160, 1, 900, 0),
        (161, 1, 901, 0),
        (162, 2, 901, 0),
        (163, 1, 1000, 0),
        (164, 1, 1100, 0),
        (165, 1, 1101, 0),
        (166, 1, 1102, 0),
        (167, 1, 1103, 0),
        (168, 1, 1104, 0),
        (169, 1, 1105, 0),
        (170, 1, 512, 0);

    SET IDENTITY_INSERT [cms].[dbo].[GlobalPermission] OFF

    Print 'Reference list migration completed'
END
--------------------------------------------------------------------------------------------------------------------------

---------- declare the temporary tables AND variables required for the transfer-------------------------------------------
DECLARE @TempConfigurationItem TABLE (Id int,Name nvarchar(100),Abbreviation nvarchar(10),active bit,CiOrder int,dormant bit,custodian int,groupId int)
DECLARE @TempNationMatching TABLE (newNationId int,oldNationId int)
DECLARE @TempConfigurationItemEdition TABLE (Id int, ConfigItemId int,Name nvarchar(100),Active bit,CurrentBaseline bit,StatusOrder int)
DECLARE @TempMeeting TABLE (Id int,Number int,Start date,EndDate date,location nvarchar(max),hostId int,groupId int)
DECLARE @FileStatusMatcher TABLE (OldStatusId int,NewStatusId int)
DECLARE @ReleasabilityMatcher TABLE (OldReleasabilityId int,NewReleasabilityId int,name nvarchar(60))
DECLARE @ClassificationMatcher TABLE (OldClassificationId int, NewClassificationId int)
DECLARE @tempFile TABLE (name nvarchar(max),subDate datetime, approvedDate datetime, statusid int,fileTypeId int,docId int)
DECLARE @tempRevision TABLE (classificationId int, meetingId int, title nvarchar(max), releasability int,fileId int,revision int,docId int)
DECLARE @tempChangeProposalDocument TABLE (configItemId int, number int,docId int,originator int, doctypeId int,title nvarchar(max))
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
INSERT INTO @FileStatusMatcher (OldStatusId,NewStatusId)
VALUES (1,0),(2,1),(3,1),(4,2),(5,2),(6,3)
--------------------------------------------------------------------------------------------------------------------------

----- populate the releasability matcher ---------------------------------------------------------------------------------
INSERT INTO @ReleasabilityMatcher (OldReleasabilityId,NewReleasabilityId,name)
VALUES (13,4,'Australia'),(7,4,'Australia'),(9,4,'Australia'),(10,1,'EAPC AND Australia'),(12,3,'PfP'),(11,2,'EAPC'),
(15,12,'Australia, Austria, Finland, Sweden, Switzerland'),(16,13,'Australia, Austria, Finland, Montenegro, Sweden, Switzerland'),(17,12,'Australia, Austria, Finland, Sweden, Switzerland'),
(1,5,'DEFAULT'),(3,5,'DEFAULT'),(5,5,'DEFAULT'),(6,5,'DEFAULT'),(8,5,'DEFAULT'),(-1,5,'DEFAULT'),(null,5,'DEFAULT')
--------------------------------------------------------------------------------------------------------------------------

--- populate the classification matcher ----------------------------------------------------------------------------------
INSERT INTO @ClassificationMatcher
SELECT sc.SecurityClassificationID,c.Id
FROM [DLWGCMDB].[dbo].[SecurityClassification] sc
JOIN [cms].[dbo].[Classification] c
ON sc.Title COLLATE DATABASE_DEFAULT = c.Name COLLATE DATABASE_DEFAULT
WHERE sc.Active= 1

INSERT INTO @ClassificationMatcher VALUES (null,1)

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
    INSERT INTO [cms].[dbo].ConfigurationItem ("Id","Name","Abbreviation","Active","CiOrder","Dormant","Custodian_Id","Group_Id", "Archived")
    SELECT c.Id,c.Name,c.Abbreviation,c.active,c.CiOrder,c.dormant,c.custodian,c.groupId, 0
    FROM @TempConfigurationItem c
    SET IDENTITY_INSERT [cms].[dbo].[ConfigurationItem] OFF;
END
--------------------------------------------------------------------------------------------------------------------------

----- populate the configuaration item edition transfer table AND pass INTO the new DB------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[ConfigurationItemEdition])
BEGIN

    Print 'Inserting configration item and editions'

    INSERT INTO @TempConfigurationItemEdition
    SELECT cie.ConfigurationItemEditionID,cie.CIID,cie.Title,cie.Active,cie.CurrentBaseline,cie.StatusOrder
    FROM [DLWGCMDB].[dbo].ConfigurationItemEdition cie
    JOIN @TempConfigurationItem ci
    ON cie.CIID = ci.Id

    SET IDENTITY_INSERT [cms].[dbo].[ConfigurationItemEdition] ON;
    INSERT INTO [cms].[dbo].[ConfigurationItemEdition] ("Id","ConfigurationItem_Id","Name","Active","CurrentBaseline","StatusOrder", "Archived")
    SELECT *, 0
    FROM @TempConfigurationItemEdition
    SET IDENTITY_INSERT [cms].[dbo].[ConfigurationItemEdition] OFF;

    Print 'Configration item and editions inserted'
END
--------------------------------------------------------------------------------------------------------------------------

------ populate movement transfer table AND pass INTO the new DB----------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[Section])
BEGIN
    SET IDENTITY_INSERT [cms].[dbo].[Section] ON;
    INSERT INTO [cms].[dbo].[Section] ("Id","Name","MovementOrder","Archived","Active","AllowVote","AllowRevisions","VoteFrom")
    VALUES (2,'B',1,0,1,1,1,1),(3,'C',2,0,1,1,1,1),(4,'D',3,0,1,1,1,1),(5,'E',4,0,1,1,1,1),(6,'F',6,0,1,1,0,0),
           (7,'G',8,0,1,0,0,0),(8,'H',5,0,1,1,1,1),(9,'I',7,0,1,0,0,0),(10,'U',0,1,1,0,0,0),(11,'W',9,0,1,1,0,0)
    SET IDENTITY_INSERT [cms].[dbo].[Section] OFF;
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
    SELECT m.MeetingID,m.MeetingNumber,m.StartDate,m.EndDate,m.Location,107,@TDLCatId
    FROM [DLWGCMDB].[dbo].[DLWGMeeting] m
    WHERE m.HostNationID =57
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

    -- Add to Meeting database table.
    -- All meetings migrated from the CMDB will default to using the NATO Only releasability (Releasability_Id = 5).
    SET IDENTITY_INSERT [cms].[dbo].[Meeting] ON;
    INSERT INTO [cms].[dbo].[Meeting] ("Id","Number","Start","End","Location","HostId","GroupId","Status", "Archived", "Releasability_Id")
    SELECT *, 0, 0, 5 FROM @TempMeeting
    SET IDENTITY_INSERT [cms].[dbo].[Meeting] OFF;

    UPDATE [cms].[dbo].[Meeting]
    SET [Status] = 1
    WHERE [Start] > GETDATE();
END
--------------------------------------------------------------------------------------------------------------------------
INSERT INTO @badMeetings
SELECT MeetingID FROM [DLWGCMDB].[dbo].[DLWGMeeting]
WHERE MeetingID NOT IN (SELECT Id FROM [cms].[dbo].[Meeting])
INSERT INTO @badMeetings VALUES (-1)

---------------------------------------------------------------------------------------------------------------------------
----Migrate Change Proposal Groups-----------------------------------------------------------------------------------------------
DECLARE @CPGroups TABLE(CMDBId int, discriminator nvarchar(128),number int, active bit)

INSERT INTO @CPGroups (CMDBId,discriminator,number,active)
    SELECT ml.MultilinkID,'MultiDocumentGroup',ml.MultilinkNumber,ml.Active
        FROM [DLWGCMDB].[dbo].[Multilink] ml

INSERT INTO @CPGroups(CMDBId,discriminator,number,active)
    SELECT co.CompanionSetID,'CompanionSetChangeProposalGroup',co.CompanionSetNumber,co.Active
        FROM [DLWGCMDB].[dbo].[CompanionSet] co

Print 'Migrating ML and CO groups...'

INSERT [cms].[dbo].[ChangeProposalGroup](Number,Group_Id,Discriminator,cmdbid,Archived)
SELECT number,@TDLCatId,discriminator,CMDBId,~active
    FROM @CPGroups

DECLARE @CPGroupCount INT
 SELECT @CPGroupCount = count(*) from [cms].[dbo].[ChangeProposalGroup]

 Print 'Migrated ' + cast(@CPGroupCount as nvarchar(max)) + ' Change proposal groups'


---------------------------------------------------------------------------------------------------------------------------
----Migrate Change Proposals-----------------------------------------------------------------------------------------------
--Any left joins to a CMS table where a is not null where clause is added later is to prevent missing data stopping the import process

IF NOT EXISTS (SELECT * FROM [cms].[dbo].[ChangeProposal])
BEGIN

--Gather change proposals from CMDB
    DECLARE @CMDBChangeProposals TABLE (FileName nvarchar(300),UploadedDate datetime,extension nvarchar(100),originator int, title nvarchar(500),classification int,releasbility int,meeting int,status int,
        dlcpId int,revisionId int,longNumber nvarchar(100),revisionNumber int, acceptedDate datetime,dlcpNumber int,CoordinatedImplementationRequired bit,NatoEffectiveDate datetime,TargetEdition int,ConfigurationItem int,EditionIncorporatedIn int, multilinkgroup int,companionSet int)
    INSERT INTO @CMDBChangeProposals (FileName,UploadedDate,extension,originator,title,classification,releasbility,meeting,status,dlcpId,revisionId,longNumber,revisionNumber,acceptedDate,dlcpNumber,CoordinatedImplementationRequired,NatoEffectiveDate,TargetEdition,ConfigurationItem,EditionIncorporatedIn,multilinkgroup,companionSet)
    SELECT REVERSE(SUBSTRING(REVERSE(r.ElectronicDocument),
                           CHARINDEX('.', REVERSE(r.ElectronicDocument)) + 1, 999)) as FileName,
                r.SubmissionDate,
                replace(reverse(left(reverse(r.ElectronicDocument),charindex('.',reverse(r.ElectronicDocument),-1))),'.','') as extension,
                d.SponsoringNation,d.Title,r.SecurityClassificationID,r.DistributionCaveatID,r.SubmissionMeetingID,r.SubmissionStatusID,d.DLCPID,r.DLCPRevisionID,d.DLCPLongNumber,r.RevisionNumber,r.AcceptedDate,d.DLCPNumber,d.CoordinatedImplementationFlag,d.NatoEffectiveDate,d.TargetCIEdition,d.ConfigurationItemID,d.IncorporatedInCIEdition,ml.MultilinkID,co.CompanionSetID
        FROM [DLWGCMDB].[dbo].[DLCP] d
        LEFT JOIN [DLWGCMDB].[dbo].[DLCPRevision] r on d.DLCPID = r.DLCPID
        LEFT JOIN [DLWGCMDB].[dbo].[MultilinkMembership] ml on d.DLCPID = ml.DLCPID
        LEFT JOIN [DLWGCMDB].[dbo].[CompanionSetMembership] co on d.DLCPID = co.DLCPID
        WHERE d.active = 1
        AND r.Active = 1

DECLARE @CMDBCPCount int
SELECT @CMDBCPCount= count(*)
FROM [DLWGCMDB].[dbo].[DLCP] d
LEFT JOIN [DLWGCMDB].[dbo].[DLCPRevision] r on d.DLCPID = r.DLCPID
WHERE d.active = 1
AND r.Active = 1
AND r.RevisionNumber = 0

Print cast(@CMDBCPCount as nvarchar(max)) + ' change proposals from CMDB to migrate...'

--ensure documents where an originator match hasn't been found is not added to cms
DELETE FROM @CMDBChangeProposals WHERE originator not in (SELECT oldNationId FROM @TempNationMatching)

--clear up filenames to remove stringed nulls
    UPDATE @CMDBChangeProposals
        SET FileName =null,
        extension = null
        Where FileName = 'null'

--Add to file

    INSERT INTO [cms].[dbo].[File](Name,UploadedDate,[Type_Id],cmdbid,Archived)
        SELECT cp.[FileName],cp.UploadedDate,t.id,cp.revisionId,0
            FROM @CMDBChangeProposals cp
            LEFT JOIN [cms].[dbo].[FileType] t on cp.extension = t.extension
            WHERE cp.FileName is not null
            AND t.id is not null



--Add to Document
     INSERT INTO [cms].[dbo].[Document](Originator_Id,Title,[Type_Id],cmdbid,Archived,DocumentNumberBase)
        SELECT n.newNationId,
            LTRIM(RTRIM(d.title)),
            6,d.dlcpId,0,d.longNumber
            FROM @CMDBChangeProposals d
            LEFT JOIN @TempNationMatching n on d.originator = n.oldNationId
            LEFT JOIN [cms].[dbo].[ConfigurationItem] ci on d.ConfigurationItem = ci.Id
            WHERE d.revisionNumber = 0
            AND ci.id is not null

--Add to Change Proposal

        INSERT INTO [cms].[dbo].[ChangeProposal](id,Number,CoordinatedImplementationRequired,NatoEffectiveDate,TargetEdition_Id,ConfigurationItem_Id,EditionIncorporatedIn_Id,cmdbid,ChangeProposalGroup_Id)
        SELECT db.Id, d.dlcpNumber,d.CoordinatedImplementationRequired,d.NatoEffectiveDate,d.TargetEdition,d.ConfigurationItem,d.EditionIncorporatedIn,db.cmdbid,
            CASE WHEN ml.Id IS NOT NULL THEN ml.Id ELSE
            CASE WHEN co.id    IS NOT NULL THEN co.Id ELSE NULL END END
            FROM @CMDBChangeProposals d
            LEFT JOIN [cms].[dbo].[Document] db on d.dlcpId = db.cmdbid
            LEFT JOIN @TempNationMatching n on d.originator = n.oldNationId
            LEFT JOIN [cms].[dbo].[ConfigurationItem] ci on d.ConfigurationItem = ci.Id
            LEFT JOIN [cms].[dbo].[ChangeProposalGroup] ml on d.multilinkgroup = ml.cmdbId
            LEFT JOIN [cms].[dbo].[ChangeProposalGroup] co on d.companionSet = co.cmdbid
            WHERE d.revisionNumber = 0
            AND ci.id is not null

DECLARE @CMSCPCount INT

SELECT @CMSCPCount = count(*) from [cms].[dbo].[ChangeProposal]

Print cast(@CMSCPCount as nvarchar(max)) + ' change proposals migrated'


--Add to Revision

   INSERT INTO [cms].[dbo].[Revision](Classification_Id,Releasability_Id,RevisionNumber,Meeting_Id,Document_Id,[DraftFile_Id],[Status],ApprovedDate,Archived)
        SELECT
            CASE WHEN cm.NewClassificationId is null THEN 1 ELSE cm.NewClassificationId END,
            CASE WHEN rm.NewReleasabilityId is null THEN 5 ELSE rm.NewReleasabilityId END,
            d.revisionNumber,d.meeting
            ,nd.id
            ,f.Id,s.NewStatusId
            ,CASE WHEN d.acceptedDate is null THEN d.UploadedDate ELSE d.acceptedDate END,
            0
            FROM @CMDBChangeProposals d
            LEFT JOIN @ReleasabilityMatcher rm on d.releasbility = rm.OldReleasabilityId
            LEFT JOIN @ClassificationMatcher cm on d.classification = cm.OldClassificationId
            LEFT JOIN [cms].[dbo].[Document] nd on d.dlcpId = nd.cmdbid
            LEFT JOIN [cms].[dbo].[File] f on d.revisionId= f.cmdbid
            LEFT JOIN [cms].[dbo].[ConfigurationItem] ci on d.ConfigurationItem = ci.Id
            LEFT JOIN [cms].[dbo].[Meeting] m on d.meeting = m.Id
            LEFT JOIN @FileStatusMatcher s on d.status = s.OldStatusId
            WHERE ci.id is not null
            AND m.Id is not null

    --Clean migration columns to prevent id collisions corrupting data
    UPDATE [cms].[dbo].[File]
        SET cmdbid = null
    UPDATE [cms].[dbo].[Document]
        SET cmdbid = null


END
----------------------------------------------------------------------------------------------------------------------------
---- migrate the movement history data -------------------------------------------------------------------------------------
IF NOT EXISTS (SELECT Id FROM [cms].[dbo].[Movement])
BEGIN
    INSERT INTO [cms].[dbo].[Movement](ChangeProposal_Id,Section_Id,MovedTime,Meeting_Id,Archived)
        SELECT cp.Id,m.SectionID,m.MovementDate,m.MeetingID,0
        FROM [DLWGCMDB].[dbo].[DLCPMovement] m
            LEFT JOIN [cms].[dbo].[ChangeProposal] cp on m.DLCPID = cp.cmdbid
            WHERE m.Active = 1
            AND m.MeetingID IN (SELECT Id FROM [cms].[dbo].[Meeting])
            AND m.DLCPID IN (SELECT cmdbid FROM [cms].[dbo].[ChangeProposal])
END
----------------------------------------------------------------------------------------------------------------------------
---- migrate Voting Periods for meetings------------------------------------------------------------------------------------
--IF NOT EXISTS (SELECT * FROM [cms].[dbo].[VotingPeriod])
--BEGIN
--    SET @MeetingId = 7119
--    DECLARE @BeginDate datetime
--    DECLARE @EndDate datetime
--    DECLARE @MaxMeeting int
--    DECLARE @PeriodID int
--    SET @MaxMeeting = (SELECT TOP 1 MeetingID FROM [DLWGCMDB].[dbo].[DLWGMeeting] ORDER BY MeetingID DESC)
--    SET    @PeriodID = 1
--    WHILE (@MeetingId < @MaxMeeting)
--    BEGIN
--        SET @BeginDate=(SELECT m.EndDate FROM [DLWGCMDB].[dbo].[DLWGMeeting] m WHERE m.MeetingID = (@MeetingId))
--        SET @EndDate=(SELECT m.StartDate FROM [DLWGCMDB].[dbo].[DLWGMeeting] m WHERE m.MeetingID = @MeetingId+1)

--        INSERT INTO @TempVotingPeriod ("StartDate","EndDate","MeetingId","docId","periodId","DLCPVotingPeriodID")
--        SELECT vp.StartDate, vp.EndDate, (@MeetingId+1),rh.Id,@PeriodID,vp.DLCPVotingPeriodID
--        FROM [DLWGCMDB].[dbo].[VotingPeriod] vp
--        JOIN [DLWGCMDB].[dbo].[DLCPRevision] r
--        ON vp.DLCPRevisionID = r.DLCPRevisionID
--        join [cms].[dbo].[Revision] rh on (rh.RevisionNumber=r.RevisionNumber AND rh.DocumentId=r.DLCPID)
--        WHERE vp.StartDate >= @BeginDate
--        AND vp.EndDate <= @EndDate
--        AND vp.DLCPVotingPeriodID IN (SELECT ov.VotingPeriodID FROM [DLWGVoting].[dbo].[OnlineVoting] ov)

--        IF EXISTS (SELECT * FROM @TempVotingPeriod)
--        BEGIN
--            SET IDENTITY_INSERT [cms].[dbo].[VotingPeriod] ON
--            ALTER TABLE [cms].[dbo].[VotingPeriod] NOCHECK CONSTRAINT [FK_dbo.VotingPeriod_dbo.Meeting_MeetingId]
--            INSERT INTO [cms].[dbo].[VotingPeriod] ("Id","PeriodStart","PeriodEnd","MeetingId","Active","Archived")
--            SELECT @PeriodID, @BeginDate,@EndDate,@MeetingId+1,0,0
--            ALTER TABLE [cms].[dbo].[VotingPeriod] CHECK CONSTRAINT [FK_dbo.VotingPeriod_dbo.Meeting_MeetingId]
--            SET IDENTITY_INSERT [cms].[dbo].[VotingPeriod] OFF

--            INSERT INTO [cms].[dbo].[DocumentVotingLink] ("RevisionId","VotingPeriodId","VotingStarted","VotingEnded","Archived")
--            SELECT tvp.docId,tvp.periodId,tvp.StartDate,tvp.EndDate,0
--            FROM @TempVotingPeriod tvp
--            WHERE tvp.docId IS NOT NULL

--            INSERT INTO @VotingHistoryLink ("DLCPVotingPeriodID","PeriodId")
--            SELECT tvp.DLCPVotingPeriodID,@PeriodID
--            FROM @TempVotingPeriod tvp
--        END

--        SET @MeetingId = @MeetingId + 1
--        SET @PeriodID = @PeriodID + 1
--        DELETE FROM @TempVotingPeriod
--    END

--    INSERT INTO @TempVotingHistory ("movementId","nationId","voteDate","DocVotingId","archived")
--    SELECT ov.SectionID, tnm.newNationId,ov.VoteTime, dl.Id,0
--    FROM [DLWGVoting].[dbo].[OnlineVoting] ov
--    JOIN @TempNationMatching tnm
--    ON ov.NationID = tnm.oldNationId
--    JOIN [DLWGCMDB].[dbo].[VotingPeriod] vp
--    ON ov.VotingPeriodID = vp.DLCPVotingPeriodID
--    JOIN [DLWGCMDB].[dbo].[DLCPRevision] r
--    ON vp.DLCPRevisionID = r.DLCPRevisionID
--    JOIN @VotingHistoryLink vhl
--    ON vhl.DLCPVotingPeriodID=ov.DLCPVotingID
--    JOIN [cms].[dbo].[Revision] rh ON r.DLCPID = rh.DocumentId
--    JOIN [cms].[dbo].[DocumentVotingLink] dl
--    ON rh.Id=dl.RevisionId
--    JOIN [cms].[dbo].[VotingPeriod] nvp ON dl.VotingPeriodId=nvp.Id
--    WHERE rh.RevisionNumber=r.RevisionNumber  AND rh.DocumentId=r.DLCPID AND nvp.Id =vhl.PeriodId


--    INSERT INTO [cms].[dbo].[VotingHistory] ("DocumentVotingId","NationId","MovementId","VoteDate","Archived")
--    SELECT * FROM @TempVotingHistory

--    UPDATE [cms].[dbo].[VotingPeriod] SET MeetingId=7126 WHERE MeetingId=7123

--END

----------------------------------------------------------------------------------------------------------------------------
---- migrate the comment sheet data ----------------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].[CommentSheet]) AND EXISTS  (SELECT * FROM [cms].[dbo].[ChangeProposal])
BEGIN

    DECLARE @CommentSheets TABLE (FileName nvarchar(300),UploadedDate datetime,extension nvarchar(100),originator int, title nvarchar(500),type nvarchar(50),classification int,releasbility int,meeting int,status int,id int,cpId int,mlId int,acceptedDate datetime)
        INSERT INTO @CommentSheets (FileName,UploadedDate,extension,originator,classification,releasbility,meeting,status,id,cpId,mlId,acceptedDate)
    SELECT DISTINCT REVERSE(SUBSTRING(REVERSE(cs.ElectronicDocument),
                           CHARINDEX('.', REVERSE(cs.ElectronicDocument)) + 1, 999)) as FileName,
                cs.DateCreated,
                replace(reverse(left(reverse(cs.ElectronicDocument),charindex('.',reverse(cs.ElectronicDocument),-1))),'.','') as extension,
                cs.OriginatingNationID,cs.SecurityClassification,cs.DistributionCaveat,cs.MeetingID,cs.SubmissionStatusID,cs.DLCPCommentSheetID,cs.DLCPID,ml.MultilinkID,cs.AcceptedDate
        FROM [DLWGCMDB].[dbo].[DLCPCommentSheet] cs
        LEFT JOIN [DLWGCMDB].[dbo].[DLCP] d on cs.DLCPID = d.DLCPID
        LEFT JOIN [DLWGCMDB].[dbo].[MLCommentSheet] ml on cs.DLCPCommentSheetID = ml.DLCPCommentSheetID
        WHERE cs.Active = 1
        AND d.Active = 1

        update @CommentSheets set
        filename = CASE WHEN charindex('\',filename) >0 THEN
                    REVERSE(SUBSTRING(REVERSE(Filename),0,CHARINDEX('\',REVERSE(filename))))
                    ELSE Filename
                    END,
        acceptedDate = CASE WHEN acceptedDate is null THEN CAST('1901-01-01 00:00:00.000' as datetime) ELSE acceptedDate END,
        UploadedDate = CASE WHEN UploadedDate is null THEN CAST('1901-01-01 00:00:00.000' as datetime) ELSE UploadedDate END

        DECLARE @cmdbcsCount int
        SELECT @cmdbcsCount = count(*) from @CommentSheets
        Print cast(@cmdbcsCount as nvarchar(max))+ ' comment sheets to migrate from CMDB...'

    DELETE FROM @CommentSheets WHERE originator not in (SELECT oldNationId FROM @TempNationMatching)

    --Insert Files
    INSERT INTO [cms].[dbo].[File](Name,UploadedDate,[Type_Id],cmdbid,Archived)
        SELECT d.[FileName],d.UploadedDate,t.Id,d.id,0
            FROM @CommentSheets d
            LEFT JOIN [cms].[dbo].[FileType] t on d.extension = t.extension
            WHERE d.FileName != ''
            AND t.id is not null


    --A document
     INSERT INTO [cms].[dbo].[Document](Originator_Id,Title,[Type_Id],cmdbid,Archived,DocumentNumberBase)
        SELECT n.newNationId,
            LTRIM(RTRIM(d.FileName)),
            7,d.id,0,LTRIM(RTRIM(d.FileName))
            FROM @CommentSheets d
            LEFT JOIN @TempNationMatching n on d.originator = n.oldNationId

    --Insert CommentSheet
    INSERT INTO [cms].[dbo].[CommentSheet](id,ChangeProposal_Id,ChangeProposalGroupBase_Id)
        SELECT d.id,
                CASE WHEN cs.mlId is null THEN cp.Id ELSE NULL END,
                cg.Id
            FROM @CommentSheets cs
            LEFT JOIN [cms].[dbo].[Document] d on cs.id = d.cmdbid
            LEFT JOIN [cms].[dbo].[ChangeProposal] cp on cs.cpId = cp.cmdbid
            LEFT JOIN [cms].[dbo].[ChangeProposalGroup] cg on cs.mlId = cg.cmdbid


    DECLARE @commentSheetMigratedCount INT
    SELECT @commentSheetMigratedCount = count(*) FROM [cms].[dbo].[CommentSheet]
    Print cast(@commentSheetMigratedCount as nvarchar(max)) + ' comment sheets migrated'

    --Insert Revision

    INSERT INTO [cms].[dbo].[Revision](Classification_Id,Releasability_Id,RevisionNumber,Meeting_Id,Document_Id,[DraftFile_Id],[Status],ApprovedDate,Archived)
        SELECT
            CASE WHEN cm.NewClassificationId is null THEN 1 ELSE cm.NewClassificationId END,
            CASE WHEN rm.NewReleasabilityId is null THEN 5 ELSE rm.NewReleasabilityId END,
            0,d.meeting
            ,nd.id
            ,f.Id
            ,s.NewStatusId
            ,d.UploadedDate,
            0
            FROM @CommentSheets d
            LEFT JOIN @ReleasabilityMatcher rm on d.releasbility = rm.OldReleasabilityId
            LEFT JOIN @ClassificationMatcher cm on d.classification = cm.OldClassificationId
            LEFT JOIN [cms].[dbo].[Document] nd on d.id = nd.cmdbid
            LEFT JOIN [cms].[dbo].[File] f on d.id = f.cmdbid
            LEFT JOIN @FileStatusMatcher s on d.status = s.OldStatusId


    --clean migration columns to prevent collisisons
    UPDATE [cms].[dbo].[document]
        SET cmdbid = null
    UPDATE [cms].[dbo].[file]
        SET cmdbid = null


END



-------------------------------------------------------------------------------------------------------------------------
-- Migrate Papers, Documents and Presentation----------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM [cms].[dbo].Paper)
BEGIN
    --Gather documents from CMDB
    DECLARE @CMDBDocuments TABLE (FileName nvarchar(300),UploadedDate datetime,extension nvarchar(100),originator int, title nvarchar(500),type nvarchar(50),classification int,releasbility int,meeting int,status int,id int)
    INSERT INTO @CMDBDocuments (FileName,UploadedDate,extension,originator,title,type,classification,releasbility,meeting,status,id)
    SELECT REVERSE(SUBSTRING(REVERSE(FileName),
                           CHARINDEX('.', REVERSE(FileName)) + 1, 999)) as FileName,
                d.DateCreated,
                replace(reverse(left(reverse(Filename),charindex('.',reverse(Filename),-1))),'.','') as extension,
                d.SubmittingNation,d.DocumentTitle,d.DocumentType,d.SecurityClassificationID,d.ReleasabilityID,d.MeetingID,d.SubmissionStatusID,d.DocumentID
        FROM [DLWGCMDB].[dbo].[Document] d
        WHERE active = 1

        update @cmdbdocuments set
        filename = CASE WHEN charindex('\',filename) >0 THEN
                    REVERSE(SUBSTRING(REVERSE(Filename),0,CHARINDEX('\',REVERSE(filename))))
                    ELSE Filename
                    END

    DECLARE @cmdbDocumentCount INT
        SELECT @cmdbDocumentCount = count(*) FROM @CMDBDocuments

        print cast(@cmdbDocumentCount as nvarchar(max)) + ' papers to insert from the CMDB...'

        --ensure documents where an originator match hasn't been found is not added to cms
    DELETE FROM @CMDBDocuments WHERE originator not in (SELECT oldNationId FROM @TempNationMatching)
    --Insert into file

    INSERT INTO [cms].[dbo].[File](Name,UploadedDate,[Type_Id],cmdbid,Archived)
        SELECT d.[FileName],d.UploadedDate,t.Id,d.id,0
            FROM @CMDBDocuments d
            LEFT JOIN [cms].[dbo].[FileType] t on d.extension = t.extension
            WHERE d.FileName != ''
            AND t.id is not null


    --A document

     INSERT INTO [cms].[dbo].[Document](Originator_Id,Title,[Type_Id],cmdbid,Archived,DocumentNumberBase)
        SELECT n.newNationId,
            LTRIM(RTRIM(d.title)),
            t.Id,d.id,0,LTRIM(RTRIM(d.title))
            FROM @CMDBDocuments d
            LEFT JOIN @TempNationMatching n on d.originator = n.oldNationId
            LEFT JOIN [cms].[dbo].[DocumentType] t on d.type = t.Name

    --A paper

    INSERT INTO [cms].[dbo].[Paper](Id)
        SELECT nd.id
            FROM @CMDBDocuments d
            LEFT JOIN [cms].[dbo].[Document] nd on d.id = nd.cmdbid

    DECLARE @cmsDocumentCount INT
    SELECT @cmsDocumentCount = count(*) from [cms].[dbo].[Paper]

    PRINT cast(@cmsDocumentCount as nvarchar(max)) + ' papers migrated into CMS'


-- A revision
   INSERT INTO [cms].[dbo].[Revision](Classification_Id,Releasability_Id,RevisionNumber,Meeting_Id,Document_Id,[DraftFile_Id],[Status],ApprovedDate,Archived)
        SELECT
            CASE WHEN cm.NewClassificationId is null THEN 1 ELSE cm.NewClassificationId END,
            CASE WHEN rm.NewReleasabilityId is null THEN 5 ELSE rm.NewReleasabilityId END,
            0,d.meeting
            ,nd.id
            ,f.Id,
            s.NewStatusId,
            CASE WHEN s.NewStatusId = 0 OR s.NewStatusId = 1 THEN NULL ELSE d.UploadedDate END,
            0
            FROM @CMDBDocuments d
            LEFT JOIN @ReleasabilityMatcher rm on d.releasbility = rm.OldReleasabilityId
            LEFT JOIN @ClassificationMatcher cm on d.classification = cm.OldClassificationId
            LEFT JOIN [cms].[dbo].[Document] nd on d.id = nd.cmdbid
            LEFT JOIN [cms].[dbo].[File] f on d.id = f.cmdbid
            LEFT JOIN @FileStatusMatcher s on d.status = s.OldStatusId

    -- Update Notes to be Documents
    DECLARE @notesCount INT
    SELECT @notesCount = COUNT(*)
        FROM [cms].[dbo].[Document]
        WHERE [Type_Id] = 4; -- 4 = Note
    PRINT 'Converting ' + CAST(@notesCount as NVARCHAR(MAX)) + ' Notes to Document...';

    UPDATE [cms].[dbo].[Document]
        SET [Type_Id] = 3 -- 3 = Document
        WHERE [Type_Id] = 4; -- 4 = Note
    PRINT 'Done';

    -- Delete Note DocumentType (only needed during migration from CMDB)
    PRINT 'Deleting Note DocumentType...';
    DELETE FROM [cms].[dbo].[DocumentType]
        WHERE [Id] = 4; -- 4 = Note
    PRINT 'Done';

    -- Trim document number from title (WP, IP and PT only)
    PRINT 'Splitting document numbers from titles...';

    UPDATE [cms].[dbo].[Document]
    SET DocumentNumberBase = LEFT([Title], 12), -- Left 12 = Document Number
        Title = SUBSTRING(Title, 14, LEN(Title)) -- 14 = Document Title
    WHERE [Type_Id] = 1 -- Working Papers
        OR [Type_Id] = 2 -- Information Papers
        OR [Type_Id] = 5; -- Presentations

    PRINT 'Done';

    -- Set document number to null for documents which are Document type
    PRINT 'Setting DocumentNumberBase to NULL for documents with Document type...'

    UPDATE [cms].[dbo].[Document]
    SET DocumentNumberBase = NULL
    WHERE [Type_Id] = 3; -- 3 = Document

    --clean migration columns to prevent collisisons
    UPDATE [cms].[dbo].[document]
        SET cmdbid = null
    UPDATE [cms].[dbo].[file]
        SET cmdbid = null
END

END TRY
BEGIN CATCH
Print 'Error - ' + Error_Message()


END CATCH

Print 'Removing temporary migration columns...'

ALTER TABLE [cms].[dbo].[File]
    DROP COLUMN cmdbId

ALTER TABLE [cms].[dbo].[Document]
    DROP COLUMN cmdbId

ALTER TABLE [cms].[dbo].[ChangeProposalGroup]
    DROP COLUMN cmdbid

ALTER TABLE [cms].[dbo].[ChangeProposal]
    DROP COLUMN cmdbid

ALTER TABLE [cms].[dbo].[Revision]
    DROP COLUMN cmdbid
SET NOCOUNT OFF
Print 'Migration completed'
