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
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Models.ActionItems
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
                new NewRecordActionItemDomainModelBuilder(null);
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

            Assert.AreEqual(viewModel.Action, recordActionItem.Action);
            Assert.AreEqual(viewModel.Deadline, recordActionItem.Deadline);
            Assert.AreEqual(viewModel.SilentProcedure, recordActionItem.SilentProcedure);
        }

        [TestMethod]
        public void Build_Valid_SetsNumber()
        {
            // Create a report agenda item and get the next expected number from it.
            var reportAgendaItem = ReportAgendaItemModels.GetValidReportAgendaItem();
            var expectedNumber = reportAgendaItem.Report_Section_Header.Report.GetNextRecordActionItemNumber(
                reportAgendaItem.Report_Section_Header.Report.Meeting);

            // Create the view model and ensure the report agenda item created above is used.
            var viewModel = GetValidViewModel();
            viewModel.ReportAgendaItemId = reportAgendaItem.Id;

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
        /// <see cref="RecordActionItem.ReportAgendaItem"/> property.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsReportAgendaItem()
        {
            var expectedReportAgendaItem = ReportAgendaItemModels.GetValidReportAgendaItem();

            var viewModel = GetValidViewModel();
            viewModel.ReportAgendaItemId = expectedReportAgendaItem.Id;

            var builder = GetBuilderWithMocks();

            var recordActionItem = builder
                .SetViewModel(viewModel)
                .Build();

            Assert.AreEqual(expectedReportAgendaItem, recordActionItem.ReportAgendaItem);
        }

        /// <summary>
        /// Ensures <see cref="NewRecordActionItemDomainModelBuilder.Build"/> sets the
        /// <see cref="BaseActionItem.MeetingRaisedAt"/> property.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsMeetingRaisedAt()
        {
            var expectedReportAgendaItem = ReportAgendaItemModels.GetValidReportAgendaItem();
            var expectedMeetingRaisedAt = expectedReportAgendaItem.Report_Section_Header.Report.Meeting;

            var viewModel = GetValidViewModel();
            viewModel.ReportAgendaItemId = expectedReportAgendaItem.Id;

            var builder = GetBuilderWithMocks();

            var recordActionItem = builder
                .SetViewModel(viewModel)
                .Build();

            Assert.AreEqual(expectedMeetingRaisedAt.Id, recordActionItem.MeetingRaisedAt.Id);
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
            var unexpectedActionee = NationModels.GetValidNation();

            var viewModel = GetValidViewModel();
            viewModel.Actionees.ExplicitlyIncludedActionees.Items = new List<ActioneeListViewModelItem>
            {
                new ActioneeListViewModelItem(unexpectedActionee) { Checked = false }
            };

            var builder = GetBuilderWithMocks();

            var recordActionItem = builder
                .SetViewModel(viewModel)
                .Build();

            CollectionAssert.DoesNotContain(recordActionItem.ExplicitlyIncludedActionees.ToList(), unexpectedActionee);
        }

        /// <summary>
        /// Ensures <see cref="NewRecordActionItemDomainModelBuilder.Build"/> ignores the
        /// <see cref="RecordActionItem.ExplicitlyIncludedActionees"/> property when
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
            return new NewRecordActionItemViewModel
            {
                ReportAgendaItemId = ReportAgendaItemModels.GetValidReportAgendaItem().Id,
                Action = "Test Action",
                Deadline = DateTimeOffset.UtcNow.AddDays(1),
                SilentProcedure = true
            };
        }

        /// <summary>
        /// Gets a <see cref="NewRecordActionItemDomainModelBuilder"/> created using mocked repositories.
        /// </summary>
        /// <returns>Builder with mocks.</returns>
        private static NewRecordActionItemDomainModelBuilder GetBuilderWithMocks()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockReportAgendaItemSetup().Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockDocumentOwnerSetup().Object);

            return new NewRecordActionItemDomainModelBuilder(mockUnitOfWork.Object);
        }
    }
}
