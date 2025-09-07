using Admin.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model.Shared;

namespace Admin.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class VoterController : ControllerBase
    {

        VoterServices _voterServices;

        public VoterController(VoterServices voterServices)
        {
            _voterServices = voterServices;
        }



        [HttpPost]
        public async Task<int> VoterSave(Voter c)
        {
            int ret = await _voterServices.VoterSave(c);
            return ret;
        }

        [HttpGet]
        public async Task<Voter[]> VoterList([FromQuery] string p)
        {
            var ret = await _voterServices.Voterslist(p);
            return ret.ToArray();
        }

        [HttpGet]
        public async Task<Voter[]> VotersCode([FromQuery] string pcode)
        {
            var ret = await _voterServices.VotersCode(pcode);
            return ret.ToArray();
        }

        [HttpGet]
        public async Task<int> VoterRemover([FromQuery] string voterid)
        {
            var ret = await _voterServices.VoterRemover(voterid );
            return ret;
        }
    }
}
