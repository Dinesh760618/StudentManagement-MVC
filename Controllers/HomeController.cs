using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Mvc.Models;
using StudentManagement.Mvc.Models;

namespace StudentManagement.Mvc.Controllers;

public class HomeController : Controller
{
    // public IActionResult Index()
    // {
    //     // ViewBag.studentName = "Dinesh";
    //     ViewBag.StudentName = "Dinesh";
    //     ViewBag.Department = "ECE";
    //     ViewBag.Year = "Final Year";
    //     ViewData["College"] = "Kiot";
    //     return View();
    // }

//     public IActionResult Index()
// {
//     var student = new Student
//     {
//         Id = 1,
//         Name = "Dinesh",
//         Department = "ECE",
//         Year = "Final Year"
//     };

//     return View(student);
// }
    public IActionResult Index()
    {
        List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Dinesh", Department = "ECE", Year = "Final Year" },
            new Student { Id = 2, Name = "Pradeepa", Department = "CSE", Year = "Final Year" },
            new Student { Id = 3, Name = "Arun", Department = "IT", Year = "Third Year" }
        };

        return View(students);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
