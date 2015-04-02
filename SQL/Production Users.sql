USE [CMS]
GO
SET IDENTITY_INSERT [dbo].[User] ON 

GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (4, N'Green', N'Simon', N'borwell Ltd', N'Software Engineer', N'simon@borwell.com', N'simon.green@borwell.com', N'441684377980', NULL, NULL, N'Malvern', N'WR14 3SZ', N'Worcestershire', 28, 1, N'ed04451d-0b1a-4e58-98cc-d7ac0ff631dc', NULL, 1, 0, 28, 3, NULL, NULL, N'Malvern Hills Science Park', N'Geraldine Road', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (35, N'Newman', N'Ben', N'borwell Ltd.', N'Software Engineer', N'ben.newman@borwell.com', NULL, N'441684377980', NULL, NULL, N'Malvern', N'WR14 3SZ', N'Wrocestershire', 28, 1, N'6ebeef14-9450-4cd7-98a1-685c269bbc39', NULL, 1, 0, 28, 3, NULL, NULL, N'Unit 32', N'Malvern Hills Science Park', N'Geraldine road')
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (36, N'Mathieson', N'George', N'borwell', N'Software Engineer', N'george.mathieson@borwell.com', NULL, N'01684377980', NULL, NULL, N'Malvern', N'WR14 3SZ', N'Worcester', 28, 1, N'd4d6eb88-b477-4f0c-b11f-9f37be467cd7', NULL, 0, 0, 28, 3, NULL, NULL, N'Unit 32', N'Malvern Hills Science Park', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (37, N'SuperUser', N'New', N'Data Link Support Staff', N'Staff Officer TDL', N'kernchen.andreas@hq.nato.int', N'andreaskernchen@yahoo.de', N'3227075433', N'254 5433', NULL, N'Brussels', N'B-1110', NULL, 2, 41, N'63d9405b-9987-4693-ae21-fac97ce6f6bf', NULL, 1, 0, 3, 2, 0, 308, N'NHQC3S', N'NATO HQ', N'Boulevard Leopold III')
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (38, N'Super', N'Man', N'BGR MoD', N'SO2 TDL', N'jdlmoocso2@mod.uk', N'kernchen.andreas@hq.nato.int', N'4414944944091', NULL, NULL, N'Somewhere', N'HP14 4UE', NULL, 4, 50, N'02586a1c-d2b2-4b7a-8d4e-34850a5d063b', NULL, 0, 0, 28, 0, NULL, NULL, N'Bunker', NULL, NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (39, N'Pan', N'Peter', N'1st Armoured Divison', N'SO TDL', N'test.34@gmx.de', N'kernchen.andreas@hq.nato.int', N'3227075433', N'322 5848', NULL, N'Testarona', N'T-2345', NULL, 4, 48, N'8d9cbd30-3f96-4896-9bbd-476cb3921e96', NULL, 0, 0, 105, 0, NULL, NULL, N'Test Command', N'Test Street', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (40, N'Is', N'NoGood', N'Must be rejected', N'Something', N'isnogood@gmail.com', N'kernchen.andreas@hq.nato.int', N'3227075433', NULL, NULL, N'San Fernando, Cádiz', N'E-2343241234', NULL, 4, 41, NULL, NULL, 0, 0, 95, 0, NULL, NULL, N'Test Command', N'Test Street', N'Blurr Bldg')
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (41, N'NoGoud', N'Really', N'Staff', N'Staff Officer TDL', N'reallyno@gmx.com', N'kernchen.andreas@hq.nato.int', N'3227075433', N'2548548', NULL, N'b', N'B-1110', NULL, 4, 44, NULL, NULL, 0, 0, 12, 0, NULL, NULL, N'Test Command', N'Test Street', NULL)
GO
INSERT [dbo].[User] ([Id], [LastName], [FirstName], [Organisation], [Position], [Email], [AdditionalEmail], [Phone], [NsnDsn], [Fax], [City], [ZipCode], [State], [Nationality_Id], [NatoRankTitle_Id], [AspNetMembershipId], [CreationToken], [SuperUser], [Archived], [Country_Id], [Status], [SubStatus], [AssociatedBody_Id], [AddressLine1], [AddressLine2], [AddressLine3]) VALUES (42, N'Want', N'Reject', N'Test Hq', N'Test Man', N'testmanx@gmx.de', NULL, N'3227072548', NULL, NULL, N'Brussels', N'B-1110', NULL, 4, 45, NULL, NULL, 0, 0, 57, 0, NULL, NULL, N'Test Command', N'Test Street', NULL)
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
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated]) VALUES (50, 2, 3, 38, 3, 0, 0, 1)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated]) VALUES (51, 3, 3, 39, 3, 0, 1, 1)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated]) VALUES (52, 3, 3, 40, 5, 0, 0, 0)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated]) VALUES (53, 3, 3, 41, 5, 0, 0, 0)
GO
INSERT [dbo].[Account] ([Id], [Role], [GroupId], [UserId], [Status], [Archived], [Approved], [Activated]) VALUES (54, 3, 3, 42, 5, 0, 0, 0)
GO
SET IDENTITY_INSERT [dbo].[Account] OFF
GO
