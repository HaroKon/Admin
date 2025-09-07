using Admin.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model.Shared;

namespace Admin.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class VotingSystemController : ControllerBase
    {
        VotingSystemServices votingsystemServices;

        public VotingSystemController(VotingSystemServices _votingsystemServices)
        {
            votingsystemServices = _votingsystemServices;
        }

        [HttpGet]
        public async Task<List<Account>> UserLogin(string username, string pwd)
        {
            var retValue = await votingsystemServices.UserLogin(username, pwd);

            return retValue;
        }

        [HttpPost]
        public async Task<string> VotingSave([FromBody] Voting s)
        {
            var retValue = await votingsystemServices.VotingSave(s);

            return retValue;
        }

        [HttpGet]
        public async Task<List<CandidateResults>> VosteResults()
        {
            var retValue = await votingsystemServices.VosteResults();

            return retValue;
        }

        [HttpGet]
        public async Task<List<VoterTurn>> VoterTurns()
        {
            var retValue = await votingsystemServices.VoteTurns();

            return retValue;
        }
    }
}
