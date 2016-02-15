using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.Models.Domain.Exceptions;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Unit tests for the Capability Team class
    /// </summary>
    [TestClass]
    public class CapabilityTeam_Tests
    {
        /// <summary>
        /// Ensures constructor for group works
        /// </summary>
        [TestMethod]
        public void Constructor_Test()
        {
            string groupName = "CaP One";

            var group = new CapabilityTeam(groupName);
            Assert.AreEqual(groupName, group.Name);
        }

        /// <summary>
        /// Esnure name of group cannot be empty
        /// </summary>
        [TestMethod]
        public void EnsureNameCannotBeSetEmpty_Test()
        {
            var group = new CapabilityTeam("CaT 1");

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
        /// Ensure the name cannot be set to null
        /// </summary>
        [TestMethod]
        public void EnsureNameCannotBeSetToNull_Test()
        {
            var group = new CapabilityTeam("CaT 1");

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
        /// Ensure the parent of a group can be changed
        /// </summary>
        [TestMethod]
        public void ChangeParentOfGroup_Test()
        {
            var parent = new CapabilityTeam("CaT 1");
            var child = new CapabilityTeam("TDL CaT");

            child.ChangeParent(parent);

            Assert.AreEqual(parent, child.Parent);
        }

        /// <summary>
        /// Ensure that the parent of group can be set to itself
        /// </summary>
        [TestMethod]
        public void EnsureParentCannotBeSelf_Test()
        {
            var group = new CapabilityTeam("TDL CaT");

            try
            {
                group.ChangeParent(group);
                Assert.Fail();
            }
            catch (ArgumentException)
            {
                // ensure no action has occured
                Assert.AreNotEqual(group, group.Parent);
            }
        }

        /// <summary>
        /// Ensure that the old parent of a child is updated when parent set to null
        /// </summary>
        [TestMethod]
        public void EnsureOldParentUpdatedOnChildParentSetToNull_Test()
        {
            var parent = new CapabilityTeam("CaT 1");
            var child = new CapabilityTeam("TDL CaT");
            parent.AddChild(child);

            child.ChangeParent(null);
            Assert.IsFalse(parent.Children.Contains(child));
        }

        /// <summary>
        /// Simple test to ensure child can be added to a group
        /// </summary>
        [TestMethod]
        public void AddChildToParent_Test()
        {
            var parent = new CapabilityTeam("CaT 1");
            var child = new CapabilityTeam("TDL CaT");

            parent.AddChild(child);

            Assert.IsTrue(parent.Children.Contains(child));
            Assert.AreEqual(parent, child.Parent);
        }

        /// <summary>
        /// Ensure a value of null cannot be added as a child to a group
        /// </summary>
        [TestMethod]
        public void EnsureNullChildFails_Test()
        {
            var parent = new CapabilityTeam("CaT 1");

            try
            {
                parent.AddChild(null);
                Assert.Fail();
            }
            catch (ArgumentNullException)
            {
            }
        }

        /// <summary>
        /// Ensure that attempts to create a recursive heirarchy fails when setting a parent of an ancestor to be that of a decendant
        /// </summary>
        [TestMethod]
        public void EnsureRecursiveHeirarchyFailsOnParentSet_Test()
        {
            var levelOne = new CapabilityTeam("CaT 1");
            var levelTwo = new CapabilityTeam("TDL CaT");
            var levelThree = new CapabilityTeam("Xml Workshop");

            levelOne.AddChild(levelTwo);
            levelTwo.AddChild(levelThree);

            try
            {
                levelOne.ChangeParent(levelThree);
                Assert.Fail();
            }
            catch (CyclicHeirarchyException)
            {
                // Ensure heirarchy hasn't been modified
                Assert.AreNotEqual(levelThree, levelOne.Parent);
                Assert.IsFalse(levelThree.Children.Contains(levelOne));
            }
        }

        /// <summary>
        /// Ensure that attempts to create a recursive heirarchy fails when 
        /// </summary>
        [TestMethod]
        public void EnsureRecursiveHeirarchFailsOnAddingChild_Test()
        {
            var levelOne = new CapabilityTeam("CaT 1");
            var levelTwo = new CapabilityTeam("TDL CaT");
            var levelThree = new CapabilityTeam("Xml Workshop");

            levelOne.AddChild(levelTwo);
            levelTwo.AddChild(levelThree);

            try
            {
                levelThree.AddChild(levelOne);
                Assert.Fail();
            }
            catch (CyclicHeirarchyException)
            {
                Assert.AreNotEqual(levelThree, levelOne.Parent);
                Assert.IsFalse(levelThree.Children.Contains(levelOne));
            }
        }

        /// <summary>
        /// Ensure an exception is thrown if an attempt to remove a child that doesn't exist in the parent is made
        /// </summary>
        [TestMethod]
        public void RemoveChildNotInParentFails_Test()
        {
            var capOne = new CapabilityTeam("CaP 1");
            var tdlCat = new CapabilityTeam("TDL CaT");

            try
            {
                capOne.RemoveChild(tdlCat);
                Assert.Fail();
            }
            catch (ArgumentException)
            {
            }
        }

        /// <summary>
        /// Ensure a child can be removed from a group
        /// </summary>
        [TestMethod]
        public void RemoveChild_Test()
        {
            var capOne = new CapabilityTeam("CaT 1");
            var tdlCat = new CapabilityTeam("TDL CaT");
            capOne.AddChild(tdlCat);

            capOne.RemoveChild(tdlCat);

            Assert.AreEqual(null, tdlCat.Parent);
            Assert.IsFalse(capOne.Children.Contains(tdlCat));
        }

        /// <summary>
        /// Ensure that when moving one container to another that the heirarchy is correct
        /// </summary>
        [TestMethod]
        public void EnsureHeirarchyValidAfterGroupMove_Test()
        {
            var capOne = new CapabilityTeam("CaT 1");
            var tdlCat = new CapabilityTeam("TDL CaT");
            var fftCat = new CapabilityTeam("FFT CaT");
            var xmlWorkshop = new CapabilityTeam("Xml Workshop");

            capOne.AddChild(tdlCat);
            capOne.AddChild(fftCat);
            fftCat.AddChild(xmlWorkshop);
            tdlCat.AddChild(xmlWorkshop);

            Assert.IsFalse(fftCat.Children.Contains(xmlWorkshop));
            Assert.IsTrue(tdlCat.Children.Contains(xmlWorkshop));
            Assert.AreEqual(tdlCat, xmlWorkshop.Parent);
        }

        /// <summary>
        /// Ensure that setting the parent of a child to its existing parent doesn't cause the parent to be set to null
        /// </summary>
        [TestMethod]
        public void ParentOfChildNotNullAfterChangingToSameParent_Test()
        {
            var capOne = new CapabilityTeam("CaT 1");
            var tdlCat = new CapabilityTeam("TDL CaT");

            capOne.AddChild(tdlCat);
            tdlCat.ChangeParent(capOne);

            Assert.IsTrue(capOne.Children.Contains(tdlCat));
            Assert.AreEqual(capOne, tdlCat.Parent);
        }

        /// <summary>
        /// Ensure that when setting changing the parent of a container from one to another the heirarchies update
        /// </summary>
        [TestMethod]
        public void EnsureParentChildRelationshipUpdatesOnChangeParent_Test()
        {
            var capOne = new CapabilityTeam("CaT 1");
            var tdlCat = new CapabilityTeam("TDL CaT");
            var capTwo = new CapabilityTeam("CaP 2");

            capOne.AddChild(tdlCat);

            tdlCat.ChangeParent(capTwo);

            Assert.AreEqual(capTwo, tdlCat.Parent);
            Assert.IsTrue(capTwo.Children.Contains(tdlCat));
            Assert.IsFalse(capOne.Children.Contains(tdlCat));
        }

        /// <summary>
        /// Ensure that when setting changing the parent of a container from one to another the heirarchies update
        /// </summary>
        [TestMethod]
        public void EnsureParentChildRelationshipUpdatesOnAddChild_Test()
        {
            var capOne = new CapabilityTeam("CaT 1");
            var tdlCat = new CapabilityTeam("TDL CaT");
            var capTwo = new CapabilityTeam("CaP 2");

            capOne.AddChild(tdlCat);

            capTwo.AddChild(tdlCat);

            Assert.AreEqual(capTwo, tdlCat.Parent);
            Assert.IsTrue(capTwo.Children.Contains(tdlCat));
            Assert.IsFalse(capOne.Children.Contains(tdlCat));
        }

        /// <summary>
        /// Ensures both configuration item and group change to reflect new relationship when adding Configuration item to group
        /// </summary>
        [TestMethod]
        public void AddConfigurationItemToGroup_Test()
        {
            var group = new CapabilityTeam("TDL CaT");
            var nation = new Mock<Nation>();
            var configurationItem = new ConfigurationItem("STANAG 5516", "5516", nation.Object);

            group.AddConfigurationItem(configurationItem);
            Assert.IsTrue(group.ConfigurationItems.Contains(configurationItem));
            Assert.AreEqual(group, configurationItem.Group);
        }

        /// <summary>
        /// Ensure a null group cannot be added to the configuration item
        /// </summary>
        [TestMethod]
        public void AddNullConfigurationItemFails_Test()
        {
            var group = new CapabilityTeam("TDL CaT");

            try
            {
                group.AddConfigurationItem(null);
                Assert.Fail();
            }
            catch (ArgumentNullException)
            {
                // pass!
            }
        }

        /// <summary>
        /// Ensures that CurrentMeeting returns the current meeting for the group.
        /// </summary>
        [TestMethod]
        public void GetCurrentMeetingReturns_Test()
        {
            var group = new CapabilityTeam("TDL CaT");
            var testCurrentMeeting = new Meeting(
                3, 
                DateTime.Now.Subtract(TimeSpan.FromDays(7)), 
                DateTime.Now.AddDays(7), 
                group) {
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
        /// Ensures that GetCurrentMeeting throws if there is no current meeting.
        /// </summary>
        [TestMethod]
        public void GetCurrentMeetingThrows_Test()
        {
            var group = new CapabilityTeam("TDL CaT");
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
    }
}
