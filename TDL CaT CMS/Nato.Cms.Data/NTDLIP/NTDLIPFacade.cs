using Nato.Cms.Data.NTDLIP.Repositiories.Interfaces;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;

namespace Nato.Cms.Data.NTDLIP
{
    public class NTDLIPFacade
    {
        public IServiceRepository ServiceRepository;
        public IPlatformRepository PlatformRepository;
        public IPlatformRoleRepository PlatformRoleRepository;
        public IPriorityRepository PriorityRepository;
        public IPlatformVersionRepository PlatformVersionRepository;
        public ICategoryRepository CategoryRepository;
        public IDataLinkRepository DataLinkRepository;
        public IPlatformDataLinkPriorityRepository PlatformDataLinkPriorityRepository;
        public IParticipatingEntityRepository ParticipatingEntityRepository;

        public NTDLIPFacade(IServiceRepository serviceRepository,
            IPlatformRepository platformRepository,
            IPlatformRoleRepository platformRoleRepository,
            IPriorityRepository priorityRepository,
            IPlatformVersionRepository platformVersionRepository,
            ICategoryRepository categoryRepository,
            IDataLinkRepository dataLinkRepository,
            IPlatformDataLinkPriorityRepository platformDataLinkPriorityRepository,
            IParticipatingEntityRepository participatingEntityRepository)
        {
            ServiceRepository = serviceRepository;
            PlatformRepository = platformRepository;
            PlatformRoleRepository = platformRoleRepository;
            PriorityRepository = priorityRepository;
            PlatformVersionRepository = platformVersionRepository;
            CategoryRepository = categoryRepository;
            DataLinkRepository = dataLinkRepository;
            PlatformDataLinkPriorityRepository = platformDataLinkPriorityRepository;
            ParticipatingEntityRepository = participatingEntityRepository;
        }
    }
}
