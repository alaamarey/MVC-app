using AutoMapper;
using DAL.Models;
using ITIMVCPL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;

namespace ITIMVCPL.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public UserController(UserManager<ApplicationUser> userManager, IMapper mapper)
        {
            _userManager = userManager;
            _mapper = mapper;
        }
        public async Task<IActionResult> Index(string searchName)
        {
            if (searchName is null)
            {
                var users = _userManager.Users.ToList();
                var mappedUsers = _mapper.Map<List<ApplicationUser>, List<UserViewModel>>(users);
                return View(mappedUsers);
            }

            else
            {
                var user = await _userManager.FindByNameAsync(searchName);
                var mappedUser = new UserViewModel()
                {
                    UserName = user.UserName,
                    Email = user.Email,
                    Address = user.Address,
                    PhoneNumber = user.PhoneNumber,
                    Gender = user.Gender
                };
                return View(new List<UserViewModel>() { mappedUser });
            }
        }




        public async Task<IActionResult> Details(string id, string viewName = "Details")
        {
            if (id is null) return BadRequest();
            var user = await _userManager.FindByIdAsync(id);
            if (user is not null)
            {
                var userViewModel = _mapper.Map<ApplicationUser, UserViewModel>(user);
                var userRole = await _userManager.GetRolesAsync(user);
                userViewModel.Roles = userRole;
                return View(viewName, userViewModel);
            }
            return NotFound();
        }






        [HttpGet]
        public async Task<IActionResult> Edit(string id)
            => await Details(id, "Edit");



        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] string id, UserViewModel userViewModel)
        {
            if (id != userViewModel.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                try
                {
                    var user = await _userManager.FindByIdAsync(id);
                    user.UserName = userViewModel.UserName;
                    user.Address = userViewModel.Address;
                    user.PhoneNumber = userViewModel.PhoneNumber;
                    user.Email = userViewModel.Email;
                    user.SecurityStamp = Guid.NewGuid().ToString();
                    var result = await _userManager.UpdateAsync(user);
                    if (result.Succeeded)
                        return RedirectToAction(nameof(Index));
                    foreach (var error in result.Errors)
                        ModelState.AddModelError(string.Empty, "Sorry , Can't Update User");
                }
                catch
                {
                    ModelState.AddModelError(string.Empty, "Sorry can't Update User");
                }
            }
            return View(userViewModel);
        }




        public async Task<IActionResult> Delete(string id)
            => await Details(id, "Delete");


        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> ConfirmDelete([FromRoute] string id, UserViewModel userViewModel)
        {
            if (id != userViewModel.Id) return BadRequest();
            try
            {
                var user = await _userManager.FindByEmailAsync(userViewModel.Email);
                var result = await _userManager.DeleteAsync(user);
                if (result.Succeeded)
                    return RedirectToAction(nameof(Index));
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
            }
            catch
            {
                // 1. Log Exception
                // 2.Friendly Message
                ModelState.AddModelError(string.Empty, "Sorry , Can't Delete User");
            }
            return View();
        }
    }
}
