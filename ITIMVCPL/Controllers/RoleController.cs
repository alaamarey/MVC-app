using AutoMapper;
using DAL.Models;
using ITIMVCPL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ITIMVCPL.Controllers
{


    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IMapper _mapper;

        public RoleController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IMapper mapper)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index(string searchName)
        {
            if (searchName is null)
            {
                var roles = _roleManager.Roles.ToList();
                var roleViewModel = _mapper.Map<List<IdentityRole>, List<RoleViewModel>>(roles);
                return View(roleViewModel);
            }
            else
            {
                var role = await _roleManager.FindByNameAsync(searchName);
                var mappedRole = new RoleViewModel()
                {
                    Name = role.Name

                };
                return View(new List<RoleViewModel>() { mappedRole });
            }
        }




        public async Task<IActionResult> Details(string id)
        {
            if (id is null) return BadRequest();
            var role = await _roleManager.FindByIdAsync(id);
            if (role is not null)
            {
                var users = await _userManager.GetUsersInRoleAsync(role.Name);
                var mappedRole = _mapper.Map<IdentityRole, RoleViewModel>(role);
                mappedRole.Users = users.Select(u => u.UserName).ToList()!;
                return View(mappedRole);
            }
            return NotFound();
        }


        [HttpGet]
        public IActionResult Create()
            => View();



        [HttpPost]
        public async Task<IActionResult> Create(RoleViewModel roleViewModel)
        {
            if (ModelState.IsValid)
            {
                var role = _mapper.Map<IdentityRole>(roleViewModel);
                var result = await _roleManager.CreateAsync(role);
                if (result.Succeeded)
                    return RedirectToAction(nameof(Index));
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(roleViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string? id)
        {
            if (id is null) return BadRequest();
            var role = await _roleManager.FindByIdAsync(id);
            var mappedRole = _mapper.Map<RoleViewModel>(role);
            if (role is null) return NotFound();
            return View(mappedRole);
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] string id, RoleViewModel roleViewModel)
        {
            if (id != roleViewModel.Id) return BadRequest();
            if (ModelState.IsValid)
            {
                try
                {
                    var role = await _roleManager.FindByIdAsync(id);
                    role.Name = roleViewModel.Name;
                    var result = await _roleManager.UpdateAsync(role);
                    if (result.Succeeded)
                        return RedirectToAction(nameof(Index));
                    foreach (var error in result.Errors)
                        ModelState.AddModelError(string.Empty, error.Description);
                }
                catch
                {
                    ModelState.AddModelError(string.Empty, "Sorry , Can't Update Role");
                }
            }

            return View(roleViewModel);
        }



        [HttpGet]
        public async Task<IActionResult> Delete(string? id)
        {
            if (id is null) return BadRequest();
            var role = await _roleManager.FindByIdAsync(id);
            var mappedRole = _mapper.Map<RoleViewModel>(role);
            if (role is null) return NotFound();
            return View(mappedRole);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmDelete([FromRoute] string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            try
            {
                var result = await _roleManager.DeleteAsync(role);
                if (result.Succeeded)
                    return RedirectToAction(nameof(Index));
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Sorry , Can't Update Role");
            }
            return View(role);
        }



        public IActionResult AssignRoleToUser(UserRolesViewModel userRolesViewModel)
        {
            userRolesViewModel.UserNames = _userManager.Users.Select(u => u.UserName).ToList();
            userRolesViewModel.RoleNames = _roleManager.Roles.Select(r => r.Name).ToList();
            return View(userRolesViewModel);
        }


        [HttpPost]
        public async Task<IActionResult> AssignRoleToUser(string userName, string roleName)
        {
            if (userName is not null && roleName is not null)
            {
                var user = await _userManager.FindByNameAsync(userName);

                if (!await _userManager.IsInRoleAsync(user, roleName))
                {
                    var result = await _userManager.AddToRoleAsync(user!, roleName);
                    if (result.Succeeded)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    foreach (var erro in result.Errors)
                        ModelState.AddModelError(string.Empty, erro.Description);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "User has This Role Already");
                }
            }
            UserRolesViewModel userRolesViewModel = new();
            userRolesViewModel.UserNames = _userManager.Users.Select(u => u.UserName).ToList();
            userRolesViewModel.RoleNames = _roleManager.Roles.Select(r => r.Name).ToList();
            return View(userRolesViewModel);
        }
    }
}
