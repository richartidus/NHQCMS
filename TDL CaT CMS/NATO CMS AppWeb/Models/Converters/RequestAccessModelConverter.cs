using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models.Converters
{
    public static class RequestAccessModelConverter
    {
        public static AccessRequest ToAccessRequest(RequestAccessViewModel viewModel)
        {
            var accessRequest = new AccessRequest
            {
                AdditionalEmail  = viewModel.AdditionalEmail,
                Email            = viewModel.Email,
                AddressLine1     = viewModel.AddressLine1,
                AddressLine2     = viewModel.AddressLine2,
                AddressLine3     = viewModel.AddressLine3,
                AssociatedBodyId = viewModel.AssociatedBodyId,
                City             = viewModel.City,
                CountryId        = viewModel.CountryId,
                Fax              = viewModel.Fax,
                FirstName        = viewModel.FirstName,
                GroupId          = viewModel.GroupId,
                Id               = viewModel.Id,
                LastName         = viewModel.LastName,
                Nationality      = viewModel.Nationality,
                NationId         = viewModel.NationId,
                NsnDsn           = viewModel.NsnDsn,
                Organisation     = viewModel.Organisation,
                OrganisationId   = viewModel.OrganisationId,
                Phone            = viewModel.Phone,
                Position         = viewModel.Position,
                RankId           = viewModel.RankId,
                RankTitle        = viewModel.RankTitle,
                RankTitleId      = viewModel.RankTitleId,
                State            = viewModel.State,
                Status           = viewModel.Status,
                SubStatus        = viewModel.SubStatus,
                TitleId          = viewModel.TitleId,
                UserType         = viewModel.UserType,
                ZipCode          = viewModel.ZipCode
            };

            return accessRequest;
        }
    }
}