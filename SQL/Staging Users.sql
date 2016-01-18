USE [CMS]
GO
SET IDENTITY_INSERT [dbo].[User] ON

GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (4, N'Green', N'Simon', N'borwell Ltd', N'Software Engineer', N'simon@borwell.com', N'simon.green@borwell.com', N'441684377980', NULL, NULL, N'Malvern', N'WR14 3SZ', N'Worcestershire', 28, 1, N'ed04451d-0b1a-4e58-98cc-d7ac0ff631dc', NULL, 0, 0, 28, 3, NULL, 308, N'Unit 32', N'Malvern Hills Science Park', N'Geraldine Road', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (35, N'Newman', N'Ben', N'borwell Ltd.', N'Software Engineer', N'ben.newman@borwell.com', NULL, N'441684377980', NULL, NULL, N'Malvern', N'WR14 3SZ', N'Worcestershire', 28, 1, N'6ebeef14-9450-4cd7-98a1-685c269bbc39', NULL, 1, 0, 28, 3, NULL, NULL, N'Unit 32', N'Malvern Hills Science Park', N'Geraldine Road', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (36, N'Mathieson', N'George', N'borwell Ltd.', N'Software Engineer', N'george.mathieson@borwell.com', NULL, N'441684377980', NULL, NULL, N'Malvern', N'WR14 3SZ', N'Worcestershire', 28, 1, N'd4d6eb88-b477-4f0c-b11f-9f37be467cd7', NULL, 1, 0, 28, 3, NULL, NULL, N'Unit 32', N'Malvern Hills Science Park', N'Geraldine Road', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (38, N'Harker', N'Oliver', N'borwell Ltd.', N'Software Engineer', N'oliver.harker@borwell.com', NULL, N'441684377980', NULL, NULL, N'Malvern', N'WR14 3SZ', N'Worcestershire', 28, 1, N'3323878c-61cc-42e0-9303-bfc01a813354', NULL, 1, 0, 28, 3, NULL, NULL, N'Unit 32', N'Malvern Hills Science Park', N'Geraldine Road', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (39, N'Stylianou', N'Chris', N'borwell Ltd.', N'Software Engineer', N'chris@borwell.com', NULL, N'441684377980', NULL, NULL, N'Malvern', N'WR14 3SZ', N'Worcestershire', 28, 1, N'548096fe-01f3-485b-9736-397fd2b3c393', NULL, 1, 0, 28, 3, NULL, NULL, N'Unit 32', N'Malvern Hills Science Park', N'Geraldine Road', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (40, N'SuperUser', N'New', N'NHQC3S', N'Staff Officer TDL', N'kernchen.andreas@hq.nato.int', N'andreaskernchen@yahoo.de', N'3227075433', N'254 5433', NULL, N'Brussels', N'B-1110', NULL, 2, 41, N'058f595c-76d0-467b-80e9-342378c785b3', NULL, 1, 0, 3, 2, 0, 308, N'NHQC3S', N'NATO HQ', N'Boulevard Leopold III', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (41, N'Straicker', N'Johan', N'MTF CaT Support Staff', N'SO MTF', N'mtf@grpmgr.zx', N'kernchen.andreas@hq.nato.int', N'3227075433', NULL, NULL, N'Brussels', N'B-1110', NULL, 20, 63, N'ae90004c-3061-4bf9-b812-9f4bf2e3102c', NULL, 0, 0, 3, 2, 0, 318, N'NHQC3S', N'NATO HQ', N'Boulevard Leopold III', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (42, N'Forian', N'Albert', N'FFT CaT Support Staff', N'SO FFT', N'fft@grpmgr.zx', N'kernchen.andreas@hq.nato.int', N'3227075433', NULL, NULL, N'Brussels', N'B-1110', NULL, 3, 65, N'4aa9eb63-79aa-4b87-b332-e27831e5a2a8', NULL, 0, 0, 3, 2, 0, 324, N'NHQC3S', N'NATO HQ', N'Boulevard Leopold III', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (43, N'Kaiser', N'Peter', N'BAAINBw', N'Chief TDL', N'deu@hod.zx', N'kernchen.andreas@hq.nato.int', N'492651154874', NULL, NULL, N'Pertersdorf', N'D-54545', NULL, 10, 63, N'461ad3b6-8fb1-4a48-a627-cfd22661d8ac', NULL, 0, 0, 10, 1, 0, NULL, N'Die Kaserne', N'Dorfstr. 10', NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (44, N'Montag', N'Dieter', N'FüUStZg', N'SO MTF', N'DEU@user.zx', N'kernchen.andreas@hq.nato.int', N'492651158786', NULL, NULL, N'Cerbdorf', N'D-65895', NULL, 10, 42, N'10a29021-71f0-4572-b42d-d642d60b66f3', NULL, 0, 0, 10, 1, 0, NULL, N'Andersbaracke', N'Am Rhein', NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (45, N'Bakisch', N'Pjotr', N'MoD Sofia', N'Chief TDL', N'TDLBGR@hod.zx', N'kernchen.andreas@hq.nato.int', N'359123456', NULL, NULL, N'Sofia', N'BG-12345', NULL, 4, 63, N'9c4f5741-424f-482d-936f-61f41b3122d9', NULL, 0, 0, 4, 1, 0, NULL, N'MoD Building', N'Sofia Street', NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (46, N'Testratur', N'Rudolfo', N'OPS Centre', N'SO TDL BGR', N'TDLBGR@user.zx', N'kernchen.andreas@hq.nato.int', N'359654321', NULL, NULL, N'Dobric', N'BG-98751', NULL, 4, 1, N'5a80fd74-38fc-4733-96fd-1da146c67808', NULL, 0, 0, 4, 1, 1, NULL, N'Army-Kaserne', N'Sofia Street 10', NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (47, N'Class', N'First', N'MOD', N'TestUser', N'TDLLVA@user.zx', N'kernchen.andreas@hq.nato.int', N'046215874', NULL, NULL, N'Riga', N'LV-26521', NULL, 16, 61, N'2c5ac367-4804-4e74-8ea8-4a742753bf64', NULL, 0, 0, 16, 1, 0, NULL, N'MoD Building', N'Riga str', NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (48, N'Fischer', N'Man', N'MoD Riga', N'Chief TDL', N'TDLLVA@hod.zx', N'kernchen.andreas@hq.nato.int', N'045987512', NULL, NULL, N'Riga', N'LV-2565', NULL, 16, 41, N'c7868c85-23de-4608-a7d3-760a10df3a26', NULL, 0, 0, 16, 1, 0, NULL, N'Balitc Barracks', N'Baltic Street', NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (49, N'Avazes', N'Ders', N'MoD Tallin', N'SO TDL', N'TDLEST@user.zx', N'kernchen.andreas@hq.nato.int', N'04698754125', NULL, NULL, N'Tallin', N'EST-58945', NULL, 8, 41, N'eec6da79-bf8e-46a8-8182-5a7c6d583eb5', NULL, 0, 0, 8, 1, 0, NULL, N'Bight Building', N'Revalstreet', NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (50, N'Umor', N'Armo', N'MoD', N'Chief TDL', N'TDLAUS@hod.zx', N'kernchen.andreas@hq.nato.int', N'0256484751', NULL, NULL, N'Canberra', N'AUS-23265', NULL, 30, 41, N'244c2911-8991-43b8-b32c-d230958c3cb2', NULL, 0, 0, 30, 1, 0, NULL, N'Ayers Rock', N'Sydney Road', NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (56, N'Nottingwood', N'Denis', N'NHQ Support Staff', N'Member iHub', N'member@ihub.zx', N'kernchen.andreas@hq.nato.int', N'3227075422', NULL, NULL, N'Brussels', N'B-1110', NULL, 28, 1, N'b91fb4de-6e9c-45a9-97db-f4cf966b3012', NULL, 0, 0, 3, 2, 1, 344, N'NHQC3S', N'NATO HQ', N'Boulevard Leopold III', 4)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (57, N'mh', N'j,bh', N'Data Link Support Staff', N'jkf', N'ghd@dfhhdtg.zx', N'kernchen.andreas@hq.nato.int', N'3227075433', NULL, NULL, N'Brussels', N'b', NULL, 15, 37, NULL, NULL, 0, 0, 5, 2, 0, 308, N'kl', N'gh', NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (58, N'Strabbel', N'Babbel', N'C3S Support Staff', N'C3Board Corodinator', N'c3B@grpmgr.zx', N'kernchen.andreas@hq.nato.int', N'3227075478', NULL, NULL, N'Brussels', N'B-1110', NULL, 5, 41, N'023bd3ce-239f-4530-b751-a6e64d1981bb', NULL, 0, 0, 3, 2, 0, 300, N'NHQC3S', N'NATO HQ', N'Boulevard Leopold III', 4)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (59, N'Blogger', N'Dager', N'CaP/1 CIS Support Staff', N'Secretary CIS CaP', N'cap1@mgr.zx', N'kernchen.andreas@hq.nato.int', N'3227073454', NULL, NULL, N'Brussels', N'B-1110', NULL, 7, 63, N'e6452ffb-850e-4a86-b38b-54af4b6c22cb', NULL, 0, 0, 3, 2, 0, 307, N'NHQC3S', N'NATO HQ', NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (60, N'Kabart', N'Danib', N'CaP/2 Nav/Ident Support Staff', N'Secretary Nav/Ident CaP', N'cap2@mgr.zx', N'kernchen.andreas@hq.nato.int', N'3227075632', NULL, NULL, N'Brussels', N'B-1110', NULL, 9, 63, N'007d4df1-55c4-4af6-bdfc-5104bbff84c6', NULL, 0, 0, 3, 2, 0, 323, N'NHQC3S', N'NATO HQ', NULL, 4)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (61, N'van Haperen', N'Julie', N'VH2 Ltd', N'GBR TDL CaT delegate', N'julie@vh2ltd.com', N'julie@vh2ltd.com', N'447887603679', NULL, NULL, N'Marlborough', N'SN8 3PN', N'Wiltshire', 28, 2, N'c5813cae-0bd1-418d-b050-8bfbbe8f9c5e', NULL, 0, 0, 28, 1, 1, NULL, N'26 Fairfield', N'Great Bedwyn', NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (62, N'Daniels', N'Jack', N'TDL Test Office', N'CMS Tester', N'tdlgbr@user.zx', N'kernchen.andreas@hq.nato.int', N'3227075433', NULL, NULL, N'Brightwell Cum Sotwell', N'OX10 0RL', NULL, 28, 48, N'6d1a2e18-d174-4174-8107-56a6bee68a49', NULL, 0, 0, 28, 1, 0, NULL, N'Kernchen Caslte', N'4, Monks Mead', NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (63, N'Vos', N'Patrick', N'NHQ Support Staff', N'Chief iHub', N'vos.patrick@hq.nato.int', N'kernchen.andreas@hq.nato.int', N'3227075396', NULL, NULL, N'Brussels', N'B-1000', NULL, 3, 12, N'92ff44ac-da65-49cd-938a-8a42532d66d4', NULL, 0, 0, 3, 2, 0, 344, N'nhqc3S', NULL, NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (64, N'General', N'Secretary', N'SecGen Support Staff', N'SO Sec Gen', N'secgen@supp.zx', N'kernchen.andreas@hq.nato.int', N'3227070001', NULL, NULL, N'Brussels', N'B-1110', NULL, 7, 1, N'a8f281b8-4101-4e8d-92f6-eaff6c19d75a', NULL, 0, 0, 3, 2, 1, 347, N'NATO', NULL, NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (65, N'Battelgroup', N'TesT', N'WECDIS CaT Support Staff', N'SO battlegroup', N'Battlegroup@mgr.zx', N'bartholome.benny@hq.nato.int', N'3227075294', NULL, NULL, N'Brusels', N'1110', NULL, 3, 45, N'b7212d37-623f-491c-a670-ecca2473d972', NULL, 0, 0, 3, 2, 0, 328, N'IMS', N'NATO HQ', N'Boulevard Leopold III', 6)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (66, N'Bust', N'Blog', N'MoD Montenegro', N'Chief MON Battlegroup', N'Battlegtroup@MON.zx', N'bartholome.benny@hq.nato.int', N'3227075294', NULL, NULL, N'Montenegro', N'1234', NULL, 49, 50, N'4ecf2d81-21d3-4568-9878-45e066ebaf3c', NULL, 0, 0, 49, 1, 0, NULL, N'Montenegro', NULL, NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (67, N'Busy', N'Very', N'Allied Command Operations', N'Chief TDLMS', N'TDLACO@hod.zx', N'andreaskernchen@yahoo.de', N'3265444621', NULL, NULL, N'SHAPE', N'B-7010', NULL, 26, 42, N'92ae20d9-9b52-46b8-b1a8-cb8da23c52b1', NULL, 0, 0, 3, 2, 0, 107, N'SHAPE', NULL, NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (68, N'DeJonge', N'Mario', N'ISTCCT Support Staff', N'SOIT', N'mario.dejonge@ncia.nato.int', NULL, N'39218544', NULL, NULL, N'Den Haag', N'25648', NULL, 19, 1, N'93b0645a-3092-4bff-ab91-e21f32647d4e', NULL, 0, 0, 19, 2, 1, 332, N'NATO CI Agency', NULL, NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (69, N'Holm', N'Jesper', N'NIMA Support  Staff', N'SO NIMA', N'holm.jesper@hq.nato.int', N'kernchen.andreas@hq.nato.int', N'3227075412', N'2555412', NULL, N'Brussels', N'B-1110', NULL, 7, 41, N'd9609ee5-edf0-4fab-a7ed-702376177be8', NULL, 0, 0, 3, 2, 0, 302, N'NHQC3S', N'NATO HQ', N'Boulevard Leopold III', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (70, N'Holm', N'Jesper', N'NIMEX Support Staff', N'SO NIMEX', N'holm1.jesper@hq.nato.int', N'holm.jesper@hq.nato.int', N'3227075412', N'2555412', NULL, N'Brussels', N'B-1110', NULL, 7, 41, N'564550d7-a773-40ce-b6f9-064e639fd183', NULL, 0, 0, 3, 2, 0, 349, N'NHQC3S', N'NATO HQ', N'Boulevard Leopold III', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (72, N'Holm', N'Jesper', N'NIMAG Support Staff', N'SO', N'holm2.jesper@hq.nato.int', N'holm.jesper@hq.nato.int', N'3227075412', NULL, NULL, N'Brussels', N'b-1110', NULL, 7, 41, N'7f9c7876-a8fd-4669-b89d-49a98486f321', NULL, 0, 0, 3, 2, 0, 350, N'Rue Albert III', NULL, NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (73, N'Mini', N'Me', N'MIDS IPO', N'SO MIDS', N'tdlmids@user.zx', N'kernchen.andreas@hq.nato.int', N'00148289514', NULL, NULL, N'San Diego', N'52165414', NULL, 12, 1, NULL, N'L8IZ/s6rNkq9Qt4gNTFSoQ==', 0, 0, 83, 3, NULL, NULL, N'San Diego', NULL, NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (74, N'Cadumo', N'Mario', N'Allied Command Transformation', N'Chief Engineer', N'nciatdl@user.zx', N'kernchen.andreas@hq.nato.int', N'56215515425', NULL, NULL, N'Den Haag', N'54545', NULL, 11, 1, NULL, N'G8yCiLIPG0GpjlqdhMYI5Q==', 0, 0, 19, 2, 1, 108, N'NCIAGency', NULL, NULL, 32)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (75, N'Humber', N'Peter', N'Allied Command Transformation', N'Senior Scientist', N'ncia@tdluser.zx', N'kernchen.andreas@hq.nato.int', N'31547859158', NULL, NULL, N'Den Haag', N'2925456', NULL, 5, 1, N'a2bc026b-e906-4224-8cbb-0ec8d2635a53', NULL, 0, 0, 19, 2, 1, 108, N'NCIAGency', NULL, NULL, 32)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (76, N'Pan', N'Peter', N'NCI Agnacy', N'SO NCIA', N'NCIAindustry@hod.zx', N'kernchen.andreas@hq.nato.int', N'32220222525', NULL, NULL, N'Den Haag', N'26554', NULL, 3, 1, N'aeba6de8-e0cf-49a7-b17f-80394e2bf0bb', NULL, 0, 0, 19, 1, 1, NULL, N'NCIAGency', NULL, NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (78, N'Test', N'First', N'Home Office', N'So Test', N'industry@user.zx', N'kernchen.andreas@hq.nato.int', N'3227075433', NULL, NULL, N'Brussels', N'B-1110', NULL, 3, 1, N'865f8639-564b-4a32-9bba-0117712ce861', NULL, 0, 0, 3, 3, NULL, NULL, N'NHQC3S', N'NATO HQ', N'Boulevard Leopold III', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (79, N'Testerish', N'Turgay', N'Mod Turkey', N'Chief TDL', N'tdltur@hod.zx', N'kernchen.andreas@hq.nato.int', N'9034541531', N'TUR  MIL 21-25146223', N'90658418210', N'Ankara', N'123456', NULL, 27, 41, N'9a394e73-6cf8-4acc-b139-c150d73e72b0', NULL, 0, 0, 27, 1, 0, NULL, N'MOD Building', N'Antalia Street 30', NULL, NULL)
GO
SET IDENTITY_INSERT [dbo].[User] OFF
GO
SET IDENTITY_INSERT [dbo].[Account] ON

GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (1, 1, 3, 4, 3, 0, 1, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (47, 1, 5, 35, 3, 0, 1, 1, 0, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (48, 1, 3, 36, 3, 0, 1, 1, 0, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (50, 1, 3, 38, 3, 0, 1, 1, 0, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (51, 1, 3, 39, 3, 0, 1, 1, 0, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (52, 1, 3, 40, 3, 0, 1, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (53, 1, 21, 41, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (54, 1, 27, 42, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (55, 2, 21, 43, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (56, 3, 21, 44, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (57, 2, 3, 45, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (58, 3, 3, 46, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (59, 3, 3, 47, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (60, 2, 3, 48, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (62, 4, 3, 50, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (63, 1, 49, 56, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (64, 1, 3, 57, 1, 0, 0, 0, 1, N'io7t')
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (65, 1, 4, 58, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (66, 1, 11, 59, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (67, 1, 26, 60, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (68, 2, 3, 61, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (69, 3, 3, 62, 3, 0, 1, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (70, 1, 49, 63, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (71, 3, 11, 62, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (72, 3, 11, 40, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (73, 2, 3, 43, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (77, 3, 49, 59, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (78, 1, 48, 65, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (79, 4, 48, 66, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (80, 2, 11, 45, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (81, 2, 3, 67, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (82, 2, 11, 67, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (84, 3, 3, 41, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (85, 1, 35, 68, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (86, 1, 6, 69, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (88, 1, 51, 70, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (89, 3, 51, 69, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (91, 3, 51, 40, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (92, 3, 52, 40, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (93, 3, 52, 69, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (94, 3, 52, 70, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (95, 1, 52, 72, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (96, 3, 3, 72, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (97, 3, 21, 72, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (98, 3, 6, 41, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (99, 3, 52, 41, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (100, 3, 51, 41, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (101, 3, 3, 73, 2, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (102, 3, 3, 74, 2, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (103, 3, 3, 75, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (104, 2, 3, 76, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (106, 3, 3, 78, 3, 0, 1, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (107, 2, 3, 79, 3, 0, 0, 1, 1, NULL)
GO
SET IDENTITY_INSERT [dbo].[Account] OFF
GO
