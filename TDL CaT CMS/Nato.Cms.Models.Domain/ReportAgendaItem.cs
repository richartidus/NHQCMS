namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// This Model extends the AgendaItem Model as functionality is added to the model in the Report.
    /// </summary>
    public class ReportAgendaItem : DataStoreEntityBase<ReportAgendaItem, int>, IAgendaItem
    {
        /// <summary>
        /// This indicates that the item in question is not to be carried into the next Meeting Agenda, though
        /// the item will still appear on the view in the Report (but shown as striked through).
        /// </summary>
        public bool IsDeleted { get; set; }

        public string Name
        {
            get
            {
                throw new System.NotImplementedException();
            }
            set
            {
                throw new System.NotImplementedException();
            }
        }

        public int Position
        {
            get
            {
                throw new System.NotImplementedException();
            }
            set
            {
                throw new System.NotImplementedException();
            }
        }

        public SectionHeader Section_Header
        {
            get
            {
                throw new System.NotImplementedException();
            }
            set
            {
                throw new System.NotImplementedException();
            }
        }

        public int SectionHeaderId
        {
            get
            {
                throw new System.NotImplementedException();
            }
            set
            {
                throw new System.NotImplementedException();
            }
        }
    }
}