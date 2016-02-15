namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Enum that will be used to track what type of external IMS document is being generated
    /// </summary>
    public enum NewExternalImsDocumentType : byte
    {
        IMSWM = 0, 

        IMSM = 1, 

        MCM = 2, 
    }
}
