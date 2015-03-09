namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Model used when joining the Document and FileRevision repositories in queries.
    /// </summary>
    public class JoinedDocumentFileRevision
    {
        /// <summary>
        /// The FileRevision part of the join.
        /// </summary>
        public readonly FileRevision FileRevision;

        /// <summary>
        /// The Document part of the join.
        /// </summary>
        public readonly Document Document;

        /// <summary>
        /// Creates a object to hold a file revision and its associated document.
        /// </summary>
        /// <param name="fileRevision">The file revision.</param>
        /// <param name="document">The document related to the file revision.</param>
        public JoinedDocumentFileRevision(FileRevision fileRevision, Document document)
        {
            FileRevision = fileRevision;
            Document = document;
        }
    }
}
