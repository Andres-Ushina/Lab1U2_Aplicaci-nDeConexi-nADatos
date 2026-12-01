using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NortwindIntegralLab.Data;
using NortwindIntegralLab.Models;

namespace NortwindIntegralLab.Controllers;

public class HomeController : Controller
{
    private readonly NorthwindContext _context;

    public HomeController(NorthwindContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalCategories = await _context.Categories.CountAsync();
        ViewBag.TotalCustomers = await _context.Customers.CountAsync();
        ViewBag.TotalEmployees = await _context.Employees.CountAsync();
        ViewBag.TotalOrders = await _context.Orders.CountAsync();
        ViewBag.TotalProducts = await _context.Products.CountAsync();
        ViewBag.TotalShippers = await _context.Shippers.CountAsync();
        ViewBag.TotalSuppliers = await _context.Suppliers.CountAsync();
        ViewBag.TotalRegions = await _context.Regions.CountAsync();
        ViewBag.TotalTerritories = await _context.Territories.CountAsync();
        ViewBag.TotalOrderDetails = await _context.OrderDetails.CountAsync();
        ViewBag.TotalUsStates = await _context.UsStates.CountAsync();
        ViewBag.TotalEmployeeTerritories = await _context.Employees
            .SelectMany(employee => employee.Territories)
            .CountAsync();
        return View();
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
