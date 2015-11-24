using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Abstract factory that factories building a view for creating new Ims Documents can inherit from 
    /// </summary>
    public class NewImsDocumentViewModelFactoryBase<T> : NewDocumentViewModelFactoryBase<T> where T : NewImsDocumentViewModel, new()
    {
        /// <summary>
        /// Ims document view model that is currently being built
        /// </summary>
        private T m_viewModelBeingBuilt;
        
        /// <summary>
        /// Factory that builds a new Ims document view model
        /// </summary>
        /// <param name="unitOfWork">Unit of work to be used by the factory</param>
        /// <param name="currentUser">User the view is for</param>
        protected NewImsDocumentViewModelFactoryBase(UnitOfWork unitOfWork, SystemUser currentUser)
            : base(unitOfWork, currentUser)
        {
        }

        /// <summary>
        /// Builds a new document view model
        /// </summary>
        /// <returns>New view model</returns>
        public override T Build()
        {
            throw new NotImplementedException();
        }

    }
}