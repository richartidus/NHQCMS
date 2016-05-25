using System;

namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// Attributes to define that an enum is for use when creating an extended AC322 Document
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public class ShowOnNewAc322ExtendedDocumentAttribute : Attribute
    {
    }
}
