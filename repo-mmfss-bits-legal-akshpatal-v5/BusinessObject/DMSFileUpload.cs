// -----------------------------------------------------------------------
// <copyright file="DMSFileUpload.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace BusinessObject
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public class DMSFileUpload
    {

        public string username { get; set; }

        public string[] keyFieldValueList { get; set; }

        public string documentType { get; set; }

        public string actinName { get; set; }

        public int downloadAllOrLatest { get; set; }
    }
}
