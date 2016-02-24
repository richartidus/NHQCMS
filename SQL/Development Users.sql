SET IDENTITY_INSERT [cms].[dbo].[User] ON;
INSERT INTO [cms].[dbo].[User] ("Id", "LastName",  "FirstName", "Organisation", "Position",          "Email",                        "Phone",        "AddressLine1",               "AddressLine2", "AddressLine3",   "City",    "State",          "ZipCode",  "Country_Id", "Nationality_Id", "NatoRankTitle_Id", "Status", "SubStatus", "AspNetMembershipId",                   "SuperUser", "AssociatedBody_Id") VALUES
                               (   1, 'Newman',    'Ben',       'borwell Ltd.', 'Software Engineer', 'ben.newman@borwell.com',       '441684377980', 'Malvern Hills Science Park', 'Unit 32',      'Geraldine Road', 'Malvern', 'Worcestershire', 'WR14 3SZ',           28,               28,                  1,        3,        NULL, '8D465D02-0CDC-43EE-B7FA-C85EEEBBD33D',           1,                NULL),
                               (   2, 'Stylianou', 'Chris',     'borwell Ltd.', 'Software Engineer', 'chris.stylianou@borwell.com',  '441684377980', 'Malvern Hills Science Park', 'Unit 32',      'Geraldine Road', 'Malvern', 'Worcestershire', 'WR14 3SZ',           28,               28,                  1,        3,        NULL, '4A22558D-9057-4B71-A01F-3FDDE110CDA3',           1,                NULL),
                               (   4, 'Mathieson', 'George',    'borwell Ltd.', 'Software Engineer', 'george.mathieson@borwell.com', '441684377980', 'Malvern Hills Science Park', 'Unit 32',      'Geraldine Road', 'Malvern', 'Worcestershire', 'WR14 3SZ',           28,               28,                  1,        3,        NULL, '333E8520-9E68-4354-8724-3974975C0A74',           1,                NULL),
                               (   5, 'Harker',    'Ollie',     'borwell Ltd.', 'Software Engineer', 'oliver.harker@borwell.com',    '441684377980', 'Malvern Hills Science Park', 'Unit 32',      'Geraldine Road', 'Malvern', 'Worcestershire', 'WR14 3SZ',           28,               28,                  1,        3,        NULL, '1000F0EE-F250-4723-8F93-E54521BF4FD6',           1,                NULL);
SET IDENTITY_INSERT [cms].[dbo].[User] OFF;

SET IDENTITY_INSERT [cms].[dbo].[Account] ON;
INSERT INTO [cms].[dbo].[Account] ("Id", "Role", "GroupId", "UserId", "Status", "Approved", "Activated", "RecieveEmailNotifications") VALUES
                                  (   1,      1,         3,        1,        3,          1,           1,                           1),
                                  (   2,      1,         3,        2,        3,          1,           1,                           1),
                                  (   4,      1,         3,        4,        3,          1,           1,                           1),
                                  (   5,      1,         3,        5,        3,          1,           1,                           1);
SET IDENTITY_INSERT [cms].[dbo].[Account] OFF;
