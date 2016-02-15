namespace Nato.Cms.Models.Domain.Tests.Mocks
{
    /// <summary>
    /// Mock entity to test abstract class <see cref="DatabaseEntityBase"/>
    /// </summary>
    public class DatabaseEntityBaseMock : DataStoreEntityBase
    {
        /// <summary>
        /// Standard Constructor
        /// </summary>
        /// <param name="id"></param>
        public DatabaseEntityBaseMock(int id)
            : base(id)
        {
        }
    }

    /// <summary>
    /// Second mock class inheriting from <see cref="DatabaseEntityBase"/> for equality tests
    /// </summary>
    public class DatabaseEntityBaseMockTwo : DataStoreEntityBase
    {
        public DatabaseEntityBaseMockTwo(int id)
            : base(id)
        {
        }
    }
}
