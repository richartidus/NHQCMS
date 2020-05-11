DELETE FROM dbo.[CommentSheet]
WHERE  (dbo.CommentSheet.Id = 3314)

DELETE FROM dbo.[Revision]
WHERE  (dbo.Revision.Document_Id = 3314)

DELETE FROM dbo.[Document]
WHERE  (dbo.[Document].Id = 3314)