using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml;
using Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWreiters.Interfaces;
using Nato.Cms.Library.Xml.DocumentGeneration;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWreiters
{
    class StandardAgendaMeetingActionWriter : IMeetingActionWriter
    {
        /// <summary>
        /// Partial fix - though no Action Items in the system yet!
        /// </summary>
        /// <param name="meetingAction"></param>
        /// <returns></returns>
        public List<Paragraph> WriteParagraph(AgendaAction meetingAction)
        {
            List<Paragraph> meetingActionParagraphs = new List<Paragraph>();

            Paragraph meetingActionParagraph = WordprocessingMLHelper.QuickParagraphCreateWithStyle(meetingAction.Description, AgendaDocumentStyleInformation.MeetingActionStyleId);
            List<Paragraph> actionDetails = null;

            //add action items - Agenda Action Items no longer belong to the Agenda Action (like in the old system)
            if (meetingAction.ActionItemList.Count > 0)
            {
                meetingActionParagraph.AppendChild<Run>(WriteActionItems(meetingAction.ActionItemList));
                actionDetails = WriteActionItemData(meetingAction.ActionItemList);
            }

            meetingActionParagraphs.Add(meetingActionParagraph);
            if (actionDetails != null)
                meetingActionParagraphs.AddRange(actionDetails);

            return meetingActionParagraphs;
        }


        /// <summary>
        /// Action items NO IN SYSTEM AS OF YET!1
        /// </summary>
        /// <param name="actionItems"></param>
        /// <returns></returns>
        //private Run WriteActionItems(ActionItemList actionItems)
        //{
        //    Run actionItemRun = new Run();
        //    actionItemRun.RunProperties = new RunProperties();
        //    actionItemRun.RunProperties.AppendChild<Bold>(new Bold());
        //    actionItemRun.RunProperties.Color = new Color { Val = "365F91" };

        //    Text actionItemText = new Text { Text = " Action Item:", Space = SpaceProcessingModeValues.Preserve };
        //    foreach (ActionItem ai in actionItems)
        //    {
        //        actionItemText.Text = String.Format("{0} {1}", actionItemText.Text, ai.Reference);
        //    }
        //    actionItemRun.RunProperties.AppendChild<Text>(actionItemText);

        //    return actionItemRun;
        //}

        /// <summary>
        /// Action items NO IN SYSTEM AS OF YET!1
        /// </summary>
        /// <param name="actionItems"></param>
        /// <returns></returns>
        //private List<Paragraph> WriteActionItemData(ActionItemList actionItems)
        //{
        //    List<Paragraph> actionItemDatas = new List<Paragraph>();

        //    foreach (ActionItem ai in actionItems)
        //    {
        //        Paragraph aiDescription = WordprocessingMLHelper.QuickParagraphCreate(ai.Description);
        //        aiDescription.ParagraphProperties = new ParagraphProperties(new Indentation { Left = "730" });
        //        actionItemDatas.Add(aiDescription);

        //        var responses = (from r in ai.ResponseList where r.ResponseDocument == null && r.Active orderby r.Nation.ThreeCharacter ascending select r.Nation.ThreeCharacter).Distinct();
        //        if (responses.Count() > 0)
        //        {
        //            Text actionees = new Text("- Nations and SCs");
        //            if (!ai.ActionAll)
        //            {
        //                actionees.Text = string.Format("- {0}", string.Join(", ", responses));
        //            }
        //            Paragraph actioneesPara = WordprocessingMLHelper.QuickParagraphCreate(actionees.Text);
        //            actioneesPara.ParagraphProperties = new ParagraphProperties(new Indentation { Left = "1325", FirstLine = "-125" });
        //            actionItemDatas.Add(actioneesPara);
        //        }

        //        var exemptionList = (from asdf in ai.ResponseList where asdf.ResponseDocument == null && !asdf.Active orderby asdf.Nation.ThreeCharacter ascending select asdf.Nation.ThreeCharacter).Distinct().ToList();

        //        if (exemptionList.Count() > 0)
        //        {
        //            Text exemptees = new Text("");

        //            exemptees.Text = string.Format("XMT {0}", string.Join(", ", exemptionList));

        //            Paragraph exempteesPara = WordprocessingMLHelper.QuickParagraphCreate(exemptees.Text);
        //            exempteesPara.ParagraphProperties = new ParagraphProperties(new Indentation { Left = "1325" });
        //            actionItemDatas.Add(exempteesPara);
        //        }

        //        Paragraph deadlinePara = WordprocessingMLHelper.QuickParagraphCreate("- " + ai.DeadLineString);
        //        deadlinePara.ParagraphProperties = new ParagraphProperties(new Indentation { Left = "1200" });
        //        actionItemDatas.Add(deadlinePara);
        //    }

        //    return actionItemDatas;
        //}
    }
}
