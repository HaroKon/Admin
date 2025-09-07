using Admin.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model.Shared;

namespace Admin.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        CategoryServices _categoryServices;

        public CategoryController(CategoryServices categoryServices)
        {
            _categoryServices = categoryServices;
        }

        [HttpPost]
        public async Task<int> CategorySave(Category c)
        {
            int ret = await _categoryServices.CategorySave(c);
            return ret;
        }


        [HttpGet]
        public async Task<Category[]> CategoryList([FromQuery]string p)
        {
            var ret = await _categoryServices.Categorylist(p);
            return ret.ToArray();
        }

        [HttpGet]
        public async Task<int> CatRemover([FromQuery] string catid)
        {
            var ret = await _categoryServices.CatRemover(catid);
            return ret;
        }

    }
}
