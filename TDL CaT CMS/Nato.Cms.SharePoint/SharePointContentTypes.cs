namespace Nato.Cms.SharePoint
{
    public sealed class SharePointContentTypes
    {
        private readonly int m_value;
        private readonly string m_contentTypeId;

        public static readonly SharePointContentTypes WORKING_PAPER = 
            new SharePointContentTypes(1, "0x010100A4227B11226946D3AE103A1282F39DF3006349C0E906D44376B9A4BF54E2DAEB4E");

        private SharePointContentTypes(int value, string contentTypeId)
        {
            m_value = value;
            m_contentTypeId = contentTypeId;
        }

        public string GetId()
        {
            return m_contentTypeId;
        }
    }
}
