SET IDENTITY_INSERT [cms].[dbo].[User] ON;
INSERT INTO [cms].[dbo].[User] ("Id", "LastName",  "FirstName", "Organisation", "Position",          "Email",                        "Phone",        "AddressLine1",               "AddressLine2", "AddressLine3",   "City",    "State",          "ZipCode",  "Country_Id", "Nationality_Id", "NatoRankTitle_Id", "Status", "SubStatus", "AspNetMembershipId",                   "SuperUser", "AssociatedBody_Id") VALUES
                               (   1, 'Newman',    'Ben',       'borwell Ltd.', 'Software Engineer', 'ben.newman@borwell.com',       '441684377980', 'Malvern Hills Science Park', 'Unit 32',      'Geraldine Road', 'Malvern', 'Worcestershire', 'WR14 3SZ',           28,               28,                  1,        3,        NULL, '747c121d-5ef1-4d70-ad45-4c81be80080c',           1,                NULL),
                               (   2, 'Green',     'Simon',     'borwell Ltd.', 'Software Engineer', 'simon@borwell.com',            '441684377980', 'Malvern Hills Science Park', 'Unit 32',      'Geraldine Road', 'Malvern', 'Worcestershire', 'WR14 3SZ',           28,               28,                  1,        3,        NULL, 'ed04451d-0b1a-4e58-98cc-d7ac0ff631dc',           1,                NULL),
                               (   3, 'Madderson', 'Jack',      'borwell Ltd.', 'Software Engineer', 'jack.madderson@borwell.com',   '441684377980', 'Malvern Hills Science Park', 'Unit 32',      'Geraldine Road', 'Malvern', 'Worcestershire', 'WR14 3SZ',           28,               28,                  1,        3,        NULL, '46842bbb-8e6a-4ffd-92fc-618d2c1678f7',           1,                NULL),
                               (   4, 'Mathieson', 'George',    'borwell Ltd.', 'Software Engineer', 'george.mathieson@borwell.com', '441684377980', 'Malvern Hills Science Park', 'Unit 32',      'Geraldine Road', 'Malvern', 'Worcestershire', 'WR14 3SZ',           28,               28,                  1,        3,        NULL, '90f44761-51b1-4176-8a75-2e52fb837205',           1,                NULL),
                               (   5, 'Harker',    'Ollie',     'borwell Ltd.', 'Software Engineer', 'oliver.harker@borwell.com',    '441684377980', 'Malvern Hills Science Park', 'Unit 32',      'Geraldine Road', 'Malvern', 'Worcestershire', 'WR14 3SZ',           28,               28,                  1,        3,        NULL, '243af1e8-3479-45C6-b7e0-e85a074097be',           1,                NULL);
SET IDENTITY_INSERT [cms].[dbo].[User] OFF;

SET IDENTITY_INSERT [cms].[dbo].[Account] ON;
INSERT INTO [cms].[dbo].[Account] ("Id", "Role", "GroupId", "UserId", "Status", "ApprovedByHoD", "ApprovedByManager") VALUES
                                  (   1,      1,         3,        1,        3,               1,                   1),
                                  (   2,      1,         3,        2,        3,               1,                   1),
                                  (   3,      1,         3,        3,        3,               1,                   1),
                                  (   4,      1,         3,        4,        3,               1,                   1),
                                  (   5,      1,         3,        5,        3,               1,                   1);
SET IDENTITY_INSERT [cms].[dbo].[Account] OFF;
