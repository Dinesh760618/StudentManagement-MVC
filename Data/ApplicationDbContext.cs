using Microsoft.EntityFrameworkCore;
using StudentManagement.Mvc.Models;

namespace  StudentManagement.Mvc.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : base(options)
    {}
    public DbSet<Student> Students{get; set;}
}