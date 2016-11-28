using System;

namespace Nato.Cms.Domain.Models.Attributes.AccountRole
{
    /// <summary>
    /// Attribute to denote that an <see cref="AccountRole"/> is considered additional to the <see cref="Group"/>.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public class AdditionalRoleAttribute : Attribute
    {
    }
}
