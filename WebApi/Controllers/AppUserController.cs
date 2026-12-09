using AutoMapper;
using BusinessLayer.Abstract;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppUserController : ControllerBase
    {
        private readonly IAppUserService _appUserService;
        private readonly IMapper _mapper;

        public AppUserController(IAppUserService appUserService, IMapper mapper)
        {
            _appUserService = appUserService;
            _mapper = mapper;
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteAppUser(int id)
        {
            var values = _appUserService.TGetId(id);
            _appUserService.TDelete(values);
            return Ok();
        }

        [HttpGet]
        public IActionResult ListAppUser()
        {
            var values = _appUserService.TGetList();
            return Ok(values);
        }

        [HttpGet("{id}")]
        public IActionResult GetAppUser(int id)
        {
            var find = _appUserService.TGetId(id);
            return Ok(find);
        }

    }
}
