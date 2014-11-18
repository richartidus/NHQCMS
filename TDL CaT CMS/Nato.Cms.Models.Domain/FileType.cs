namespace Nato.Cms.Models.Domain
{
    public class FileType: DataStoreEntityBase<FileType,int>
    {
        public string FileExtension { get; private set; }
        public string TemplateExtension { get; private set; }
        public string TypeName { get; private set; }

        protected FileType() { }

        public FileType(string type, string fileExtension, string templateExtension)
        {
            FileExtension = fileExtension;
            TemplateExtension = templateExtension;
            TypeName = type;
        }
    }
}
