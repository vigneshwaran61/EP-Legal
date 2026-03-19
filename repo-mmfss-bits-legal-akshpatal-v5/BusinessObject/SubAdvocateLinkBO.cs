// -----------------------------------------------------------------------
// <copyright file="SubAdvocateLinkBO.cs" company="">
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
    public class SubAdvocateLinkBO
    {
        private string m_CreatedId;

        public string CreatedId
        {
            get { return m_CreatedId; }
            set { m_CreatedId = value; }
        }
        private string m_CreatedType;

        public string CreatedType
        {
            get { return m_CreatedType; }
            set { m_CreatedType = value; }
        }
        private string m_UpdatedId;

        public string UpdatedId
        {
            get { return m_UpdatedId; }
            set { m_UpdatedId = value; }
        }
        private string m_UpdatedType;

        public string UpdatedType
        {
            get { return m_UpdatedType; }
            set { m_UpdatedType = value; }
        }

        public string UpdatedByUname { get; set; }

        public string UpdatedBy { get; set; }

        public string UpdatedIP { get; set; }

        public bool IsActive { get; set; }

        public DateTime ActiveTill { get; set; }

        public string ArbitratorCode { get; set; }

        public DateTime Activefrom { get; set; }

        public string CreatedIP { get; set; }

        public DateTime CreatedOn { get; set; }

        public string CreatedBy { get; set; }

        public string CreatedByUname { get; set; }

        public int SessionId { get; set; }

        public int FormId { get; set; }

        public string FormIdCode { get; set; }

        public string SubAdvocateCode { get; set; }

        public string Abr { get; set; }

        public string Seq { get; set; }

        public string Sequence { get; set; }

        public long ID { get; set; }
    }
}
