USE [CMS]
GO
SET IDENTITY_INSERT [dbo].[User] ON

GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (4, N'Green', N'Simon', N'borwell Ltd', N'Software Engineer', N'simon@borwell.com', N'simon.green@borwell.com', N'441684377980', NULL, NULL, N'Malvern', N'WR14 3SZ', N'Worcestershire', 28, 1, N'ed04451d-0b1a-4e58-98cc-d7ac0ff631dc', NULL, 1, 0, 28, 3, NULL, NULL, N'Unit 32', N'Malvern Hills Science Park', N'Geraldine Road')
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (35, N'Newman', N'Ben', N'borwell Ltd.', N'Software Engineer', N'ben.newman@borwell.com', NULL, N'441684377980', NULL, NULL, N'Malvern', N'WR14 3SZ', N'Worcestershire', 28, 1, N'6ebeef14-9450-4cd7-98a1-685c269bbc39', NULL, 1, 0, 28, 3, NULL, NULL, N'Unit 32', N'Malvern Hills Science Park', N'Geraldine Road')
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (36, N'Mathieson', N'George', N'borwell Ltd.', N'Software Engineer', N'george.mathieson@borwell.com', NULL, N'441684377980', NULL, NULL, N'Malvern', N'WR14 3SZ', N'Worcestershire', 28, 1, N'd4d6eb88-b477-4f0c-b11f-9f37be467cd7', NULL, 1, 0, 28, 3, NULL, NULL, N'Unit 32', N'Malvern Hills Science Park', N'Geraldine Road')
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (38, N'Harker', N'Oliver', N'borwell Ltd.', N'Software Engineer', N'oliver.harker@borwell.com', NULL, N'441684377980', NULL, NULL, N'Malvern', N'WR14 3SZ', N'Worcestershire', 28, 1, N'3323878c-61cc-42e0-9303-bfc01a813354', NULL, 1, 0, 28, 3, NULL, NULL, N'Unit 32', N'Malvern Hills Science Park', N'Geraldine Road')
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (39, N'Stylianou', N'Chris', N'borwell Ltd.', N'Software Engineer', N'chris@borwell.com', NULL, N'441684377980', NULL, NULL, N'Malvern', N'WR14 3SZ', N'Worcestershire', 28, 1, N'548096fe-01f3-485b-9736-397fd2b3c393', NULL, 1, 0, 28, 3, NULL, NULL, N'Unit 32', N'Malvern Hills Science Park', N'Geraldine Road')
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (40, N'SuperUser', N'New', N'NHQC3S', N'Staff Officer TDL', N'kernchen.andreas@hq.nato.int', N'andreaskernchen@yahoo.de', N'3227075433', N'254 5433', NULL, N'Brussels', N'B-1110', NULL, 2, 41, N'725339ed-04a2-4693-a18c-0235e56e71f6', NULL, 1, 0, 3, 2, 0, 308, N'NHQC3S', N'NATO HQ', N'Boulevard Leopold III')
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (41, N'Germanho', N'Dieter', N'BAAINBw', N'Boss of TDL', N'zsfgzsdgfsfg@zsdfgsfgwer-344uity.jh', N'kernchen.andreas@hq.nato.int', N'0245254152', NULL, NULL, N'Lahnstein', N'52511', NULL, 10, 41, N'ffe679ec-0bde-4b5d-8d53-51cf808eecc2', NULL, 0, 0, 10, 0, NULL, NULL, N'Deines Bruchmüller Kaserne', N'Hermsdorfer Str. 2', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (42, N'Germanuse', N'Ralf', N'BAAINBw', N'SO TDL', N'sadfgasdfg@sdffr34xcgbsdfg-455.cp', N'kernchen.andreas@hq.nato.int', N'0215465214581', N' Bw 4401-7090', NULL, N'Lahnstein', N'52511', NULL, 10, 43, N'596a687b-97fc-4954-bde0-487a920a198c', NULL, 0, 0, 10, 0, NULL, NULL, N'Deines Bruchmüller Kaserne', N'Hermsdorfer Str. 2', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (43, N'Indiaho', N'Dangar', N'MoD India', N'Chief of TDL India', N'aefasegf@234963-zxfgdzfgdsfg.sdfgsdfg.gq', N'kernchen.andreas@hq.nato.int', N'326584789', NULL, NULL, N'Mumbai', N'IN-568932', NULL, 98, 1, N'2ef36abe-3939-453b-86dd-6a19f96df2ac', NULL, 0, 0, 98, 1, 1, NULL, N'MoD Bldg', N'Test Street', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (45, N'Indiaho', N'Dangar', N'MoD India', N'Chief of TDL India', N'zsDgfSDgfasgr@zsdgfrgliaxpo.nq', N'kernchen.andreas@hq.nato.int', N'326584789', NULL, NULL, N'Mumbai', N'IN-568932', NULL, 98, 1, N'9af2e42b-8600-463e-a74f-67be0b9f021d', NULL, 0, 0, 98, 1, 1, NULL, N'MoD Bldg', N'Test Street', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (46, N'IndiaUse', N'Radjif', N'1st Artillery Btln', N'SO TDL', N'sdgfsdfg23-1231@sdsdxd-8876249kjuiwsvl.ml', N'kernchen.andreas@hq.nato.int', N'652568196914', NULL, NULL, N'New Dehli', N'IN-598712', NULL, 98, 50, N'40cfd5d7-cb5f-4824-9c20-d945378005cf', NULL, 0, 0, 98, 0, NULL, NULL, N'1st Bangbuilding', N'Powderstreet 10', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (47, N'BCIDMG', N'Richard', N'BCID CaT Support Staff', N'SO BCID', N'unptifrtz@bcisdsdd.com', N'kernchen.andreas@hq.nato.int', N'3227075433', NULL, NULL, N'Brussels', N'B-1110', N'Flanders', 3, 63, N'16978779-08ab-45c1-9be5-b2465a376308', NULL, 0, 0, 3, 2, 0, 325, N'NHQC3S', N'NATO HQ', N'Boulevard Leopold III')
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (48, N'FFTMG', N'Rick', N'FFT CaT Support Staff', N'Chief Nav/Ident', N'sdfgzsgfsgf@dfffterrpll.lo', N'kernchen.andreas@hq.nato.int', N'658489556315', NULL, NULL, N'Brussels', N'B-1110', NULL, 28, 1, N'0a59a194-4a8e-4d40-829b-ab67a48803b4', NULL, 0, 0, 3, 2, 1, 324, N'NHQC3S', N'NATO HQ', N'Boulevard Leopold III')
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (49, N'USAHo', N'Dough', N'DISA', N'Chief TDL NATO', N'szfgsdrgtsdrghsehfdf@ererljkqqaswdf.fd', N'kernchen.andreas@hq.nato.int', N'3265418158811', NULL, NULL, N'Washington', N'VA658458', NULL, 29, 1, N'506811eb-14fc-4f77-bb20-934418dff1b0', NULL, 0, 0, 29, 1, 1, NULL, N'Crossover Building', N'1819 Greenfield Ave', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (50, N'USAUSE', N'Ruthard', N'2nd Armed Div', N'So BCID', N'zdfgzdfgzdgf@sdgfasgfhgh-567784.fz', N'kernchen.andreas@hq.nato.int', N'189458995945816', NULL, NULL, N'Mahooney Town', N'WA25654847', NULL, 29, 51, N'2af836e1-94b3-46a2-9088-2b5c20679a1d', NULL, 0, 0, 29, 0, NULL, NULL, N'Tank Street', N'Turret Bldg', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (51, N'JoeBlo', N'Gustav', N'Allied Command Operations', N'Chief C2 TDL', N'xfdgzdfgdgf@sdgfsdrgfrg.lq', N'kernchen.andreas@hq.nato.int', N'3265444621', NULL, NULL, N'SHAPE', N'7010', NULL, 19, 45, NULL, N'8vW0v18UDEKudqnrm+UEoQ==', 0, 0, 3, 2, 0, NULL, N'Building 100', N'SHAPE', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (52, N'Albert', N'Denis', N'MoD', N'Armament Directory', N'adafff-tt@albb.aa', N'ribeiro.pedro@hq.nato.int', N'0099343434345', NULL, NULL, N'Tirana', N'1111', NULL, 2, 25, N'e1c1e50c-3875-4cb1-855a-f61e64349e17', NULL, 0, 0, 2, 1, 1, NULL, N'tiranas street', N'33', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (53, N'Reid', N'Josuse', N'Chod', N'Army Specialist', N'eex99-a@exer.aa', N'ribeiro.pedro@hq.nato.int', N'0099343434355', NULL, NULL, N'Limasol', N'9900', NULL, 2, 6, N'34fdea47-4246-48cc-b098-deab3411e3fb', NULL, 0, 0, 2, 0, NULL, NULL, N'Newcoming street', N'111', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (59, N'BLOSMG', N'Regrald', N'BLOS Comms Support Staff', N'Chief BLOS', N'sdfzsdfgsrgfasrg@sefsrtgasdf.lh', N'kernchen.andreas@hq.nato.int', N'32658945845', NULL, NULL, N'Brussels', N'B-1110', NULL, 19, 1, N'2957ee4d-f73e-4be6-9e99-969249e21767', NULL, 0, 0, 3, 2, 1, 317, N'NHQC3S', N'NATO HQ', N'Boulevard Leopold III')
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (60, N'AgencHo', N'Dama', N'Allied Command Transformation', N'manager TDLs', N'damian.tt@actact.tt', N'ribeiro.pedro@hq.nato.int', N'032727009911', NULL, N'032727009919', N'Brussels', N'1111', NULL, 33, 49, N'fcc4d3c3-474a-4b56-92cd-5643b58a10ab', NULL, 0, 0, 3, 2, 1, NULL, N'Brussels street', N'99', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (61, N'AgencHo', N'Dora', N'Allied Command Transformation', N'Head development', N'actact.tt@aacctt.tt', N'ribeiro.pedro@hq.nato.int', N'0032990902859757', NULL, N'0032990902859700', N'Brussels', N'9900', NULL, 5, 2, N'd79f83aa-eee1-489c-8414-673d7d5d9dbc', NULL, 0, 0, 3, 2, 1, NULL, N'Brussels street', N'11', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (62, N'AcotestHo', N'Daniel', N'Allied Command Operations', N'DLMC', N'shasha.aco@acacac.tt', N'ribeiro.pedro@hq.nato.int', N'003295959327758', NULL, N'003295959327799', N'Mons', N'9901', NULL, 7, 15, N'79a79938-e221-4709-a166-e2c78151d85e', NULL, 0, 0, 3, 2, 0, NULL, N'Mons Street', N'99', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (63, N'Nhqho', N'Dani', N'CaP/1 CIS Support Staff', N'Staff in TDL area', N'isbisb.c3@ims.tt', N'ribeiro.pedro@hq.nato.int', N'003121213444', NULL, N'003121213400', N'Brussels', N'9901', NULL, 12, 1, N'c6066f95-f9cb-42c8-8aa8-f582f1eb5964', NULL, 0, 0, 3, 2, 1, 307, N'Supportstaff Avenue', N'99', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (64, N'DNKHO', N'Ditsche', N'MoD Denmark', N'Chief TDL', N'rrgarfafasfaf@arferfgergbjg.kd', N'andreaskernchen@yahoo.de', N'35252488155', NULL, NULL, N'Kopennhagen', N'dk-345345', NULL, 7, 63, NULL, NULL, 0, 0, 7, 0, NULL, NULL, N'Here and There', N'Humptitu', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (65, N'Reincke', N'Dirk', N'XML Support Staff', N'SO/Operations', N'reincke.dirk@hq.nato.int', NULL, N'3227075129', NULL, NULL, N'Brussels', N'1100', NULL, 19, 63, N'0171ca81-ddb7-4ca9-8351-ec1db59a1dca', NULL, 0, 0, 3, 2, 0, 311, N'Boulevard Leopold III, 39', NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (66, N'Explore', N'Rudi', N'SpA CaT Support Staff', N'SO Explorer', N'ASDfsdfasdf@asdfasdf.lp', N'kernchen.andreas@hq.naot.int', N'3227075433', NULL, NULL, N'Brussels', N'B-1110', NULL, 10, 52, NULL, N'H3gum8GCUEij6OP2mUNEQw==', 0, 0, 3, 2, 0, 330, N'NHQC3S', N'NATO HQ', N'Boulevard Leopold III')
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (67, N'Explorer', N'Norbert', N'SpA CaT Support Staff', N'SO Explorer', N'sdfzdfgzdfgzdfgdzfg@asfesrgtwerlas.we', N'kernchen.andreas@hq.nato.int', N'3227075433', NULL, NULL, N'Brussels', N'B-1110', NULL, 10, 52, N'0bc7c1ec-99fe-4d09-8ff3-bfcb620bd5ad', NULL, 0, 0, 3, 2, 0, 330, N'NHQC3S', N'NATO HQ', N'Boulevard Leopold III')
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (68, N'Smith', N'John', N'borwell Ltd.', N'Tester', N'szfgzsrgfsdrgrgrg@asdfadfadf.rx', N'kernchen.andreas@hq.nato.int', N'441684377980', NULL, NULL, N'Malvern', N'WR14 3SZ', N'Worcestershire', 28, 1, N'd9539ad7-977e-444b-9902-c7ecd17f4183', NULL, 0, 0, 28, 3, NULL, NULL, N'Malvern Hills Science Park', N'Unit 32', N'Geraldine Road')
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (74, N'XMLSHO', N'Dieter', N'XML Support Staff', N'SO XML', N'asdadsfasfdadsfd@aefdawefd.tx', N'kernchen.andreas@yahoo.de', N'32278678', NULL, NULL, N'Brusaselks', N'3423432', NULL, 6, 52, NULL, NULL, 0, 0, 6, 2, 0, NULL, N'Test', NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (75, N'MTFMG', N'Rudi', N'MTF CaT Support Staff', N'SO MTF', N'sdfgsdrgxdtgh.sdtghsdtgh@dfgdghdth.cq', N'kocabas.fahri@hq.nato.int', N'3227075487687', NULL, NULL, N'bru', N'545865', NULL, 14, 45, N'3f5e9ab4-97ea-4f74-abb1-dcebf741df43', NULL, 0, 0, 43, 2, 0, 318, N'twest', NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (76, N'ADMI', N'Norbert', N'NAVWAR CaT Support Staff', N'So Admin', N'sdfsdfaasrgfasdrgt@sdtwart.rr', N'kernchen.andreas@hq.nato.int', N'63258621855', NULL, NULL, N'Test', N'w3452345', NULL, 29, 58, NULL, N'jsV/tmuy4E6zVeHUH+uqOg==', 0, 0, 9, 2, 0, 327, N'Test', NULL, NULL)
GO
SET IDENTITY_INSERT [dbo].[User] OFF
GO
SET IDENTITY_INSERT [dbo].[Account] ON

GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (1, 1, 3, 4, 3, 0, 1, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (47, 1, 3, 35, 3, 0, 1, 1, 0, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (48, 1, 3, 36, 3, 0, 1, 1, 0, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (50, 1, 3, 38, 3, 0, 1, 1, 0, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (51, 1, 3, 39, 3, 0, 1, 1, 0, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (52, 1, 3, 40, 3, 0, 1, 1, 0, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (53, 2, 3, 41, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (54, 3, 3, 42, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (55, 2, 3, 43, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (56, 2, 3, 45, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (57, 3, 3, 46, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (58, 1, 28, 47, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (59, 1, 27, 48, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (60, 2, 28, 49, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (61, 3, 28, 50, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (62, 2, 27, 51, 2, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (63, 2, 3, 52, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (64, 3, 3, 53, 3, 0, 1, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (70, 1, 20, 59, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (71, 2, 3, 60, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (72, 2, 3, 61, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (73, 2, 3, 62, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (74, 1, 11, 63, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (75, 2, 3, 63, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (76, 2, 3, 64, 0, 0, 0, 0, 1, N'Test')
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (77, 2, 3, 49, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (78, 1, 14, 65, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (79, 2, 14, 52, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (80, 1, 33, 66, 2, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (81, 1, 33, 67, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (82, 3, 14, 40, 0, 0, 0, 0, 1, N'staff officer')
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (83, 1, 14, 4, 3, 0, 1, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (84, 1, 15, 4, 3, 0, 1, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (85, 2, 3, 68, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (87, 1, 14, 74, 1, 0, 0, 0, 1, N'test')
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (88, 3, 20, 40, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (89, 1, 21, 75, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (90, 3, 3, 75, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (91, 1, 30, 76, 2, 0, 0, 1, 1, NULL)
GO
SET IDENTITY_INSERT [dbo].[Account] OFF
GO
