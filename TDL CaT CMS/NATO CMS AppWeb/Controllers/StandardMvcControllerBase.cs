using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.Data;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Base class containing common functinality for stanard controllers in the CMS
    /// </summary>
    /// <typeparam name="TPrimaryRepository">The primary repository type the controller uses</typeparam>
    public abstract class StandardMvcControllerBase<TPrimaryRepository>:Controller
        where TPrimaryRepository:IBasicRepository

    {
        /// <summary>
        /// Primary repository the controller uses 
        /// </summary>
        protected TPrimaryRepository PrimaryRepository { get; set; }

        /// <summary>
        /// Has this been disposed
        /// </summary>
        private bool m_disposed = false;

        /// <summary>
        /// Standard constructor
        /// </summary>
        /// <param name="primaryRepository">Primary controller repository</param>
        protected StandardMvcControllerBase(TPrimaryRepository primaryRepository)
        {
            PrimaryRepository = primaryRepository;
        }

        /// <summary>
        /// Disposes of the object
        /// </summary>
        /// <param name="disposing"></param>
        protected override void Dispose(bool disposing)
        {
            if (m_disposed) 
                return;

            if (disposing)
            {
                 PrimaryRepository.Dispose();   
            }
            m_disposed = true;
            base.Dispose(disposing);
        }
    }
    }
