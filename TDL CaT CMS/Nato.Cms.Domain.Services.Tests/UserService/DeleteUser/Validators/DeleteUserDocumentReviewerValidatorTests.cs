using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.DGWM.Interfaces;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;

namespace Nato.Cms.Domain.Services.Tests.UserService.DeleteUser.Validators
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserDocumentReviewerValidator"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserDocumentReviewerValidatorTests
    {
        /// <summary>
        /// Mock <see cref="IDgwmWorkflowService"/> for use in tests.
        /// </summary>
        private Mock<IDgwmWorkflowService> _mockReviewWorkflowService;

        /// <summary>
        /// A <see cref="User"/> that is  current <see cref="DgwmWorkflowReviewLine.Reviewer"/> of any <see cref="Document"/>s.
        /// </summary>
        private User _currentReviewer;
    }
}
