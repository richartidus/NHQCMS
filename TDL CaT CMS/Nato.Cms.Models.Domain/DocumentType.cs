using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Document Types supported by CMS
    /// </summary>
    public class DocumentType : DataStoreEntityBase<DocumentType, int>
    {
        public string Name { get; private set; }
        public string Abbreviation { get; private set; }
        public string Title { get; private set; }

        [ForeignKey("FileType")]
        public int FileTypeId { get; private set; }

        public List<string> ParagraphTags
        {
            get { return Tags.Split('|').ToList(); }
            set
            {
                StringBuilder builder = new StringBuilder();
                value.ForEach(v=>builder.Append(v+"|"));
                Tags = builder.ToString().Remove(builder.ToString().Length - 1);
            }
        }

        public string Tags { get; private set; }

        protected DocumentType() { }

        public DocumentType(List<string> tags, string name, string title,string abbreviation,int fileTypeId, int id = default(int)) : base(id)
        {
            ParagraphTags = tags;
            Name = name;
            Title = title;
            Abbreviation = abbreviation;
            FileTypeId = fileTypeId;
        }

        public virtual FileType FileType { get; set; }
    }
}
