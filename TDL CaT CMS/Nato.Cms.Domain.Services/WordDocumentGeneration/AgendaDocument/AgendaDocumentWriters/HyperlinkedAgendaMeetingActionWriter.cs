//using Borwell.Library.Xml.DocumentGeneration;
//using Borwell.Library.Xml.OpenXml.Wordprocessing;
//using BusinessLogicLayer.Reporting.WordDocumentGeneration.AgendaDocumentWriters.Interfaces;
//using BusinessLogicLayer.Reporting.ZipFolder;
//using DocumentFormat.OpenXml;
//using DocumentFormat.OpenXml.Packaging;
//using DocumentFormat.OpenXml.Wordprocessing;
//using NatoBusinessObjects.BasicObjects;
//using NatoBusinessObjects.Collections;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;

//namespace Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWreiters
//{
//    class HyperlinkedAgendaMeetingActionWriter : IMeetingActionWriter
//    {
//        private Agenda m_Agenda = default(Agenda);
//        private WordprocessingDocumentFacade m_wordDocument = default(WordprocessingDocumentFacade);

//        public HyperlinkedAgendaMeetingActionWriter(Agenda agenda, WordprocessingDocumentFacade wordDocument)
//        {
//            m_Agenda = agenda;
//            m_wordDocument = wordDocument;
//        }

//        public List<Paragraph> WriteParagraph(MeetingAction meetingAction)
//        {
//            List<Paragraph> meetingActionParagraphs = new List<Paragraph>();

//            Paragraph meetingActionParagraph = WordprocessingMLHelper.QuickParagraphCreateWithStyle(meetingAction.Description, AgendaDocumentStyleInformation.MeetingActionStyleId);
//            List<Paragraph> actionDetails = null;

//            //add action items
//            if (meetingAction.ActionItemList.Count > 0)
//            {
//                meetingActionParagraph.Append(WriteActionItems(meetingAction.ActionItemList));
//                actionDetails = WriteActionItemData(meetingAction.ActionItemList);
//            }

//            meetingActionParagraphs.Add(meetingActionParagraph);
//            if (actionDetails != null)
//                meetingActionParagraphs.AddRange(actionDetails);

//            return meetingActionParagraphs;
//        }

//        private List<OpenXmlElement> WriteActionItems(ActionItemList actionItems)
//        {
//            List<OpenXmlElement> runs = new List<OpenXmlElement>();
//            Run actionItemRun = new Run();
//            actionItemRun.RunProperties = new RunProperties();
//            actionItemRun.RunProperties.AppendChild<Bold>(new Bold());
//            actionItemRun.RunProperties.Color = new Color { Val = "365F91" };

//            Text actionItemText = new Text { Text = " Action Item:", Space = SpaceProcessingModeValues.Preserve };
//            actionItemRun.AppendChild<Text>(actionItemText);
//            runs.Add(actionItemRun);

//            foreach (ActionItem ai in actionItems)
//            {
//                runs.Add(new BookmarkStart() { Id = "_ai" + ai.ID, Name = ai.Reference });
//                runs.Add(WriteActionReferenceAsHyperlink(ai));
//                runs.Add(new BookmarkEnd() { Id = "_ai" + ai.ID });
//            }

//            return runs;
//        }

//        private Hyperlink WriteActionReferenceAsHyperlink(AgendaReferences reference)
//        {
//            string fileLocationRelativeToDocument = string.Format(@"../../{0}/{1}.{2}", MeetingZipDirectoryStructure.AgendaDirectory_ActionItemList, ActionItemDocumentFactory.DetermineWordFileName(m_Agenda.Meeting.MeetingNumber), "docx");
//            Uri fileUri = new Uri(string.Format("{0}#{1}", fileLocationRelativeToDocument, reference), UriKind.RelativeOrAbsolute);

//            HyperlinkRelationship hlRelationship = m_wordDocument.AddHyperLinkRelationshipToDocument(fileUri, true, "ai" + ai.ID.ToString());

//            Hyperlink actionLink = new Hyperlink() { Id = hlRelationship.Id };
//            Run actionReference = new Run();
//            actionReference.RunProperties = new RunProperties();
//            actionReference.RunProperties.AppendChild<Bold>(new Bold());
//            actionReference.RunProperties.Color = new Color { Val = "365F91" };

//            actionReference.AppendChild<Text>(new Text(" " + ai.Reference) { Space = SpaceProcessingModeValues.Preserve });
//            actionLink.AppendChild<Run>(actionReference);

//            return actionLink;
//        }

//        private Run WriteActionReference(ActionItem ai)
//        {
//            Run actionReference = new Run();
//            actionReference.RunProperties = new RunProperties();
//            actionReference.RunProperties.AppendChild<Bold>(new Bold());
//            actionReference.RunProperties.Color = new Color { Val = "365F91" };

//            actionReference.AppendChild<Text>(new Text(" " + ai.Reference) { Space = SpaceProcessingModeValues.Preserve });

//            return actionReference;
//        }

//        private List<Paragraph> WriteActionItemData(ActionItemList actionItems)
//        {
//            List<Paragraph> actionItemDatas = new List<Paragraph>();

//            foreach (ActionItem ai in actionItems)
//            {
//                Paragraph aiDescription = WordprocessingMLHelper.QuickParagraphCreate(ai.Description);
//                aiDescription.ParagraphProperties = new ParagraphProperties(new Indentation { Left = "730" });
//                actionItemDatas.Add(aiDescription);

//                var responses = (from r in ai.ResponseList where r.ResponseDocument == null && r.Active orderby r.Nation.ThreeCharacter ascending select r.Nation.ThreeCharacter).Distinct();
//                if (responses.Count() > 0)
//                {
//                    Text actionees = new Text("- Nations and SCs");
//                    if (!ai.ActionAll)
//                    {
//                        actionees.Text = string.Format("- {0}", string.Join(", ", responses));
//                    }
//                    Paragraph actioneesPara = WordprocessingMLHelper.QuickParagraphCreate(actionees.Text);
//                    actioneesPara.ParagraphProperties = new ParagraphProperties(new Indentation { Left = "1325", FirstLine = "-125" });
//                    actionItemDatas.Add(actioneesPara);
//                }

//                var exemptionList = (from asdf in ai.ResponseList where asdf.ResponseDocument == null && !asdf.Active orderby asdf.Nation.ThreeCharacter ascending select asdf.Nation.ThreeCharacter).Distinct().ToList();

//                if (exemptionList.Count() > 0)
//                {
//                    Text exemptees = new Text("");

//                    exemptees.Text = string.Format("XMT {0}", string.Join(", ", exemptionList));

//                    Paragraph exempteesPara = WordprocessingMLHelper.QuickParagraphCreate(exemptees.Text);
//                    exempteesPara.ParagraphProperties = new ParagraphProperties(new Indentation { Left = "1325" });
//                    actionItemDatas.Add(exempteesPara);
//                }

//                Paragraph deadlinePara = WordprocessingMLHelper.QuickParagraphCreate("- " + ai.DeadLineString);
//                deadlinePara.ParagraphProperties = new ParagraphProperties(new Indentation { Left = "1200" });
//                actionItemDatas.Add(deadlinePara);
//            }

//            return actionItemDatas;
//        }
//    }
//}

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters
{
}