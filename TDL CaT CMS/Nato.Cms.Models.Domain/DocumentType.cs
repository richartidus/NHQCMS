using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Document Types supported by CMS
    /// </summary>
    public class DocumentType : DataStoreEntityBase<DocumentType, int>
    {
        public string Name { get; set; }
        public string Abbreviation { get; set; }
        public string Title { get; set; }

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

        public DocumentType(List<string> tags, string name, string title,string abbreviation, int id = default(int)) : base(id)
        {
            ParagraphTags = tags;
            Name = name;
            Title = title;
            Abbreviation = abbreviation;
        }
    }
}
