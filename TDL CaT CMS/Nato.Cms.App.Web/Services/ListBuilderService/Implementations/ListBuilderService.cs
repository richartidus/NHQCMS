using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models.Editors;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Workflows.AccessRequests.Workflows;
using System.Web.Mvc;
using Nato.Cms.Domain.Models.Enums;
using System.Security.Principal;

namespace Nato.Cms.App.Web.Services.ListBuilderService.Implementations
{
    /// <summary>
    /// Service for building select lists.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="ListBuilderService"/> class.
    /// </remarks>
    internal class ListBuilderService : IListBuilderService
    {
        /// <summary>
        /// The pipeline to the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="ListBuilderService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        public ListBuilderService(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork
                ?? throw new ArgumentNullException(nameof(unitOfWork), "Cannot be null");
        }

        /// <inheritdoc/>
        public IEnumerable<DataSelectListItem> GetNationalities()
        {
            var natoCommunity = _unitOfWork.GetRepository<Community>().GetNatoCommunity();
            return _unitOfWork.GetRepository<Nation>()
                .Get()
                .Select(nation => new DataSelectListItem
                {
                    Value = nation.Id.ToString(),
                    Text = nation.Name,
                    DataAttributes = new Dictionary<string, string> { { "NatoMember", natoCommunity.Nations.Contains(nation).ToString() } }
                })
                .OrderBy(nation => nation.Text);
        }

        /// <inheritdoc/>
        public IEnumerable<DataSelectListItem> GetDelegations()
        {
            var natoCommunity = _unitOfWork.GetRepository<Community>().GetNatoCommunity();
            return _unitOfWork.GetRepository<Nation>()
                .Get()
                .Where(nation => nation.IsNatoNation)
                .Select(nation => new DataSelectListItem
                {
                    Value = nation.Id.ToString(),
                    Text = nation.Name,
                    DataAttributes = new Dictionary<string, string> { { "NatoMember", natoCommunity.Nations.Contains(nation).ToString() } }
                })
                .OrderBy(nation => nation.Text);
        }

        /// <inheritdoc/>
        public SelectList GetCandidateHods(Account groupAccount)
        {
            var availableHods = new List<Account>();

            availableHods = _unitOfWork.GetRepository<Account>()
                .Get(account => account.Status == AccountStatus.Activated)
            .Where(account => account.Role == AccountRole.User)
            .Where(account => account.Group.Id == groupAccount.Group.Id)
                .Where(account => account.User.GetUserOwner().Id == groupAccount.User.GetUserOwner().Id)
                .Where(account => account.Id != groupAccount.Id)
                .ToList();

            return new SelectList(availableHods, "Id", "User.DisplayName");
        }
    }
}