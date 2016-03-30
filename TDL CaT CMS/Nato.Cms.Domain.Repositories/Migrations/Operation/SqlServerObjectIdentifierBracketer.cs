namespace Nato.Cms.Domain.Repositories.Migrations.Operation
{
    /// <summary>
    /// Adds square brackets to sql server object names
    /// e.g. dbo.user = [dbo].[user]
    /// </summary>
    public class SqlServerObjectIdentifierBracketer
    {
        /// <summary>
        /// Adds brackets to an sql server object name
        /// </summary>
        /// <param name="name">Name of of the object</param>
        /// <returns>Bracketed name</returns>
        /// <remarks>Will account for identifiers upto and including database name</remarks>
        public string BracketName(string name)
        {
            var identifiers = name.Split('.');

            string bracketedName = string.Empty;

            foreach (var identifier in identifiers)
            {
                if (bracketedName != string.Empty)
                {
                    bracketedName = string.Format("{0}.[{1}]", bracketedName, identifier);
                }
                else
                {
                    bracketedName = string.Format("[{0}]", identifier);
                }
            }

            return bracketedName;
        }
    }
}
