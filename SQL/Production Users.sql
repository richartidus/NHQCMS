USE [CMS]
GO
SET IDENTITY_INSERT [dbo].[User] ON 

GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (4, N'Green', N'Simon', N'borwell Ltd', N'Software Engineer', N'simon@borwell.com', N'simon.green@borwell.com', N'441684377980', NULL, NULL, N'Malvern', N'WR14 3SZ', N'Worcestershire', 28, 1, N'ed04451d-0b1a-4e58-98cc-d7ac0ff631dc', NULL, 1, 0, 28, 3, NULL, NULL, N'Malvern Hills Science Park', N'Geraldine Road', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (35, N'Newman', N'Ben', N'borwell Ltd.', N'Software Engineer', N'ben.newman@borwell.com', NULL, N'441684377980', NULL, NULL, N'Malvern', N'WR14 3SZ', N'Worcestershire', 28, 1, N'8d465d02-0cdc-43ee-b7fa-c85eeebbd33d', NULL, 1, 0, 28, 3, NULL, NULL, N'Unit 32', N'Malvern Hills Science Park', N'Geraldine Road')
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (36, N'Mathieson', N'George', N'borwell', N'Software Engineer', N'george.mathieson@borwell.com', NULL, N'01684377980', NULL, NULL, N'Malvern', N'WR14 3SZ', N'Worcester', 28, 1, N'c8f21146-d59f-4bd1-95ce-76343f96b21d', NULL, 0, 0, 28, 3, NULL, NULL, N'Unit 32', N'Malvern Hills Science Park', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (37, N'SuperUser', N'New', N'Data Link Support Staff', N'Staff Officer TDL', N'kernchen.andreas@hq.nato.int', N'andreaskernchen@yahoo.de', N'3227075433', N'254 5433', NULL, N'Brussels', N'B-1110', NULL, 2, 41, N'63d9405b-9987-4693-ae21-fac97ce6f6bf', NULL, 1, 0, 3, 2, 0, 308, N'NHQC3S', N'NATO HQ', N'Boulevard Leopold III')
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (38, N'Harker', N'Oliver', N'borwell Ltd.', N'Software Engineer', N'oliver.harker@borwell.com', NULL, N'441684377980', NULL, NULL, N'Malvern', N'WR14 3SZ', N'Worcestershire', 28, 1, N'3323878c-61cc-42e0-9303-bfc01a813354', NULL, 1, 0, 28, 3, NULL, NULL, N'Unit 32', N'Malvern Hills Science Park', N'Geraldine Road')
GO
SET IDENTITY_INSERT [dbo].[User] OFF
GO
SET IDENTITY_INSERT [dbo].[Account] ON 

GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated]) VALUES (1, 1, 3, 4, 3, 0, 1, 1)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated]) VALUES (47, 2, 3, 35, 3, 0, 0, 1)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated]) VALUES (48, 3, 3, 36, 3, 0, 1, 1)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated]) VALUES (49, 1, 3, 37, 3, 0, 0, 1)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated]) VALUES (50, 1, 3, 38, 3, 0, 0, 1)
GO
SET IDENTITY_INSERT [dbo].[Account] OFF
GO
