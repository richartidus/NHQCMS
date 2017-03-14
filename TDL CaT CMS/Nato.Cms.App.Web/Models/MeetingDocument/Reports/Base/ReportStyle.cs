using System;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base
{
    /// <summary>
    /// Styles that can be applied to a <see cref="IStyleableReportElement"/>.
    /// </summary>
    [Flags]
    public enum ReportStyle
    {
        /// <summary>
        /// Apply the <see cref="Discussed"/> style to the element.
        /// </summary>
        Discussed = 1,

        /// <summary>
        /// Apply the <see cref="Closed"/> style to the element.
        /// </summary>
        Closed = 2,

        /// <summary>
        /// Apply the <see cref="Bold"/> style to the element.
        /// </summary>
        Bold = 4,

        /// <summary>
        /// Apply the <see cref="Revisited"/> style to the element.
        /// </summary>
        Revisited = 8
    }
}