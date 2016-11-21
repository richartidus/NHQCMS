using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;

namespace Nato.Cms.App.Web.Models.Ac322
{
    /// <summary>
    /// View model for the partial to manage <see cref="Ac322DocumentReference"/>s within an
    /// <see cref="Ac322Document"/>.
    /// </summary>
    public class Ac322ReferencePartialViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322ReferencePartialViewModel"/> class.
        /// </summary>
        /// <param name="ac322Document">
        /// The <see cref="Ac322Document"/> that the <see cref="Ac322DocumentReference"/>s  belong to.
        /// </param>
        public Ac322ReferencePartialViewModel(Ac322Document ac322Document)
        {
            if (ac322Document == null)
            {
                throw new ArgumentNullException(nameof(ac322Document));
            }

            Ac322DocumentId = ac322Document.Id;

            References = ac322Document.References
                .Select(agendaReference => new Ac322ReferencePartialItemViewModel(agendaReference))
                .OrderBy(agendaReference => agendaReference.Position);
        }

        /// <summary>
        /// Gets the database ID of the <see cref="Ac322Document"/>.
        /// </summary>
        public int Ac322DocumentId { get; private set; }

        /// <summary>
        /// Gets the list of view models that represent the list of <see cref="Ac322DocumentReference"/> that belong to
        /// the <see cref="Ac322Document"/>.
        /// </summary>
        public IEnumerable<Ac322ReferencePartialItemViewModel> References { get; private set; }
    }
}