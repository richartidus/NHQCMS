using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.Domain.Models.Tests.NTDLIP
{
    /// <summary>
    /// Unit tests for <see cref="Service"/>.
    /// </summary>
    [TestClass]
    public class ServiceTests
    {
        /// <summary>
        /// Ensures that the name of the <see cref="Service"/> gets set when given a valid name.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_WithValidName_SetName()
        {
            string serviceName = "ServiceName";

            Service service = new Service(serviceName);

            Assert.AreEqual(serviceName, service.Name);
        }

        /// <summary>
        /// Ensures that the Id of the <see cref="Service"/> gets set when given a valid Id.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_WithValidId_SetId()
        {
            string serviceName = "ServiceName";
            int id = 69;

            Service service = new Service(serviceName, id);

            Assert.AreEqual(id, service.Id);
        }
    }
}
