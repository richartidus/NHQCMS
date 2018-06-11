using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.MeetingServices.Interface
{
    /// <summary>
    /// Interface for services that interact with <see cref="Meeting"/> entities.
    /// </summary>
    public interface IMeetingService : IBaseDbEntityService<Meeting>
    {
    }
}
