using BLL.Interfaces;
using DAL.Models;
using ITIMVCPL.Helper;
using ITIMVCPL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace ITIMVCPL.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        /* private readonly IEmployeeRepository _employeeRepository;
        private readonly IDepartmentRepository _departmentRepository;
        */
        private readonly IUniteOfWork _uniteOfWork;

        public EmployeeController( /*IEmployeeRepository employeeRepository, IDepartmentRepository departmentRepository*/ IUniteOfWork uniteOfWork)
        {
            /*_employeeRepository = employeeRepository;
            _departmentRepository = departmentRepository;
            */

            _uniteOfWork = uniteOfWork;
        }

        public IActionResult Index(string? SearchName)
        {
            IEnumerable<EmployeeViewModel>? employeeViewModels = default;
            IEnumerable<Employee> employees;
            if (string.IsNullOrEmpty(SearchName))
            {
                employees = _uniteOfWork.EmployeeRepository.Index();
                employeeViewModels = employees.Select(e => new EmployeeViewModel
                {
                    Id = e.Id,
                    Name = e.Name,
                    Age = e.Age,
                    Address = e.Address,
                    Salary = e.Salary,
                });
            }
            else
            {
                employees = _uniteOfWork.EmployeeRepository.GetEmployeesByName(SearchName);
                employeeViewModels = employees.Select(e => new EmployeeViewModel
                {
                    Id = e.Id,
                    Name = e.Name,
                    Age = e.Age,
                    Address = e.Address,
                    Salary = e.Salary,
                });

            }
            return View(employeeViewModels);
        }




        public IActionResult Details(int? id, string viewName = "Details")
        {
            if (id is null) return BadRequest();
            var employee = _uniteOfWork.EmployeeRepository.Get(id);
            if (employee is null) return NotFound();

            var employeeViewModel = new EmployeeViewModel()
            {
                Id = employee.Id,
                Name = employee.Name,
                Address = employee.Address,
                Age = employee.Age,
                Salary = employee.Salary,
                DepartmentId = employee.DepartmentId,
                DepartmentName = employee.Department?.Name,
                Image = employee.Image
            };
            return View(employeeViewModel);
        }


        [HttpGet]
        public IActionResult Create()
        => View(new EmployeeViewModel());




        [HttpPost]
        public IActionResult Create(EmployeeViewModel employeeViewModel)
        {
            if (employeeViewModel is null) return BadRequest();
            if (ModelState.IsValid)
            {
                if (employeeViewModel.File is not null)
                    employeeViewModel.Image = DocumentSetting.UploadFile(employeeViewModel.File, "Images");

                var employee = new Employee()
                {

                    Name = employeeViewModel.Name,
                    Age = employeeViewModel.Age,
                    Salary = employeeViewModel.Salary,
                    Address = employeeViewModel.Address,
                    CreationDate = employeeViewModel.CreationDate,
                    DepartmentId = employeeViewModel.DepartmentId,
                    Image = employeeViewModel.Image
                };

                _uniteOfWork.EmployeeRepository.Add(employee);
                _uniteOfWork.Complete(); //Save Changes
                return RedirectToAction(nameof(Index));
            }
            return View(employeeViewModel);
        }




        public IActionResult Edit(int? id)
        {
            ViewData["Departments"] = _uniteOfWork.DepartmentRepository.Index();
            return Details(id, "Edit");
        }



        [HttpPost]
        public IActionResult Edit([FromRoute] int? id, EmployeeViewModel employeeViewModel)
        {
            if (id == employeeViewModel.Id)
            {
                try
                {
                    if (ModelState.IsValid)
                    {

                        var employee = new Employee()
                        {
                            Id = employeeViewModel.Id,
                            Name = employeeViewModel.Name,
                            Age = employeeViewModel.Age,
                            Salary = employeeViewModel.Salary,
                            Address = employeeViewModel.Address,
                            CreationDate = employeeViewModel.CreationDate,
                            DepartmentId = employeeViewModel.DepartmentId,
                            Image = employeeViewModel.Image
                        };

                        _uniteOfWork.EmployeeRepository.Edit(employee);
                        _uniteOfWork.Complete();
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                    ModelState.AddModelError(string.Empty, "Sorry , Can't Update Employee");
                }
            }
            ViewData["Departments"] = _uniteOfWork.DepartmentRepository.Index();
            return View(employeeViewModel);
        }




        public IActionResult Delete(int? id)
            => Details(id, "Delete");


        [HttpPost]
        public IActionResult Delete([FromRoute] int? id, EmployeeViewModel employeeViewModel)
        {
            if (id == employeeViewModel.Id)
            {
                try
                {
                    var employee = new Employee()
                    {
                        Id = employeeViewModel.Id,
                        Name = employeeViewModel.Name,
                        Age = employeeViewModel.Age,
                        Salary = employeeViewModel.Salary,
                        Address = employeeViewModel.Address,
                        CreationDate = employeeViewModel.CreationDate,
                        DepartmentId = employeeViewModel.DepartmentId,
                        Image = employeeViewModel.Image,
                    };
                    _uniteOfWork.EmployeeRepository.Delete(employee);
                    int count = _uniteOfWork.Complete();
                    if (count > 0)
                        DocumentSetting.DeleteFile(employeeViewModel.Image, "Images");
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    ModelState.AddModelError(string.Empty, "Sorry , Can't Delete Employee");
                }
            }
            return View(employeeViewModel);
        }



    }
}
