SELECT        dbo.Meeting.Id AS [Meeting.Id], dbo.Meeting.Number AS [Meeting.Number], dbo.RecordSectionHeader.Name AS [RecordSectionHeader.Name], dbo.RecordAgendaItem.Id AS [RecordAgendaItem.Id], 
                         dbo.RecordAgendaItem.Name AS [RecordAgendaItem.Name], dbo.RecordAction.Id AS [RecordAction.Id], dbo.BaseAction.Description AS [BaseAction.Description], dbo.RecordActionItem.Id AS [RecordActionItem.Id], 
                         dbo.BaseActionItem.Description AS [BaseActionItem.Description], dbo.BaseReference.CarriedOverFrom_Id, dbo.BaseReference.Revision_Id, 
                         dbo.RecordActionComment.RecordAction_Id AS [RecordActionComment.RecordAction_Id], dbo.RecordActionComment.Comment AS [RecordActionComment.Comment]
FROM            dbo.RecordReference INNER JOIN
                         dbo.BaseReference ON dbo.RecordReference.Id = dbo.BaseReference.Id RIGHT OUTER JOIN
                         dbo.RecordActionComment INNER JOIN
                         dbo.BaseAction INNER JOIN
                         dbo.RecordAction ON dbo.BaseAction.Id = dbo.RecordAction.Id INNER JOIN
                         dbo.Record INNER JOIN
                         dbo.RecordSectionHeader ON dbo.Record.Id = dbo.RecordSectionHeader.Record_Id INNER JOIN
                         dbo.Meeting ON dbo.Record.Id = dbo.Meeting.Id INNER JOIN
                         dbo.RecordAgendaItem ON dbo.RecordSectionHeader.Id = dbo.RecordAgendaItem.RecordSectionHeader_Id ON dbo.RecordAction.RecordAgendaItem_Id = dbo.RecordAgendaItem.Id ON 
                         dbo.RecordActionComment.RecordAction_Id = dbo.RecordAction.Id LEFT OUTER JOIN
                         dbo.BaseActionItem INNER JOIN
                         dbo.RecordActionItem ON dbo.BaseActionItem.Id = dbo.RecordActionItem.Id ON dbo.RecordAction.RecordActionItem_Id = dbo.RecordActionItem.Id ON 
                         dbo.RecordReference.RecordAgendaItem_Id = dbo.RecordAgendaItem.Id
WHERE        (dbo.Meeting.Id = 7176)