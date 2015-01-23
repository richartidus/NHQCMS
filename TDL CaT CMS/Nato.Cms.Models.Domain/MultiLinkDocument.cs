namespace Nato.Cms.Models.Domain
{
    public class MultiLinkDocument:ChangeProposal
    {
        public int MlNumber { get; private set; }

        protected MultiLinkDocument() { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mlNumber"></param>
        /// <param name="configItemId"></param>
        /// <param name="changePropNumber"></param>
        /// <param name="docTypeId"></param>
        /// <param name="nationId"></param>
        /// <param name="id"></param>
        public MultiLinkDocument(int mlNumber,int configItemId,int changePropNumber,int docTypeId,int nationId, int id = default(int)) : base(configItemId,changePropNumber,docTypeId,nationId,id)
        {
            MlNumber = mlNumber;
        }
    }
}
