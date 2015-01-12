using System;

namespace Nato.Cms.Models.Domain.Tests.Mocks
{
    /// <summary>
    /// Mock entity to test abstract class <see cref="DatabaseEntityBase"/>
    /// </summary>
    public class DatabaseEntityBaseMock : DataStoreEntityBase<DatabaseEntityBaseMock,Guid>
    {
        /// <summary>
        /// Standard Constructor
        /// </summary>
        /// <param name="id"></param>
        public DatabaseEntityBaseMock(Guid id) : base(id) { }
    }
    /// <summary>
    /// Second mock class inheriting from <see cref="DatabaseEntityBase"/> for equality tests
    /// </summary>
    public class DatabaseEntityBaseMockTwo : DataStoreEntityBase<DatabaseEntityBaseMockTwo, Guid>
    {
        public DatabaseEntityBaseMockTwo(Guid id) : base(id) { }
    }


}
