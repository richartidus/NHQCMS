using Microsoft.SharePoint.Client;

namespace Nato.Cms.Domain.Services.SharePointServices.CalendarServices.CamlQueries
{
    /// <summary>
    /// Query templates for <see cref="CamlQuery"/> entities.
    /// </summary>
    public class CalendarCamlQuery
    {
        /// <summary>
        /// The query template for retrieving events.
        /// </summary>
        public const string GetEvents = @"
<View>
	<Query>
		<Where >
			<And>
				<Geq>
					<FieldRef Name='EndDate'/>
					<Value Type = 'DateTime' >{0}</Value>
				</Geq>
				<Leq>
					<FieldRef Name = 'EventDate' />
					<Value Type = 'DateTime'>{1}</Value>
				</Leq>
			</And>
		</Where>
	</Query>
</View>";
    }
}
