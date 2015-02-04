using System;

namespace Nato.Cms.Models.Domain.NTDLIP
{
    public class PlatformVersion:DataStoreEntityBase<PlatformVersion,int>
    {
        public string Name { get; private set; }
        public string Comment { get; private set; }
        public DateTime? StartDate { get; private set; }
        public DateTime? EndDate { get; private set; }

        protected PlatformVersion() { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="comment"></param>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <param name="id"></param>
        public PlatformVersion(string name, string comment,DateTime? start, DateTime? end,int id=default(int)):base(id)
        {
            Name = name;
            Comment = comment;
            StartDate = start;
            EndDate = end;
        }
    }
}
