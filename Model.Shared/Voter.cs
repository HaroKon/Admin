using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace Model.Shared
{
    public class Voter
    {
        public string VoterID { get; set; } = "";
        public string VoterCode { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string MiddleName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Ext { get; set; } = "";
        public string Address { get; set; } = "";
        public bool IsVote { get; set; } //blob

        public string Pout { get; set; } = "";

    }

    public class VoterTurn
    {
        public string voters { get; set; } = "";
        public string turnout { get; set; } = "";
       

    }
}
