using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using Nato.Cms.App.Web.Models;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Responsible for saving a <see cref="Group"/> logo onto the file system
    /// </summary>
    public class LogoHelper
    {
        /// <summary>
        /// View model from the server
        /// </summary>
        private LogoViewModel m_viewModel;

        /// <summary>
        /// Local store for the image path of where to save
        /// </summary>
        private string m_imagePath;

        /// <summary>
        /// Local store for the server path
        /// </summary>
        private string m_serverPath;

        /// <summary>
        /// Saves a valid image to a location on disk
        /// </summary>
        public LogoHelper SaveToFile(string serverPath)
        {
            m_serverPath = serverPath;
            DetermineImageSaveLocation();
            m_viewModel.Image.SaveAs(m_imagePath);
            return this;
        }

        /// <summary>
        /// Store the data from the view
        /// </summary>
        /// <param name="viewModel">Containing the view</param>
        /// <returns>This <see cref="LogoHelper"/></returns>
        public LogoHelper SetViewModel(LogoViewModel viewModel)
        {
            m_viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Given the <see cref="m_groupLogoDirectory"/> and the <see cref="File.Image"/> file name
        /// construct the file path of the save location
        /// </summary>
        private void DetermineImageSaveLocation()
        {
            m_imagePath = Path.Combine(m_serverPath, m_viewModel.Image.FileName);
        }

        /// <summary>
        /// Returns the path of the image so that the group can know where the image is
        /// </summary>
        /// <returns>URI to the image</returns>
        public override string ToString()
        {
            return m_imagePath;
        }
    }
}