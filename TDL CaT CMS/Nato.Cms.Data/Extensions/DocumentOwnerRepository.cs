using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Contains extensions to generic repository to make it a document owner repository
    /// </summary>
    public static class DocumentOwnerRepository
    {
        /// <summary>
        /// Returns only document owners of the specified type
        /// </summary>
        /// <typeparam name="TDocumentOwner"></typeparam>
        /// <param name="includeArchive"></param>
        /// <returns></returns>
        public static IEnumerable<TDocumentOwner> Get<TDocumentOwner>(this GenericRepository<DocumentOwner> repository, bool includeArchive = false)
            where TDocumentOwner : DocumentOwner
        {
            var allDocumentOwners = repository.Get();
            var filteredOwners = allDocumentOwners.OfType<TDocumentOwner>();
            return filteredOwners;
        }

        /// <summary>
        /// Gets the document owner of specified type
        /// </summary>
        /// <typeparam name="TDocumentOwner"></typeparam>
        /// <param name="repository"></param>
        /// <returns></returns>
        public static TDocumentOwner Get<TDocumentOwner>(this GenericRepository<DocumentOwner> repository, int id)
            where TDocumentOwner : DocumentOwner
        {
            var entity = repository.Get(id) as TDocumentOwner;

            if (entity == null)
                throw new EntityNotFoundException("An entity was found but wasn't of the correct type");
            return entity;
        }

        /// <summary>
        /// Gets the DLS (Data Link Support Staff) Document Owner
        /// </summary>
        /// <param name="repository">Instance of the repository to extend</param>
        /// <returns>The DLS (Data Link Support Staff) Document Owner</returns>
        public static DocumentOwner GetDataLinkSupportStaffOwner(this GenericRepository<DocumentOwner> repository)
        {
            const string dataLinkSupportAbbreviation = "DLS";
            var dataLinkSupport = repository.Get(m => m.Abbreviation == dataLinkSupportAbbreviation).FirstOrDefault();
            if (dataLinkSupport == null)
            {
                throw new EntityNotFoundException("Data Link Support Document Owner not found.");
            }

            return dataLinkSupport;
        }

        /// <summary>
        /// Gets the ACO (Allied Command Operations) Document Owner
        /// </summary>
        /// <param name="repository">Instance of the repository to extend</param>
        /// <returns>The ACO (Allied Command Operations) Document Owner</returns>
        public static DocumentOwner GetACOStaffOwner(this GenericRepository<DocumentOwner> repository)
        {
            const string dataLinkSupportAbbreviation = "ACO";
            var acoBody = repository.Get(m => m.Abbreviation == dataLinkSupportAbbreviation).FirstOrDefault();
            if (acoBody == null)
            {
                throw new EntityNotFoundException("Allied Command Operations Document Owner not found.");
            }

            return acoBody;
        }

        /// <summary>
        /// Gets the ACT (Allied Command Transformation) Document Owner
        /// </summary>
        /// <param name="repository">Instance of the repository to extend</param>
        /// <returns>The ACT (Allied Command Transformation) Document Owner</returns>
        public static DocumentOwner GetACTStaffOwner(this GenericRepository<DocumentOwner> repository)
        {
            const string dataLinkSupportAbbreviation = "ACT";
            var actBody = repository.Get(m => m.Abbreviation == dataLinkSupportAbbreviation).FirstOrDefault();
            if (actBody == null)
            {
                throw new EntityNotFoundException("Allied Command Transformation Document Owner not found.");
            }

            return actBody;
        }

        /// <summary>
        /// Gets the valid NATO document owners for NTDLIP
        /// </summary>
        /// <param name="repository">Instance of the repository to extend</param>
        /// <returns>List of valid NATO document owners for NTDLIP</returns>
        public static IEnumerable<DocumentOwner> GetNTDLIPNatoDocumentOwners(this GenericRepository<DocumentOwner> repository)
        {
            const string dataLinkSupportAbbreviation = "DLS";
            var natoBodies = Get<NatoBody>(repository).ToList();
            var dataLinkSupport = repository.Get(m => m.Abbreviation == dataLinkSupportAbbreviation).FirstOrDefault();
            if (dataLinkSupport == null)
            {
                throw new EntityNotFoundException("Data Link Support Document Owner not found.");
            }

            var documentOwners = new List<DocumentOwner>();
            foreach (var natoBody in natoBodies)
            {
                documentOwners.Add(natoBody);
            }
            documentOwners.Add(dataLinkSupport);

            return documentOwners;
        }

    }
}



    
