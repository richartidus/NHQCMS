using Microsoft.SharePoint.Client;

namespace Nato.Cms.SharePoint.Extensions
{
    /// <summary>
    /// Extension methods for the SharePoint ClientContext class.
    /// </summary>
    internal static class ClientContextExtensions
    {
        /// <summary>
        /// Loads the passed ClientObject and then immediately calls ExectueQuery.
        /// </summary>
        /// <param name="clientContext">The ClientContext being extended.</param>
        /// <param name="clientObject">The ClientObject to immediately load.</param>
        public static void LoadAndExecute(this ClientContext clientContext, ClientObject clientObject)
        {
            clientContext.Load(clientObject);
            clientContext.ExecuteQuery();
        }
    }
}
