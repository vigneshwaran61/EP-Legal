// -----------------------------------------------------------------------
// <copyright file="DMSFileUploadBO.cs" company="">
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
    public class DMSFileUploadBO
    {
        public string username { get; set; }
        public string ma { get; set; }
        public string kfv { get; set; }
        public string docType { get; set; }
        public string contractNo { get; set; }

        public string dmsDocId { get; set; }

        public string courtCaseNo { get; set; }

        public string courtSequence { get; set; }

        public string fileExtension { get; set; }

        public string filePath { get; set; }
    }
}