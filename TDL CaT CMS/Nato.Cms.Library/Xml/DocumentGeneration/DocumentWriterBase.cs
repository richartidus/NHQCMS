using Nato.Cms.Library.Xml.DocumentGeneration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Borwell.Library.Xml.DocumentGeneration
{
    /// <summary>
    /// Base implementation of the <see cref="IDocumentWriter"/> interface that other classes can inherit without reimplementing the basics
    /// </summary>
    public abstract class DocumentWriterBase : IDocumentWriter, IDisposable
    {


        private WordprocessingDocumentFacade m_WordDocumentFacade = default(WordprocessingDocumentFacade);

        /// <summary>
        /// The underlying word document that the writer will write to 
        /// </summary>
        protected WordprocessingDocumentFacade WordDocumentFacade
        {
            get
            {
                return m_WordDocumentFacade;
            }
            private set
            {
                m_WordDocumentFacade = value;
            }
        }

        /// <summary>
        /// Name of the document
        /// </summary>
        public string DocumentName { get; private set; }

        private bool m_Disposed = false;

        protected DocumentWriterBase(string documentName, WordprocessingDocumentFacade document)
        {
            WordDocumentFacade = document;
            DocumentName = documentName;
        }

        public virtual void WriteDocument(string saveLocation)
        {
            WordDocumentFacade.WriteDocument(saveLocation, DocumentName);
        }

        public virtual void WriteDocument(Stream stream)
        {
            WordDocumentFacade.WriteDocument(stream);
        }

        #region IDisposalMembers

        /// <summary>Disposes of this object</summary>
        public virtual void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>Method call that carries out the object disposal</summary>
        /// <param name="disposing"></param>
        protected virtual void Dispose(bool disposing)
        {
            if (!this.m_Disposed)
            {
                if (WordDocumentFacade != default(WordprocessingDocumentFacade))
                {
                    WordDocumentFacade.Dispose();
                }

                WordDocumentFacade = null;
                this.m_Disposed = true;
            }
        }

        #endregion
    }
}
