using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Editors.ActioneeList;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.NewModal;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.NewModal
{
    /// <summary>
    /// Unit tests for <see cref="NewRecordActionItemDomainModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class NewRecordActionItemDomainModelBuilderTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="NewRecordActionItemDomainModelBuilder"/> throws if a null
        /// <see cref="UnitOfWork"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullUnitOfWork_Throws()
        {
            try
            {
                new NewRecordActionItemDomainModelBuilder(null, null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="NewRecordActionItemDomainModelBuilder.Build"/> throws if
        /// <see cref="NewRecordActionItemDomainModelBuilder.SetViewModel"/> has not been set.
        /// </summary>
        [TestMethod]
        public void Build_SetViewModelNotCalled_Throws()
        {
            var builder = GetBuilderWithMocks();

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.AreEqual(nameof(NewRecordActionItemDomainModelBuilder.SetViewModel), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="NewRecordActionItemDomainModelBuilder.Build"/> throws if no actionees have been
        /// selected.
        /// </summary>
        [TestMethod]
        public void Build_NoActionees_Throws()
        {
            var viewModel = GetValidViewModel();
            viewModel.Actionees.IncludeAllActionees = false;
            viewModel.Actionees.ExplicitlyIncludedActionees = new ActioneeListViewModel();

            var builder = GetBuilderWithMocks();
            builder.SetViewModel(viewModel);

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                CollectionAssert.Contains(exception.ModelErrors.Keys, nameof(NewRecordActionItemViewModel.Actionees));
            }
        }

        /// <summary>
        /// Ensures <see cref="NewRecordActionItemDomainModelBuilder.Build"/> sets standard properties on
        /// <see cref="RecordActionItem"/>.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsProperties()
        {
            var viewModel = GetValidViewModel();

            var builder = GetBuilderWithMocks();

            var recordActionItem = builder
                .SetViewModel(viewModel)
                .Build();

            Assert.AreEqual(viewModel.Description, recordActionItem.Description);
            Assert.AreEqual(viewModel.Deadline, recordActionItem.Deadline);
            Assert.AreEqual(viewModel.SilenceProcedure, recordActionItem.SilenceProcedure);
        }

        /// <summary>
        /// Ensures <see cref="NewRecordActionItemDomainModelBuilder.Build"/> sets the
        /// <see cref="BaseActionItem.Number"/> property.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsNumber()
        {
            // Create a report agenda item and get the next expected number from it.
            var recordAgendaItem = RecordAgendaItemModels.GetValidRecordAgendaItem();
            var expectedNumber = recordAgendaItem.RecordSectionHeader.Record.GetNextRecordActionItemNumber(
                recordAgendaItem.RecordSectionHeader.Record.Meeting);

            // Create the view model and ensure the report agenda item created above is used.
            var viewModel = GetValidViewModel();
            viewModel.RecordAgendaItemId = recordAgendaItem.Id;

            // Build the domain model.
            var builder = GetBuilderWithMocks();
            var recordActionItem = builder
                .SetViewModel(viewModel)
                .Build();

            // Ensure the Number property was set.
            Assert.AreEqual(expectedNumber, recordActionItem.Number);
        }

        /// <summary>
        /// Ensures <see cref="NewRecordActionItemDomainModelBuilder.Build"/> sets the
        /// <see cref="RecordActionItem.RecordAgendaItem"/> property.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsRecordAgendaItem()
        {
            var expectedRecordAgendaItem = RecordAgendaItemModels.GetValidRecordAgendaItem();

            var viewModel = GetValidViewModel();
            viewModel.RecordAgendaItemId = expectedRecordAgendaItem.Id;

            var builder = GetBuilderWithMocks();

            var recordActionItem = builder
                .SetViewModel(viewModel)
                .Build();

            Assert.AreEqual(expectedRecordAgendaItem, recordActionItem.RecordAgendaItem);
        }

        /// <summary>
        /// Ensures <see cref="NewRecordActionItemDomainModelBuilder.Build"/> sets the
        /// <see cref="BaseActionItem.IncludeAllActionees"/> property.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsIncludeAllActionees()
        {
            var viewModel = GetValidViewModel();
            viewModel.Actionees.IncludeAllActionees = true;

            var builder = GetBuilderWithMocks();

            var recordActionItem = builder
                .SetViewModel(viewModel)
                .Build();

            Assert.IsTrue(recordActionItem.IncludeAllActionees);
        }

        /// <summary>
        /// Ensures <see cref="NewRecordActionItemDomainModelBuilder.Build"/> sets the
        /// <see cref="BaseActionItem.ExplicitlyIncludedActionees"/> property.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsExplicitlyIncludedActionees()
        {
            var expectedActionee = NationModels.GetValidNation();

            var viewModel = GetValidViewModel();
            viewModel.Actionees.IncludeAllActionees = false;
            viewModel.Actionees.ExplicitlyIncludedActionees.Items = new List<ActioneeListViewModelItem>
            {
                new ActioneeListViewModelItem(expectedActionee) { Checked = true }
            };

            var builder = GetBuilderWithMocks();

            var recordActionItem = builder
                .SetViewModel(viewModel)
                .Build();

            CollectionAssert.Contains(recordActionItem.ExplicitlyIncludedActionees.ToList(), expectedActionee);
        }

        /// <summary>
        /// Ensures <see cref="NewRecordActionItemDomainModelBuilder.Build"/> ignores actionees that have not been
        /// checked in <see cref="ActioneeViewModel.ExplicitlyIncludedActionees"/>.
        /// </summary>
        [TestMethod]
        public void Build_Valid_IgnoresUncheckedActionees()
        {
            var actioneeModel = new ActioneeViewModel();
            actioneeModel.ExplicitlyIncludedActionees.Items = new List<ActioneeListViewModelItem>
            {
                new ActioneeListViewModelItem(DocumentOwnerModels.GetValidSupportStaff()) { Checked = true },
                new ActioneeListViewModelItem(NationModels.GetValidNation()) { Checked = false }
            };

            var viewModel = GetValidViewModel();
            viewModel.Actionees = actioneeModel;

            var builder = GetBuilderWithMocks();

            var recordActionItem = builder
                .SetViewModel(viewModel)
                .Build();

            Assert.IsTrue(recordActionItem.ExplicitlyIncludedActionees.Count() == 1);
        }

        /// <summary>
        /// Ensures <see cref="NewRecordActionItemDomainModelBuilder.Build"/> ignores the
        /// <see cref="BaseActionItem.ExplicitlyIncludedActionees"/> property when
        /// <see cref="BaseActionItem.IncludeAllActionees"/> is true.
        /// </summary>
        [TestMethod]
        public void Build_IncludeAllActionees_IgnoresExplicitlyIncludedActionees()
        {
            var viewModel = GetValidViewModel();
            viewModel.Actionees.IncludeAllActionees = true;
            viewModel.Actionees.ExplicitlyIncludedActionees.Items = new List<ActioneeListViewModelItem>
            {
                // Since IncludeAllActionees is true, this should be ignored.
                new ActioneeListViewModelItem(NationModels.GetValidNation()) { Checked = true }
            };

            var builder = GetBuilderWithMocks();
            builder.SetViewModel(viewModel);

            try
            {
                builder.Build();
            }
            catch (IncludesAllActioneesException)
            {
                Assert.Fail(
                    $"Attempted to call {nameof(RecordActionItem.ExplictlyIncludeActionee)} when" +
                    $" {nameof(ActioneeViewModel.IncludeAllActionees)} was set to true.");
            }
        }

        /// <summary>
        /// Gets a <see cref="NewRecordActionItemViewModel"/> with properties set to valid values.
        /// </summary>
        /// <returns>Valid view model.</returns>
        private static NewRecordActionItemViewModel GetValidViewModel()
        {
            var actioneesModel = new ActioneeViewModel { IncludeAllActionees = true };

            return new NewRecordActionItemViewModel
            {
                RecordAgendaItemId = RecordAgendaItemModels.GetValidRecordAgendaItem().Id,
                RecordActionId = RecordActionModels.GetValidRecordAction().Id,
                Description = "Test Action",
                Deadline = DateTimeOffset.UtcNow.AddDays(1),
                Actionees = actioneesModel,
                SilenceProcedure = true
            };
        }

        /// <summary>
        /// Gets a <see cref="NewRecordActionItemDomainModelBuilder"/> created using mocked repositories.
        /// </summary>
        /// <returns>Builder with mocks.</returns>
        private static NewRecordActionItemDomainModelBuilder GetBuilderWithMocks()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockRecordActionSetup().Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockRecordAgendaItemSetup().Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockDocumentOwnerSetup().Object);

            return new NewRecordActionItemDomainModelBuilder(mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>());
        }
    }
}
