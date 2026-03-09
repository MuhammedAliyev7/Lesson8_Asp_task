using Lesson8_Asp.Datas;
using Lesson8_Asp.Models.Entities.Concretes;
using Lesson8_Asp.ViewModels.Student;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lesson8_Asp.Controllers;

public class StudentController : Controller
{
    private readonly AppDbContext _appDbContext;

    public StudentController(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    [HttpGet]
    public IActionResult AllStudent()
    {
        var students = _appDbContext.Students
            .Include(x => x.Group)
            .Select(x => new AllStudentVM()
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                Surname = x.Surname,
                GroupName = x.Group.Name
            })
            .ToList();

        return View(students);
    }

    [HttpGet]
    public IActionResult AddStudent()
    {
        var groups = _appDbContext.Groups.ToList();

        ViewBag.groups = groups;
        return View();
    }

    [HttpPost]
    public IActionResult AddStudent(AddStudentVM model)
    {
        if (!ModelState.IsValid)
            return View();

        var student = new Student()
        {
            Name = model.Name,
            Surname = model.Surname,
            Email = model.Email,
            GroupId = model.GroupId
        };

        _appDbContext.Students.Add(student);
        _appDbContext.SaveChanges();

        return RedirectToAction("AllStudent");

    }


}
