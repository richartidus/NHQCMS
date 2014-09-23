using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests for the <see cref="MeetingFactory"/>class
    /// </summary>
    [TestClass]
    public class MeetingFactory_Tests
    {

        /// <summary>
        /// Ensures the factory can handle the creation of the first meeting
        /// </summary>
        [TestMethod]
        public void CreateFirstMeeting_Test()
        {
            var factory = new MeetingFactory();
            var meeting = factory.Create(null);
        }
    }
}
