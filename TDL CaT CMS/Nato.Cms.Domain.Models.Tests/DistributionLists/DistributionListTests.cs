using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.DistributionLists;

namespace Nato.Cms.Domain.Models.Tests.DistributionLists
{
    /// <summary>
    /// Unit tests for <see cref="DistributionList"/>.
    /// </summary>
    [TestClass]
    public class DistributionListTests
    {
        /// <summary>
        /// Value considered valid for <see cref="DistributionList.Name"/>.
        /// </summary>
        private const string ValidName = "Distribution List Name";

        /// <summary>
        /// Valid <see cref="DistributionList"/> that is reset at the start of each test.
        /// </summary>
        private DistributionList _validDistributionList;

        /// <summary>
        /// Initializes test objects before each test.
        /// </summary>
        [TestInitialize]
        public void InitializeTest()
        {
            _validDistributionList = new DistributionList(ValidName);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="DistributionList"/> sets <see cref="DistributionList.Name"/>.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsName()
        {
            _validDistributionList = new DistributionList(ValidName);
            Assert.AreEqual(ValidName, _validDistributionList.Name);
        }

        /// <summary>
        /// Ensures <see cref="DistributionList.Name"/> sets valid names.
        /// </summary>
        [TestMethod]
        public void Name_Valid_Sets()
        {
            _validDistributionList.Name = ValidName;
            Assert.AreEqual(ValidName, _validDistributionList.Name);
        }

        /// <summary>
        /// Ensures <see cref="DistributionList.Name"/> throws if a white space only value is provided.
        /// </summary>
        [TestMethod]
        public void Name_WhiteSpace_Throws()
        {
            var whiteSpaceNames = new[]
            {
                string.Empty,
                " ",
                "\r\n",
                "         \r\n",
                " \r\n    "
            };

            foreach (var whiteSpaceName in whiteSpaceNames)
            {
                try
                {
                    _validDistributionList.Name = whiteSpaceName;
                    Assert.Fail($"{nameof(ArgumentException)} not thrown for value '{whiteSpaceName}'.");
                }
                catch (ArgumentException exception)
                {
                    Assert.AreEqual(nameof(DistributionList.Name), exception.ParamName);
                }
            }
        }

        /// <summary>
        /// Ensures <see cref="DistributionList.Name"/> throws if a null value is provided.
        /// </summary>
        [TestMethod]
        public void Name_Null_Throws()
        {
            try
            {
                _validDistributionList.Name = null;
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentException exception)
            {
                Assert.AreEqual(nameof(DistributionList.Name), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="DistributionList.Name"/> throws if a value exceed the maximum allowed length.
        /// </summary>
        [TestMethod]
        public void Name_ExceedsMaximumLength_Throws()
        {
            var longName = new string('a', DistributionList.NameMaxLength + 1);

            try
            {
                _validDistributionList.Name = longName;
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentException exception)
            {
                Assert.AreEqual(nameof(DistributionList.Name), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="DistributionList.Name"/> removes any trailing white space from values.
        /// </summary>
        [TestMethod]
        public void Name_TrailingWhiteSpace_Trims()
        {
            const string validName = "Valid Name";
            var trailingWhiteSpaceNames = new[]
            {
                $"    {validName}",
                $"{validName}   ",
                $"  {validName}  "
            };

            foreach (var trailingWhiteSpaceName in trailingWhiteSpaceNames)
            {
                _validDistributionList.Name = trailingWhiteSpaceName;
                Assert.AreEqual(validName, _validDistributionList.Name);
            }
        }
    }
}
