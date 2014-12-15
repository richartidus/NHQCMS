using Nato.Cms.Models.Domain;
namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Inherits the basic repository, If you want something then use LINQ for example: .Get.Where().
    /// </summary>
    public interface IAgendaRepository: IBasicRepository<Agenda, int> { }
}
