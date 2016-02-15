using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Helpers for the CheckableListTable editors.
    /// </summary>
    public static class CheckableListTableHelpers
    {
        /// <summary>
        /// Converts entities to a checkable list.
        /// </summary>
        /// <typeparam name="T">The source entity type.</typeparam>
        /// <param name="entities">The entities to convert.</param>
        /// <param name="labelProperty">The property to use as a label in views.</param>
        /// <returns>List of CheckableListTableViewModel for use in views.</returns>
        public static List<CheckableListTableViewModel> EntitiesToCheckableList<T>(
            IEnumerable<T> entities, 
            Func<T, string> labelProperty)
            where T : IDataStoreEntity
        {
            var linkedCheckableList = entities.Select(
                entity => new CheckableListTableViewModel
                {
                    Id = entity.Id, 
                    Label = labelProperty(entity)
                });

            return linkedCheckableList.ToList();
        }

        /// <summary>
        /// Converts entities that are linked to other entities to a checkable list.
        /// </summary>
        /// <typeparam name="T">The source entity type.</typeparam>
        /// <param name="entities">The source entities to convert.</param>
        /// <param name="labelProperty">The property to use as a label in views.</param>
        /// <param name="linkedEntityProperty">The property containing the object the source object is linked to.</param>
        /// <returns>List of LinkedCheckableListTableViewModel for use in views.</returns>
        public static List<LinkedCheckableListTableViewModel> EntitiesToLinkedCheckableList<T>(
            IEnumerable<T> entities, 
            Func<T, string> labelProperty, 
            Func<T, IDataStoreEntity> linkedEntityProperty)
            where T : IDataStoreEntity
        {
            var linkedCheckableList = entities.Select(
                entity => new LinkedCheckableListTableViewModel
                {
                    Id = entity.Id, 
                    LinkedId = linkedEntityProperty(entity).Id, 
                    Label = labelProperty(entity)
                });

            return linkedCheckableList.ToList();
        }

        /// <summary>
        /// Finds an item in a checkable list table and marks it as forced.
        /// </summary>
        /// <param name="checkableListTableViewModel">The list view model to mark an item as forced within.</param>
        /// <param name="itemToForce">The item to mark as forced.</param>
        public static void MarkListItemAsForcedFromDbItem<T>(
            List<T> checkableListTableViewModel, 
            IDataStoreEntity itemToForce)
            where T : CheckableListTableViewModel
        {
            var unforcedListItem = checkableListTableViewModel.FirstOrDefault(listItem => listItem.Id == itemToForce.Id);

            if (unforcedListItem == null)
            {
                throw new NullReferenceException(
                    string.Format("Item ID '{0}' could not be found in the passed list.", itemToForce.Id));
            }

            unforcedListItem.Forced = true;
        }
    }
}
