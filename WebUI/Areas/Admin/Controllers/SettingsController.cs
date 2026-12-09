using DtoLayer.Dtos.AppUserDto;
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
    public class SettingsController : Controller
    {
        private readonly UserManager<AppUser> _userManager;

        public SettingsController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.FindByNameAsync(User.Identity?.Name);
            UpdateAppUserDto updateAppUserDto = new UpdateAppUserDto();
            updateAppUserDto.Name = user.Name;
            updateAppUserDto.Surname = user.Surname;
            updateAppUserDto.Username = user.UserName;
            updateAppUserDto.Id = user.Id;
            updateAppUserDto.Mail = user.Email;
            updateAppUserDto.City = user.City;
            return View(updateAppUserDto);
        }

        [HttpPost]
        public async Task<IActionResult> Index(UpdateAppUserDto updateAppUserDto)
        {
            if (!ModelState.IsValid)
                return View();
            var user = await _userManager.FindByNameAsync(User.Identity?.Name);
            user.Name = updateAppUserDto.Name;
            user.Surname = updateAppUserDto.Surname;
            user.Email = updateAppUserDto.Mail;
            user.City = updateAppUserDto.City;
            if (updateAppUserDto.CurrentPassword != null && updateAppUserDto.Password != null)
            {
                var success = await _userManager.ChangePasswordAsync(user, updateAppUserDto.CurrentPassword, updateAppUserDto.Password);
                if (success.Succeeded)
                {
                    var result = await _userManager.UpdateAsync(user);
                    if (result.Succeeded)
                    {
                        return RedirectToAction("SignIn", "Login");
                    }
                }
            }
            else
            {
                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Dashboard");
                }
            }
            return View();
        }
    }
}
