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
    public abstract class StandardMvcControllerBase<TPrimaryRepository>:Controller where TPrimaryRepository:IBasicRepository
    {
        /// <summary>
        /// Primary repository the controller uses 
        /// </summary>
        protected TPrimaryRepository m_PrimaryRepository { get; set; }

        /// <summary>
        /// Standard constructor
        /// </summary>
        /// <param name="primaryRepository">Primary controller repository</param>
        protected StandardMvcControllerBase(TPrimaryRepository primaryRepository)
        {
            m_PrimaryRepository = primaryRepository;
        }

    }
    }
