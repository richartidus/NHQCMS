using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.App.Web.NTDLIP.Models.Builders
{
    /// <summary>
    /// Builds a <see cref="UpdatePlatformModalViewModel"/>.
    /// </summary>
    public class UpdatePlatformModalViewModelBuilder
    {
        /// <summary>
        /// The platform that the view model will represent.
        /// </summary>
        private Platform _platform;

        /// <summary>
        /// Sets the <see cref="Platform"/> to build for.
        /// </summary>
        /// <param name="platform">Platform building for.</param>
        /// <returns>Updated builder.</returns>
        public UpdatePlatformModalViewModelBuilder SetPlatform(Platform platform)
        {
            _platform = platform;
            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>Built view model.</returns>
        public UpdatePlatformModalViewModel Build()
        {
            var viewModelBuilding = new UpdatePlatformModalViewModel
            {
                Id = _platform.Id,
                Nation = _platform.Owner.Name,
                Name = _platform.Name,
                ServiceId = _platform.Service.Id,
                Version = _platform.Version,
                RoleId = _platform.Role.Id,
                Comment = _platform.Comment,
                RetirementYear = _platform.RetirementDate?.Year,
                ReleaseDate = _platform.SourceReleaseDate.Year
            };

            return viewModelBuilding;
        }
    }
}