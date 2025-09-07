using Model.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VotingAdminSide.Class
{
    public class GlobalClass
    {
        public Voter[] GetVoters { get; set; }

        public Candidate[] CandidateList { get; set; }
    }
}
