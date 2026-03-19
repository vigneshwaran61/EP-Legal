using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessObject
{
   public class NONContractCaseInformationEntryBO
    {
        private string _Contract_No = string.Empty;
        public string Contract_No
        {
            get { return _Contract_No; }
            set { _Contract_No = value; }
        }

        private string _Case_No = string.Empty;
        public string Case_No
        {
            get { return _Case_No; }
            set { _Case_No = value; }
        }

        private string _CaseTitle = string.Empty;
        public string CaseTitle
        {
            get { return _CaseTitle; }
            set { _CaseTitle = value; }
        }
        private string _CaseFiledBy = string.Empty;
        public string CaseFiledBy
        {
            get { return _CaseFiledBy; }
            set { _CaseFiledBy = value; }
        }
        private string _CourtName = string.Empty;
        public string CourtName
        {
            get { return _CourtName; }
            set { _CourtName = value; }
        }
        private string _CourtPlace = string.Empty;
        public string CourtPlace
        {
            get { return _CourtPlace; }
            set { _CourtPlace = value; }
        }
        private string _State = string.Empty;
        public string State
        {
            get { return _State; }
            set { _State = value; }
        }
        private string _DateOfFilling = string.Empty;
        public string DateOfFilling
        {
            get { return _DateOfFilling; }
            set { _DateOfFilling = value; }
        }
        private string _NatureOfCase = string.Empty;
        public string NatureOfCase
        {
            get { return _NatureOfCase; }
            set { _NatureOfCase = value; }
        }
        private string _PartyName = string.Empty;
        public string PartyName
        {
            get { return _PartyName; }
            set { _PartyName = value; }
        }
        private string _PartyAddress = string.Empty;
        public string PartyAddress
        {
            get { return _PartyAddress; }
            set { _PartyAddress = value; }
        }
        private string _Branch = string.Empty;
        public string Branch
        {
            get { return _Branch; }
            set { _Branch = value; }
        }
    }
}
