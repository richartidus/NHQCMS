SELECT        dbo.Meeting.Id AS [Meeting.Id], dbo.Meeting.Number AS [Meeting.Number], dbo.Agenda.Id AS [Agenda.Id], dbo.AgendaSectionHeader.Name AS [AgendaSectionHeader.Name], dbo.AgendaAgendaItem.Id AS [AgendaAgendaItem.Id], 
                         dbo.AgendaAgendaItem.Name AS [AgendaAgendaItem.Name], dbo.AgendaAction.Id AS [AgendaAction.Id], dbo.BaseAction.Description AS [BaseAction.Description], dbo.AgendaActionItem.Id AS [AgendaActionItem.Id], 
                         dbo.BaseActionItem.Description AS [BaseActionItem.Description], dbo.AgendaReference.Id AS [AgendaReference.Id], dbo.BaseReference.Revision_Id AS [BaseReference.Revision_Id], 
                         dbo.BaseReference.CarriedOverFrom_Id AS [BaseReference.CarriedOverFrom_Id]
FROM            dbo.BaseReference INNER JOIN
                         dbo.AgendaReference ON dbo.BaseReference.Id = dbo.AgendaReference.Id RIGHT OUTER JOIN
                         dbo.Meeting INNER JOIN
                         dbo.Agenda ON dbo.Meeting.Id = dbo.Agenda.Id INNER JOIN
                         dbo.AgendaSectionHeader ON dbo.Agenda.Id = dbo.AgendaSectionHeader.Agenda_Id INNER JOIN
                         dbo.AgendaAgendaItem ON dbo.AgendaSectionHeader.Id = dbo.AgendaAgendaItem.AgendaSectionHeader_Id ON dbo.AgendaReference.AgendaAgendaItem_Id = dbo.AgendaAgendaItem.Id RIGHT OUTER JOIN
                         dbo.BaseAction INNER JOIN
                         dbo.AgendaAction ON dbo.BaseAction.Id = dbo.AgendaAction.Id ON dbo.AgendaAgendaItem.Id = dbo.AgendaAction.AgendaAgendaItem_Id LEFT OUTER JOIN
                         dbo.BaseActionItem INNER JOIN
                         dbo.AgendaActionItem ON dbo.BaseActionItem.Id = dbo.AgendaActionItem.Id ON dbo.AgendaAction.AgendaActionItem_Id = dbo.AgendaActionItem.Id
WHERE        (dbo.AgendaAgendaItem.Name = 'Change Proposal 593 - Personnel Recovery Automation')