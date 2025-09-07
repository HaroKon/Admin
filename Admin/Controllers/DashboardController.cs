//using Admin.Services;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Model.Shared;

//namespace Admin.Controllers
//{
//    [ApiController]
//    [Route("api/dashboard")]
//    public class DashboardController : ControllerBase
//    {
//        private readonly VoterServices _context;

//        public DashboardController(VoterServices context)
//        {
//            _context = context;
//        }

//        [HttpGet("categories")]
//        public async Task<ActionResult<IEnumerable<Category>>> GetCategoriesWithCandidates()
//        {
//            return await _context.Categories
//                .Include(c => c.Candidates)
//                .ToListAsync();
//        }

//        [HttpGet("voter-count")]
//        public async Task<int> GetTotalVoterCount()
//        {
//            return await _context.Voters.CountAsync();
//        }
//    }
//}
