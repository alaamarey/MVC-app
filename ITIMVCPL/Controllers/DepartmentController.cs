using AutoMapper;
using BLL.Interfaces;
using BLL.Repository;
using DAL.Models;
using ITIMVCPL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace ITIMVCPL.Controllers
{
    [Authorize]
    public class DepartmentController : Controller
    {
        //private readonly IDepartmentRepository _departmentRepository;
        private readonly IUniteOfWork _uniteOfWork;
        private readonly IMapper _mapper;

        public DepartmentController(/*IDepartmentRepository departmentRepository,*/ IUniteOfWork uniteOfWork, IMapper mapper)
        {
            //_departmentRepository = departmentRepository;
            _uniteOfWork = uniteOfWork;
            _mapper = mapper;
        }



        public IActionResult UniqueName(string Name, int Id)
        {
            var exists = _uniteOfWork.DepartmentRepository.Index().Any(d => d.Name.ToLower() == Name.ToLower() && d.Id != Id);
            if (exists) return Json(false);
            return Json(true);
        }



        public IActionResult Index(string searchName)
        {
            IEnumerable<Department> departments;
            IEnumerable<DepartmentViewModel> departmentViewModels;

            if (searchName is null)
            {
                departments = _uniteOfWork.DepartmentRepository.Index();
                departmentViewModels = _mapper.Map<IEnumerable<DepartmentViewModel>>(departments);
                return View(departmentViewModels);
            }
            else
            {
                departments = _uniteOfWork.DepartmentRepository.Index().Where(d => d.Name.ToLower().Contains(searchName.ToLower()));
                departmentViewModels = _mapper.Map<IEnumerable<DepartmentViewModel>>(departments);
                return View(departmentViewModels);
            }
        }

        public IActionResult Create()
            => View();


        [HttpPost]
        public IActionResult Create(DepartmentViewModel departmentViewModel)
        {
            if (departmentViewModel != null)
            {
                if (ModelState.IsValid)
                {
                    var department = _mapper.Map<DepartmentViewModel, Department>(departmentViewModel);
                    _uniteOfWork.DepartmentRepository.Add(department);
                    int count = _uniteOfWork.Complete();
                    if (count > 0)
                        TempData["msg"] = "Department Added Successfully";
                    return RedirectToAction("Index");
                }
            }
            return View(departmentViewModel);
        }

        public IActionResult Details(int id, string viewName = "Details")
        {
            var department = _uniteOfWork.DepartmentRepository.Get(id);
            if (department is null) return NotFound(); //404
            var deaprtmentViewModel = _mapper.Map<Department, DepartmentViewModel>(department);
            return View(viewName, deaprtmentViewModel);
        }



        public IActionResult Edit(int id)
         => Details(id, "Edit");



        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Edit([FromRoute] int id, DepartmentViewModel departmentViewModel)
        {

            if (id == departmentViewModel.Id)
            {
                if (ModelState.IsValid)
                {
                    try
                    {
                        var department = _mapper.Map<DepartmentViewModel, Department>(departmentViewModel);
                        _uniteOfWork.DepartmentRepository.Edit(department);
                        _uniteOfWork.Complete();
                        return RedirectToAction(nameof(Index));
                    }
                    catch (Exception ex)
                    {
                        // 1.Log Exceptions
                        // 2.User Friendly Message

                        ModelState.AddModelError("", "Sorry , Can't Update Department");
                    }
                }
            }
            return View(departmentViewModel);
        }


        public IActionResult Delete(int id)
         => Details(id, "Delete");




        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Delete([FromRoute] int id, DepartmentViewModel departmentViewModel)
        {
            if (id == departmentViewModel.Id)
            {
                try
                {
                    var department = _mapper.Map<DepartmentViewModel, Department>(departmentViewModel);
                    _uniteOfWork.DepartmentRepository.Delete(department);
                    _uniteOfWork.Complete();
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    ModelState.AddModelError(string.Empty, "Sorry,Can't Delete Department");
                }
            }
            return View(departmentViewModel);
        }




    }
}
