using DtoLayer.Dtos.RoleDto;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin/[controller]/[action]/{id?}")]
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly RoleManager<AppRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;
        public RoleController(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var values = _roleManager.Roles.ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult AddRole()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddRole(CreateRoleDto createRoleDto)
        {
            AppRole roleDto = new AppRole()
            {
                Name = createRoleDto.RoleName
            };
            var result = await _roleManager.CreateAsync(roleDto);
            if (result.Succeeded)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpGet]
        public IActionResult EditRole(int id)
        {
            var result = _roleManager.Roles.FirstOrDefault(x => x.Id == id);
            if (result != null)
            {
                UpdateRoleDto updateRoleDto = new UpdateRoleDto()
                {
                    Id = result.Id,
                    RoleName = result.Name
                };
                return View(updateRoleDto);
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> EditRole(UpdateRoleDto updateRoleDto)
        {
            var find = _roleManager.Roles.FirstOrDefault(x => x.Id == updateRoleDto.Id);
            if (find != null)
            {
                find.Name = updateRoleDto.RoleName;
                await _roleManager.UpdateAsync(find);
                return RedirectToAction("Index");
            }
            return View();
        }

        public IActionResult DeleteRole(int id)
        {
            var result = _roleManager.Roles.FirstOrDefault(x => x.Id == id);
            if (result != null)
            {
                _roleManager.DeleteAsync(result);
                return RedirectToAction("Index");
            }
            return View();
        }
        public IActionResult AssignIndex()
        {
            var result = _userManager.Users.ToList();
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> AssignRoleAdd(int id)
        {
            var find = _userManager.Users.FirstOrDefault(x => x.Id == id);
            if (find != null)
            {
                var roles = _roleManager.Roles.ToList();
                var result = await _userManager.GetRolesAsync(find);
                List<RoleAssignDto> roleAssignDtos = new List<RoleAssignDto>();
                foreach (var role in roles)
                {
                    RoleAssignDto roleAssignDto = new RoleAssignDto();
                    roleAssignDto.Id = role.Id;
                    roleAssignDto.RoleName = role.Name;
                    roleAssignDto.Exist = result.Contains(role.Name);
                    roleAssignDto.UserId = find.Id;
                    roleAssignDtos.Add(roleAssignDto);
                }
                return View(roleAssignDtos);
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AssignRoleAdd(List<RoleAssignDto> roleAssignDto)
        {
            var userId = roleAssignDto.Select(x => x.UserId).FirstOrDefault();
            var user = _userManager.Users.FirstOrDefault(x => x.Id == userId);
            if (user != null)
            {
                foreach (var x in roleAssignDto)
                {
                    if (x.Exist)
                    {
                        await _userManager.AddToRoleAsync(user, x.RoleName);
                    }
                    else
                    {
                        await _userManager.RemoveFromRoleAsync(user, x.RoleName);
                    }
                }
                return RedirectToAction("Index");
            }
            return View();
        }
    }
}
