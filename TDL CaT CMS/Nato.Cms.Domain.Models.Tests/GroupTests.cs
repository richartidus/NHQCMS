using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Unit tests for <see cref="Group"/>.
    /// </summary>
    [TestClass]
    public class GroupTests
    {
        /// <summary>
        /// Ensures constructor for <see cref="Group"/> works.
        /// </summary>
        [TestMethod]
        public void Constructor_Test()
        {
            string groupName = "CaP One";

            var group = new Group(groupName);
            Assert.AreEqual(groupName, group.Name);
        }

        /// <summary>
        /// Ensures <see cref="Group.Name"/> cannot be empty.
        /// </summary>
        [TestMethod]
        public void EnsureNameCannotBeSetEmpty_Test()
        {
            var group = new Group("CaT 1");

            try
            {
                group.Name = string.Empty;
                Assert.Fail();
            }
            catch (ArgumentException)
            {
            }
        }

        /// <summary>
        /// Ensure <see cref="Group.Name"/> cannot be set to null.
        /// </summary>
        [TestMethod]
        public void EnsureNameCannotBeSetToNull_Test()
        {
            var group = new Group("CaT 1");

            try
            {
                group.Name = null;
                Assert.Fail();
            }
            catch (ArgumentNullException)
            {
            }
        }

        /// <summary>
        /// Ensure the <see cref="Group.Parent"/> can be changed.
        /// </summary>
        [TestMethod]
        public void ChangeParentOfGroup_Test()
        {
            var parent = new Group("CaT 1");
            var child = new Group("TDL CaT");

            child.Parent = parent;

            Assert.AreEqual(parent, child.Parent);
        }

        /// <summary>
        /// Ensure that <see cref="Group.Parent"/> cannot be set to itself.
        /// </summary>
        [TestMethod]
        public void EnsureParentCannotBeSelf_Test()
        {
            var group = new Group("TDL CaT");

            try
            {
                group.Parent = group;
                Assert.Fail();
            }
            catch (ArgumentException)
            {
                // ensure no action has occurred
                Assert.AreNotEqual(group, group.Parent);
            }
        }

        /// <summary>
        /// Ensure that attempts to create a recursive hierarchy fails when setting a parent of an ancestor to be that
        /// of a descendant.
        /// </summary>
        [TestMethod]
        public void EnsureRecursiveHeirarchyFailsOnParentSet_Test()
        {
            var levelOne = new Group("CaT 1");
            var levelTwo = new Group("TDL CaT");
            var levelThree = new Group("Xml Workshop");

            levelTwo.Parent = levelOne;
            levelThree.Parent = levelTwo;

            try
            {
                levelOne.Parent = levelThree;
                Assert.Fail();
            }
            catch (CyclicHeirarchyException)
            {
                // Ensure hierarchy hasn't been modified
                Assert.AreNotEqual(levelThree, levelOne.Parent);
            }
        }

        /// <summary>
        /// Ensure a child can be removed from a <see cref="Group"/>.
        /// </summary>
        [TestMethod]
        public void RemoveChild_Test()
        {
            var capOne = new Group("CaT 1");
            var tdlCat = new Group("TDL CaT");

            tdlCat.Parent = capOne;
            tdlCat.Parent = null;

            Assert.AreEqual(null, tdlCat.Parent);
        }

        /// <summary>
        /// Ensure that when moving one container to another that the hierarchy is correct.
        /// </summary>
        [TestMethod]
        public void EnsureHeirarchyValidAfterGroupMove_Test()
        {
            var capOne = new Group("CaT 1");
            var tdlCat = new Group("TDL CaT");
            var fftCat = new Group("FFT CaT");
            var xmlWorkshop = new Group("Xml Workshop");

            tdlCat.Parent = capOne;
            fftCat.Parent = capOne;
            xmlWorkshop.Parent = fftCat;
            xmlWorkshop.Parent = tdlCat;

            Assert.AreEqual(tdlCat, xmlWorkshop.Parent);
        }

        /// <summary>
        /// Ensure that setting the parent of a child to its existing parent doesn't cause the parent to be set to
        /// null.
        /// </summary>
        [TestMethod]
        public void ParentOfChildNotNullAfterChangingToSameParent_Test()
        {
            var capOne = new Group("CaT 1");
            var tdlCat = new Group("TDL CaT");

            tdlCat.Parent = capOne;
            tdlCat.Parent = capOne;

            Assert.AreEqual(capOne, tdlCat.Parent);
        }

        /// <summary>
        /// Ensure that when changing the parent of a container from one to another the hierarchies update.
        /// </summary>
        [TestMethod]
        public void EnsureParentChildRelationshipUpdatesOnChangeParent_Test()
        {
            var capOne = new Group("CaT 1");
            var tdlCat = new Group("TDL CaT");
            var capTwo = new Group("CaP 2");

            tdlCat.Parent = capOne;
            tdlCat.Parent = capTwo;

            Assert.AreEqual(capTwo, tdlCat.Parent);
        }

        /// <summary>
        /// Ensures that <see cref="Group.CurrentMeeting"/> returns the current meeting.
        /// </summary>
        [TestMethod]
        public void GetCurrentMeetingReturns_Test()
        {
            var group = new Group("TDL CaT");
            var testCurrentMeeting = new Meeting(
                3,
                DateTime.Now.Subtract(TimeSpan.FromDays(7)),
                DateTime.Now.AddDays(7),
                group)
            {
                Status = MeetingStatus.Open
            };

            var testMeetings = new List<Meeting>
            {
                new Meeting(1, new DateTime(2000, 1, 1), new DateTime(2000, 1, 8), group), // Old meeting
                testCurrentMeeting,
                new Meeting(2, new DateTime(2002, 6, 12), new DateTime(2002, 6, 26), group) // Old meeting
            };
            group.Meetings = testMeetings;

            Assert.AreSame(testCurrentMeeting, group.CurrentMeeting);
        }

        /// <summary>
        /// Ensures that <see cref="Group.CurrentMeeting"/> throws if there is no current meeting.
        /// </summary>
        [TestMethod]
        public void GetCurrentMeetingThrows_Test()
        {
            var group = new Group("TDL CaT");
            var testMeetings = new List<Meeting>
            {
                new Meeting(1, new DateTime(2000, 1, 1), new DateTime(2000, 1, 8), group), // Old meeting
                new Meeting(2, new DateTime(2002, 6, 12), new DateTime(2002, 6, 26), group) // Old meeting
            };
            group.Meetings = testMeetings;

            var returnedMeeting = default(Meeting);
            try
            {
                returnedMeeting = group.CurrentMeeting;
                Assert.Fail("NoCurrentMeetingException was not thrown.");
            }
            catch (NoCurrentMeetingException)
            {
            }

            // Expected.
            Assert.IsNull(returnedMeeting);
        }

        /// <summary>
        /// Ensure that the <see cref="Group"/> has a way to return all of its open and closed <see cref="Meeting"/>s.
        /// </summary>
        [TestMethod]
        public void GetAllOpenAndClosedMeetings_ForAllMeetingsInGroup_ReturnAllNonPlannedMeetings()
        {
            var group = GetGroup();
            var expected = group.Meetings
                .Where(meeting => meeting.Status != MeetingStatus.Planned)
                .ToList();

            var actual = group.GetAllOpenAndClosedMeetings()
                .ToList();

            CollectionAssert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Ensure that the <see cref="Group"/> has a way to return all of its open and closed <see cref="Meeting"/>s
        /// that are after 16-10-2011.
        /// </summary>
        [TestMethod]
        public void GetAllNewOpenAndClosedMeetings_ForAllMeetingsInGroup_ReturnAllNonPlannedMeetingsAfterCutoffDate()
        {
            var group = GetGroup();
            var expected = group.Meetings
                .Where(meeting => meeting.Status != MeetingStatus.Planned &&
                meeting.Start >= new DateTime(2011, 10, 16))
                .ToList();

            var actual = group.GetAllNewOpenAndClosedMeetings()
                .ToList();

            CollectionAssert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Ensures that <see cref="Group.GetGroupDocumentName"/> returns <see cref="Group.Name"/> when
        /// <see cref="Group.FullName"/> is null.
        /// </summary>
        [TestMethod]
        public void GetGroupDocumentName_NullFullName_Test()
        {
            var group = GroupModels.GetValidGroup();

            group.FullName = null;

            Assert.AreEqual(group.Name, group.GetGroupDocumentName());
        }

        /// <summary>
        /// Ensures that <see cref="Group.GetGroupDocumentName"/> returns <see cref="Group.Name"/> when
        /// <see cref="Group.FullName"/> is white space.
        /// </summary>
        [TestMethod]
        public void GetGroupDocumentName_WhiteSpaceFullName_Test()
        {
            var group = GroupModels.GetValidGroup();

            group.FullName = "   \n\r   ";

            Assert.AreEqual(group.Name, group.GetGroupDocumentName());
        }

        /// <summary>
        /// Ensures that <see cref="Group.GetGroupDocumentName"/> returns <see cref="Group.FullName"/> when it contains
        /// a string which is not null or white space.
        /// </summary>
        [TestMethod]
        public void GetGroupDocumentName_ValidFullName_Test()
        {
            var group = GroupModels.GetValidGroup();

            group.FullName = "Valid Group Full Name (VGFN)";

            Assert.AreEqual(group.FullName, group.GetGroupDocumentName());
        }

        /// <summary>
        /// Get a single group with set up meetings.
        /// </summary>
        /// <returns>A group with an open, closed and planned meeting.</returns>
        private static Group GetGroup()
        {
            var group = new Group("Test Capability Team");
            var closedMeeting = new Meeting(1, new DateTime(1999, 5, 1), new DateTime(1999, 5, 4), group)
            {
                Status = MeetingStatus.Closed
            };
            var openMeeting = new Meeting(1, new DateTime(1999, 5, 1), new DateTime(1999, 5, 4), group)
            {
                Status = MeetingStatus.Open
            };

            var newMeeting = new Meeting(1, new DateTime(2011, 10, 16), new DateTime(2011, 10, 20), group)
            {
                Status = MeetingStatus.Planned
            };
            group.Meetings.Add(closedMeeting);
            group.Meetings.Add(openMeeting);
            group.Meetings.Add(newMeeting);

            return group;
        }
    }
}
