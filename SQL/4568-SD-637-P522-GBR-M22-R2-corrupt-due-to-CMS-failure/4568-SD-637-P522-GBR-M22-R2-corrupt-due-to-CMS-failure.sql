/* This script removes TDL-SD-637-P522-GBR-M22-R2 and associated comment sheet */
/* Comment Sheet */
DELETE FROM dbo.Revision WHERE Id = 18011
DELETE FROM dbo.CommentSheet WHERE Id = 13584
DELETE FROM dbo.Document WHERE Id = 13584
/* Revision */
DELETE FROM dbo.Revision WHERE Id = 15578