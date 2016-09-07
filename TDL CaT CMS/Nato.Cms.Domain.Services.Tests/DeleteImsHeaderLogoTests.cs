using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.Tests
{
    /// <summary>
    /// Tests for Deleting IMS Logo Headers with the <see cref="IImsHeaderLogoFileService"/>
    /// </summary>
    [TestClass]
    public class DeleteImsHeaderLogoTests
    {
        /// <summary>
        /// Path used when constructing an <see cref="ImsHeaderLogoFileSystemService.ImsHeaderLogoFileSystemService"/>
        /// </summary>
        private const string Path = @"test/path\somewhere";

        /// <summary>
        /// Id of the example <see cref="ImsHeaderLogo"/>
        /// </summary>
        private const int Id = 8;

        /// <summary>
        /// Get the correct file path including the file name
        /// </summary>
        public string FileLocation
        {
            get { return string.Format("{0}/{1}", Path, GetExampleImsHeaderLogoObject().ImageFileName); }
        }

        /// <summary>
        /// Get an example ImsLogoHeader for use in unit testing
        /// </summary>
        /// <returns>An <see cref="ImsHeaderLogo"/> with a Display Name and Image File Name</returns>
        private ImsHeaderLogo GetExampleImsHeaderLogoObject()
        {
            var imsHeaderLogo = new ImsHeaderLogo(Id)
            {
                DisplayName = "Test IMS Header Logo",
                ImageFileName = "test.jpg"
            };

            return imsHeaderLogo;
        }

        /// <summary>
        /// When the Delete command is issued, the reference to the IMS Header Logo should be removed from the database
        /// </summary>
        [TestMethod]
        public void DeleteImsHeaderLogo_RemovesImsHeaderLogo_FromDatabase()
        {
            bool itemWasDeletedFromDatabase = false;
            var imsHeaderLogoRepository = new Mock<GenericRepository<ImsHeaderLogo>>();
            imsHeaderLogoRepository.Setup(ims => ims.Delete(Id))
                .Callback(() => itemWasDeletedFromDatabase = true);
            IImsHeaderLogoFileService imsHeaderLogoService =
                new ImsHeaderLogoFileSystemService.ImsHeaderLogoFileSystemService(imsHeaderLogoRepository.Object, Path);

            imsHeaderLogoService.DeleteImsHeaderLogo(GetExampleImsHeaderLogoObject(), new Mock<IFileSystem>().Object);

            Assert.IsTrue(itemWasDeletedFromDatabase);
        }

        /// <summary>
        /// Test that when removing an ims logo header, that the file is removed from the disk
        /// </summary>
        [TestMethod]
        public void DeleteImsHeaderLogo_RemovesImsHeaderLogo_FromFileSystem()
        {
            bool itemWasDeletedFromFileSystem = false;
            var imsHeaderLogoRepository = new Mock<GenericRepository<ImsHeaderLogo>>();
            IImsHeaderLogoFileService imsHeaderLogoService =
                new ImsHeaderLogoFileSystemService.ImsHeaderLogoFileSystemService(imsHeaderLogoRepository.Object, Path);
            var mockFileSystem = new Mock<IFileSystem>();
            mockFileSystem.Setup(IO => IO.Delete(FileLocation))
                .Callback(() => itemWasDeletedFromFileSystem = true);

            imsHeaderLogoService.DeleteImsHeaderLogo(GetExampleImsHeaderLogoObject(), mockFileSystem.Object);

            Assert.IsTrue(itemWasDeletedFromFileSystem);
        }
    }
}
