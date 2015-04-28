namespace Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration
{
    public interface ITransformer
    {
        void Transform(string source_path, string destination_path, string template_path, string xslt_path);

    }
}
