using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Base class from which other MVC controllers in the application can inherit from 
    /// </summary>
    public abstract class CmsController:Controller
    {
        /// <summary>
        /// Primary repository the controller uses 
        /// </summary>
        protected readonly UnitOfWork UnitOfWork;

        /// <summary>
        /// Returns a repository for entity for specified Type
        /// </summary>
        /// <returns></returns>
        protected GenericRepository<T> GetRepository<T>() where T : DataStoreEntityBase
        {
            var repository = UnitOfWork.GetRepository<T>();
            return repository;
        }
             
        /// <summary>
        /// Standard constructor
        /// </summary>
        /// <param name="primaryRepository">Primary controller repository</param>
        protected CmsController(UnitOfWork unitOfWork)
        {
            UnitOfWork = unitOfWork;
        }
    }
}