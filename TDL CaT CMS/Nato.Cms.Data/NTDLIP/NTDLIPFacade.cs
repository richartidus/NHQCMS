using Nato.Cms.Data.NTDLIP.Repositiories.Interfaces;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;

namespace Nato.Cms.Data.NTDLIP
{
    public class NtdlipFacade
    {
        public IServiceRepository ServiceRepository;
        public IPlatformRepository PlatformRepository;
        public IPlatformRoleRepository PlatformRoleRepository;
        public IDataLinkImplementationPriorityRepository DataLinkImplementationPriorityRepository;
        public ICategoryRepository CategoryRepository;
        public IDataLinkRepository DataLinkRepository;
        public IPlatformDataLinkPriorityRepository PlatformDataLinkPriorityRepository;
        public IParticipatingEntityRepository ParticipatingEntityRepository;

        public NtdlipFacade(IServiceRepository serviceRepository,
            IPlatformRepository platformRepository,
            IPlatformRoleRepository platformRoleRepository,
            IDataLinkImplementationPriorityRepository dataLinkImplementationPriorityRepository,
            ICategoryRepository categoryRepository,
            IDataLinkRepository dataLinkRepository,
            IPlatformDataLinkPriorityRepository platformDataLinkPriorityRepository,
            IParticipatingEntityRepository participatingEntityRepository)
        {
            ServiceRepository = serviceRepository;
            PlatformRepository = platformRepository;
            PlatformRoleRepository = platformRoleRepository;
            DataLinkImplementationPriorityRepository = dataLinkImplementationPriorityRepository;
            CategoryRepository = categoryRepository;
            DataLinkRepository = dataLinkRepository;
            PlatformDataLinkPriorityRepository = platformDataLinkPriorityRepository;
            ParticipatingEntityRepository = participatingEntityRepository;
        }
    }
}
