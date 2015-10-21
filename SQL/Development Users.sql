SET IDENTITY_INSERT [cms].[dbo].[User] ON;
INSERT INTO [cms].[dbo].[User] ("Id", "LastName",  "FirstName", "Organisation", "Position",          "Email",                        "Phone",        "AddressLine1",               "AddressLine2", "AddressLine3",   "City",    "State",          "ZipCode",  "Country_Id", "Nationality_Id", "NatoRankTitle_Id", "Status", "SubStatus", "AspNetMembershipId",                   "SuperUser", "AssociatedBody_Id") VALUES
                               (   1, 'Newman',    'Ben',       'borwell Ltd.', 'Software Engineer', 'ben.newman@borwell.com',       '441684377980', 'Malvern Hills Science Park', 'Unit 32',      'Geraldine Road', 'Malvern', 'Worcestershire', 'WR14 3SZ',           28,               28,                  1,        3,        NULL, '8d465d02-0cdc-43ee-b7fa-c85eeebbd33d',           1,                NULL),
                               (   2, 'Green',     'Simon',     'borwell Ltd.', 'Software Engineer', 'simon@borwell.com',            '441684377980', 'Malvern Hills Science Park', 'Unit 32',      'Geraldine Road', 'Malvern', 'Worcestershire', 'WR14 3SZ',           28,               28,                  1,        3,        NULL, 'ed04451d-0b1a-4e58-98cc-d7ac0ff631dc',           1,                NULL),
                               (   4, 'Mathieson', 'George',    'borwell Ltd.', 'Software Engineer', 'george.mathieson@borwell.com', '441684377980', 'Malvern Hills Science Park', 'Unit 32',      'Geraldine Road', 'Malvern', 'Worcestershire', 'WR14 3SZ',           28,               28,                  1,        3,        NULL, 'c8f21146-d59f-4bd1-95ce-76343f96b21d',           1,                NULL),
                               (   5, 'Harker',    'Ollie',     'borwell Ltd.', 'Software Engineer', 'oliver.harker@borwell.com',    '441684377980', 'Malvern Hills Science Park', 'Unit 32',      'Geraldine Road', 'Malvern', 'Worcestershire', 'WR14 3SZ',           28,               28,                  1,        3,        NULL, '3323878c-61cc-42e0-9303-bfc01a813354',           1,                NULL);
SET IDENTITY_INSERT [cms].[dbo].[User] OFF;

SET IDENTITY_INSERT [cms].[dbo].[Account] ON;
INSERT INTO [cms].[dbo].[Account] ("Id", "Role", "GroupId", "UserId", "Status", "Approved", "Activated", "RecieveEmailNotifications") VALUES
                                  (   1,      1,         3,        1,        3,          1,           1,                           1),
                                  (   2,      1,         3,        2,        3,          1,           1,                           1),
                                  (   4,      1,         3,        4,        3,          1,           1,                           1),
                                  (   5,      1,         3,        5,        3,          1,           1,                           1);
SET IDENTITY_INSERT [cms].[dbo].[Account] OFF;
