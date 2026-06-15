//using Furni.Web.DTOs.Role;
//using Furni.Web.Services.Interfaces;
//using Microsoft.AspNetCore.Mvc;

//namespace Furni.Web.Controllers
//{
//    public class RoleController : Controller
//    {
//        readonly IRoleService? _service;
//        private object? massage;

//        public RoleController(IRoleService? servise)
//        {
//            _service = servise;
//        }

//        //[HttpGet]
//        //public async Task<IActionResult> Get()
//        //{
//        //    var data = _service!.GetAllAsync();
//        //    return StatusCode(200, data);
//        //}

//        [HttpPost]
//        public async Task<IActionResult> Create(RoleCreateDto dto)
//        {
//            var result = await _service!.CreateAsync(dto);
//            return StatusCode(201, massage);
//        }

//        [HttpGet("{id}")]
//        public async Task<IActionResult> GetSingle([FromRoute] int id)
//        {
//            var data = await _service!.GetSingleAsync(id);
//            return StatusCode(200, data);
//        }

//        [HttpDelete("{id}")]
//        public async Task<IActionResult> Remove([FromRoute] int id)
//        {
//            var result = await _service!.RemoveAsync(id);
//            return StatusCode(200, massage);
//        }
//    }
//}
