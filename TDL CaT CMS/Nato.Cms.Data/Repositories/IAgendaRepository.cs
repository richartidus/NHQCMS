using Nato.Cms.Models.Domain;
namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Inherits the basic repository, If you want something then use linq .Get.Where().
    /// </summary>
    public interface IAgendaRepository: IBasicRepository<Community, int>
    {

    }
}
