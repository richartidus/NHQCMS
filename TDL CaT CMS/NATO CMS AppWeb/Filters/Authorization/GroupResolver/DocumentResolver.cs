using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    class DocumentResolver : BaseGroupResolver
    {
        public DocumentResolver(UnitOfWork unitOfWork) : base(unitOfWork) { }

        public override Group GetGroup(int sourceObjectId)
        {
            var document = UnitOfWork.GetRepository<Document>().Get(sourceObjectId);
            return document.SubmittedTo();
        }
    }
}