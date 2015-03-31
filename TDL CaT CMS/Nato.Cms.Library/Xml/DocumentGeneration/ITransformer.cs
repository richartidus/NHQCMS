using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace Borwell.Library.Xml.DocumentGeneration
{
    public interface ITransformer
    {
        void Transform(string source_path, string destination_path, string template_path, string xslt_path);

    }
}
