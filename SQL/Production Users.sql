USE [CMS]
GO
SET IDENTITY_INSERT [dbo].[User] ON

GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3], [NatoAgency_Id]) VALUES (4, N'Green', N'Simon', N'borwell Ltd', N'Software Engineer', N'simon@borwell.com', N'simon.green@borwell.com', N'441684377980', NULL, NULL, N'Malvern', N'WR14 3SZ', N'Worcestershire', 28, 1, N'ed04451d-0b1a-4e58-98cc-d7ac0ff631dc', NULL, 1, 0, 28, 3, NULL, NULL, N'Unit 32', N'Malvern Hills Science Park', N'Geraldine Road', NULL)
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
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (61, 3, 3, 49, 3, 0, 0, 1, 1, NULL)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated], [RecieveEmailNotifications], [RequestReason]) VALUES (62, 4, 3, 50, 3, 0, 0, 1, 1, NULL)
GO
SET IDENTITY_INSERT [dbo].[Account] OFF
GO
