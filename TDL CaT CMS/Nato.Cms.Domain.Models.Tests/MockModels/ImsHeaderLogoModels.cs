namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    public static class ImsHeaderLogoModels
    {
        /// <summary>
        /// Gets an IMS Header Logo considered to be valid in tests.
        /// </summary>
        /// <param name="id">Id of the header logo.</param>
        /// <param name="name">Name of the header logo.</param>
        /// <returns>Valid IMS header log.</returns>
        public static ImsHeaderLogo GetValidImsHeaderLogo(int id = 1, string name = "Example IMS Header Logo")
        {
            var imsHeaderLogo = new ImsHeaderLogo(id)
            {
                DisplayName = name,
                ImsDocumentType = DocumentTypeModels.GetValidImsDocumentType(),
                ImageFileName = "example.png"
            };

            return imsHeaderLogo;
        }
    }
}
