using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Responsible for retrieving Support Group entities for use in the front end.
    /// </summary>
    public class SupportGroupHelper
    {
        /// <summary>
        /// Pipeline to the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="SupportGroupHelper"/> class.
        /// </summary>
        /// <param name="unitOfWork">Pipeline to the database.</param>
        public SupportGroupHelper(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Get all the Support Staff that do not have an association to a Group.
        /// </summary>
        /// <returns>List of Support Staff that do not have an association to a Group.</returns>
        private IEnumerable<SupportStaff> GetSupportStaffWithoutGroups()
        {
            throw new NotImplementedException();
        }
    }
}