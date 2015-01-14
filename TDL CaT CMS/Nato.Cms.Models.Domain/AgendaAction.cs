namespace Nato.Cms.Models.Domain
{
    public class AgendaAction : DataStoreEntityBase<AgendaAction, int>
    {
        protected AgendaAction() { }

        /// <summary>
        /// The Id is within the base class, though normally private, it can be set on construction.
        /// </summary>
        /// <param name="Id">The Id which should be set if we want to update an existing item within the database.</param>
        public AgendaAction(int Id = default(int)) : base(Id) { }

        #region object links
        /// <summary>
        /// Foriegn key - Action belongs to an Agenda Item.
        /// </summary>
        public virtual AgendaItem Agenda_Item { get; set; }
        #endregion

        /// <summary>
        /// The order in which the action should appear relative to the other Action items.
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// Long description of the action as shown on the view.
        /// </summary>
        public string Description { get; set; }
    }
}
