using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessObject
{
    public class SearchType
    {
        string _Contract = string.Empty;
        public string Contract
        {
            get { return _Contract; }
            set { _Contract = value; }
        }

        string _Case = string.Empty;
        public string Case
        {
            get { return _Case; }
            set { _Case = value; }
        }

        string _CNR = string.Empty;
        public string CNR
        {
            get { return _CNR; }
            set { _CNR = value; }
        }

        string _CourtCaseNo = string.Empty;
        public string CourtCaseNo
        {
            get { return _CourtCaseNo; }
            set { _CourtCaseNo = value; }
        }
        string _JuridictionID = string.Empty;
        public string JuridictionID
        {
            get { return _JuridictionID; }
            set { _JuridictionID = value; }
        }
    }
}
