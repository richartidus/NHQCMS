/* 	CP Test  */
DELETE FROM dbo.Movement WHERE ChangeProposal_Id = 9891
DELETE FROM dbo.Revision WHERE Document_Id = 9891
DELETE FROM dbo.ChangeProposal WHERE Id = 9891
DELETE FROM dbo.Document WHERE Id = 9891

/*	CP 593 PERSONNEL RECOVERY AUTOMATION  */
/*	Comment Sheets first  */
DELETE FROM dbo.Revision WHERE Document_Id = 9740
DELETE FROM dbo.CommentSheet WHERE Id = 9740
DELETE FROM dbo.Document WHERE Id = 9740
/*  and the rest  */
DELETE FROM dbo.AgendaAgendaItem WHERE Id = 436
DELETE FROM dbo.AgendaAgendaItem WHERE Id = 548
DELETE FROM dbo.AgendaAgendaItem WHERE Id = 722
DELETE FROM dbo.RecordActionComment WHERE RecordAction_Id = 2341
DELETE FROM dbo.RecordActionComment WHERE RecordAction_Id = 3100
DELETE FROM dbo.RecordActionComment WHERE RecordAction_Id = 3101
DELETE FROM dbo.RecordActionComment WHERE RecordAction_Id = 4343
DELETE FROM dbo.RecordActionComment WHERE RecordAction_Id = 4344
DELETE FROM dbo.RecordActionComment WHERE RecordAction_Id = 4345
DELETE FROM dbo.RecordAgendaItem WHERE Id = 414
DELETE FROM dbo.RecordAgendaItem WHERE Id = 586
DELETE FROM dbo.RecordAgendaItem WHERE Id = 818
UPDATE BaseReference SET CarriedOverFrom_Id = NULL WHERE Revision_Id = 13533
DELETE FROM RecordReference WHERE Id = 5251
DELETE FROM BaseReference WHERE Revision_Id = 13533
DELETE FROM dbo.Movement WHERE ChangeProposal_Id = 9499
DELETE FROM dbo.Revision WHERE Document_Id = 9499
DELETE FROM dbo.ChangeProposal WHERE Id = 9499
DELETE FROM dbo.Document WHERE Id = 9499

/*	CP 592 CBRN  */
/*	Comment Sheets first  */
DELETE FROM dbo.Revision WHERE Document_Id = 9884
DELETE FROM dbo.Revision WHERE Document_Id = 9885
DELETE FROM dbo.Revision WHERE Document_Id = 9895
DELETE FROM dbo.CommentSheet WHERE Id = 9884
DELETE FROM dbo.CommentSheet WHERE Id = 9885
DELETE FROM dbo.CommentSheet WHERE Id = 9895
DELETE FROM dbo.Document WHERE Id = 9884
DELETE FROM dbo.Document WHERE Id = 9885
DELETE FROM dbo.Document WHERE Id = 9895
/*  and the rest  */
DELETE FROM dbo.AgendaAgendaItem WHERE Id = 435
DELETE FROM dbo.AgendaAgendaItem WHERE Id = 547
DELETE FROM dbo.RecordActionComment WHERE RecordAction_Id = 2340
DELETE FROM dbo.RecordActionComment WHERE RecordAction_Id = 3097
DELETE FROM dbo.RecordActionComment WHERE RecordAction_Id = 3098
DELETE FROM dbo.RecordActionComment WHERE RecordAction_Id = 3099
DELETE FROM dbo.RecordAgendaItem WHERE Id = 413
DELETE FROM dbo.RecordAgendaItem WHERE Id = 585
DELETE FROM dbo.Movement WHERE ChangeProposal_Id = 9883
DELETE FROM dbo.Revision WHERE Document_Id = 9883
DELETE FROM dbo.ChangeProposal WHERE Id = 9883
DELETE FROM dbo.Document WHERE Id = 9883

/*	CP 612 LOGREQ  */
/*	Comment Sheets first  */
DELETE FROM dbo.Revision WHERE Document_Id = 10963
DELETE FROM dbo.CommentSheet WHERE Id = 10963
DELETE FROM dbo.Document WHERE Id = 10963
/*  and the rest  */
DELETE FROM dbo.AgendaAgendaItem WHERE Id = 1717
DELETE FROM dbo.AgendaAgendaItem WHERE Id = 1790
DELETE FROM dbo.RecordActionComment WHERE RecordAction_Id = 7103
DELETE FROM dbo.RecordActionComment WHERE RecordAction_Id = 7104
DELETE FROM dbo.RecordActionComment WHERE RecordAction_Id = 9357
DELETE FROM dbo.RecordActionComment WHERE RecordAction_Id = 9358
DELETE FROM dbo.RecordAgendaItem WHERE Id = 1394
DELETE FROM dbo.RecordAgendaItem WHERE Id = 1658
DELETE FROM dbo.Movement WHERE ChangeProposal_Id = 10962
DELETE FROM dbo.Revision WHERE Document_Id = 10962
DELETE FROM dbo.ChangeProposal WHERE Id = 10962
DELETE FROM dbo.Document WHERE Id = 10962

/*	CP 606-AITDETECT  */
/*	Comment Sheets first  */
UPDATE BaseReference SET CarriedOverFrom_Id = NULL WHERE Revision_Id = 14619
DELETE FROM RecordReference WHERE Id = 8442
DELETE FROM AgendaReference WHERE Id = 8354
DELETE FROM BaseReference WHERE Revision_Id = 14619

DELETE FROM dbo.Revision WHERE Document_Id = 10414
DELETE FROM dbo.CommentSheet WHERE Id = 10414
DELETE FROM dbo.Document WHERE Id = 10414
/*  and the rest  */
DELETE FROM dbo.AgendaAgendaItem WHERE Id = 1344
DELETE FROM dbo.AgendaAgendaItem WHERE Id = 1442
DELETE FROM dbo.RecordActionComment WHERE RecordAction_Id = 5972
DELETE FROM dbo.RecordActionComment WHERE RecordAction_Id = 7091
DELETE FROM dbo.RecordActionComment WHERE RecordAction_Id = 7092
DELETE FROM dbo.RecordAgendaItem WHERE Id = 1175
DELETE FROM dbo.RecordAgendaItem WHERE Id = 1388
DELETE FROM dbo.Movement WHERE ChangeProposal_Id = 10232
DELETE FROM dbo.Revision WHERE Document_Id = 10232
DELETE FROM dbo.ChangeProposal WHERE Id = 10232
DELETE FROM dbo.Document WHERE Id = 10232

/* Remove TDL-MD714-601-P522-USA-M19-R3 */
DELETE FROM dbo.Revision WHERE Document_Id = 9027 AND RevisionNumber = 3
