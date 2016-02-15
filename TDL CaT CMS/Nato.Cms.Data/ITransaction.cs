using System;

namespace Nato.Cms.Data
{
    /// <summary>
    /// Interface for database transaction contexts.
    /// </summary>
    public interface ITransaction : IDisposable
    {
        void Commit();

        void Rollback();
    }
}
