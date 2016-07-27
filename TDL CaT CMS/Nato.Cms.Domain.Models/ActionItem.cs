namespace Nato.Cms.Domain.Models
{
    public class ActionItem : DataStoreEntityBase
    {
        protected ActionItem()
        {
        }

        public ActionItem(int Id = default(int))
            : base(Id)
        {
        }

        public int ReportId { get; set; }

        /// <summary>
        /// An Action Item is formatted in the following way:
        ///     xx/yy where:
        ///     xx is the Meeting number.
        ///     yy is the Action Item number.
        /// </summary>
        public int ActionItemNumber { get; set; }

        /// <summary>
        /// Object relational link to a meeting.
        /// </summary>
        public virtual Report Report { get; set; }
    }
}
