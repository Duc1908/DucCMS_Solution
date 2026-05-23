using Microsoft.AspNetCore.Mvc;
using CMS.Data;
using CMS.Data.Entities;

public class CategoryController : Controller
{
    private readonly ApplicationDbContext _context;

    // Inject DbContext
    public CategoryController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        // Lấy dữ liệu thật từ SQL Server
        var list = _context.Categories.ToList();

        return View(list);
    }
}