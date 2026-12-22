using Microsoft.AspNetCore.Mvc;
using StudentManagement.Mvc.Models;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Mvc.Data;

namespace StudentManagement.Mvc.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

public HomeController(ApplicationDbContext context)
{
    _context = context;
}

public async Task<IActionResult> Index()
{
    var students = await _context.Students.ToListAsync();

    return View(students);
}


[HttpGet]
public IActionResult Create()
{
    return View();
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(Student student)
{
    if (!ModelState.IsValid)
    {
        return View(student);
    }

    _context.Students.Add(student);
    await _context.SaveChangesAsync();

    return RedirectToAction("Index");
}

[HttpGet]
public async Task<IActionResult> Edit(int id)
{
    var student = await _context.Students.FindAsync(id);

    if (student == null)
    {
        return NotFound();
    }

    return View(student);
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, Student student)
{
    if (id != student.Id)
    {
        return NotFound();
    }

    if (!ModelState.IsValid)
    {
        return View(student);
    }

    _context.Students.Update(student);
    await _context.SaveChangesAsync();

    return RedirectToAction("Index");
}

[HttpGet]
public async Task<IActionResult> Delete(int id)
{
    var student = await _context.Students.FindAsync(id);

    if (student == null)
    {
        return NotFound();
    }

    return View(student);
}

[HttpPost, ActionName("Delete")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteConfirmed(int id)
{
    var student = await _context.Students.FindAsync(id);

    if (student == null)
    {
        return NotFound();
    }

    _context.Students.Remove(student);
    await _context.SaveChangesAsync();

    return RedirectToAction("Index");
}
}