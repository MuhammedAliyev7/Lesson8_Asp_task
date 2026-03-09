using Lesson8_Asp.Datas;
using Lesson8_Asp.Models.Entities.Concretes;
using Lesson8_Asp.ViewModels.Group;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lesson8_Asp.Controllers;

public class GroupController : Controller
{
    private readonly AppDbContext _appDbContext;

    public GroupController(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    [HttpGet]
    public IActionResult GetAllGroups()
    {
        var groups = _appDbContext.Groups
            .Include(x => x.Students)
            .Select(x => new AllGroupsViewModel()
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                StudentCount = x.Students.Count
            }).ToList();

        return View(groups);
    }


    [HttpGet]
    public IActionResult AddGroup()
    {
        return View();
    }

    [HttpPost]
    public IActionResult AddGroup(AddGroupViewModel model)
    {
        if (!ModelState.IsValid)
            return View();

        var group = new Group()
        {
            Name = model.Name,
            Description = model.Description
        };

        _appDbContext.Groups.Add(group);
        _appDbContext.SaveChanges();

        return RedirectToAction("GetAllGroups");
    }

    [HttpGet]
    public IActionResult DeleteGroup(int id)
    {
        var group = _appDbContext.Groups.FirstOrDefault(x => x.Id == id);

        _appDbContext.Groups.Remove(group);
        _appDbContext.SaveChanges();

        return RedirectToAction("GetAllGroups");
    }

    [HttpGet]
    public IActionResult DetailGroup(int id)
    {
        var group = _appDbContext.Groups
            .Include(x => x.Students)
            .Where(x => x.Id == id)
            .Select(x => new DetailGroupVM()
            {
                Name = x.Name,
                Description = x.Description,
                StudentCount = x.Students.Count,
                Students = x.Students.Select(x => new StudentForGroupViewModel()
                {
                    Name = x.Name,
                    Surname = x.Surname,
                    Email = x.Email
                }).ToList()
            })
            .FirstOrDefault();


        return View(group);
    }
}
