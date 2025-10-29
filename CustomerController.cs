using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UtilitiesPortal_MVC.Data;
using UtilitiesPortal_MVC.Models.Entities;
using UtilitiesPortal_MVC.Models.ViewModels;

namespace UtilitiesPortal_MVC.Controllers;

public class CustomerController : Controller
{
    private readonly ApplicationDbContext _db;

    public CustomerController(ApplicationDbContext db)
    {
        _db = db;
    }
    
    public IActionResult Index(string nameFilter, string phoneFilter, string genderFilter)
    {
        var customers = _db.Customers.AsQueryable();

        // Фильтрация по имени
        if (!string.IsNullOrEmpty(nameFilter))
        {
            customers = customers.Where(c =>
                c.FirstName.Contains(nameFilter) ||
                c.LastName.Contains(nameFilter) ||
                (c.MiddleName != null && c.MiddleName.Contains(nameFilter)));
        }

        // Фильтрация по телефону
        if (!string.IsNullOrEmpty(phoneFilter))
        {
            customers = customers.Where(c => c.PhoneNumber.Contains(phoneFilter));
        }

        // Фильтрация по полу       
        if (!string.IsNullOrEmpty(genderFilter))
        {
            customers = customers.Where(c => c.Gender.ToString() == genderFilter);
        }

        var viewModel = new CustomerFilterVM
        {
            NameFilter = nameFilter,
            PhoneFilter = phoneFilter,
            GenderFilter = genderFilter,
            Customers = customers.ToList()
        };
    
        return View(viewModel);
    }
    
    public IActionResult Details(int id)
    {
        var customer = _db.Customers
            .Include(c => c.Address)
            .Include(c => c.Bills)
                .ThenInclude(b => b.Services)
            .Include(c => c.Bills)
                .ThenInclude(b => b.Payments)
            .FirstOrDefault(c => c.Id == id);

        if (customer == null)
        {
            return NotFound();
        }
        
        ViewBag.TotalDebt = _db.GetCustomerSimpleDebt(customer.Id);
        ViewBag.TotalTaxes = _db.CalculateCustomerTaxes(customer.Id);

        return View(customer);
    }

    
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Customer customer)
    {
        if (_db.Customers.Any(c => c.PhoneNumber == customer.PhoneNumber))
        {
            ModelState.AddModelError("PhoneNumber", "Клиент с таким номером телефона уже существует");
        }

        if (!string.IsNullOrEmpty(customer.Email) && _db.Customers.Any(c => c.Email == customer.Email))
        {
            ModelState.AddModelError("Email", "Клиент с таким email уже существует");
        }
        
        if (ModelState.IsValid)
        {
            customer.RegisteredAt = DateTime.Now;
            customer.IsActive = true;
            _db.Customers.Add(customer);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
            
        return View(customer);
    }
    
    public IActionResult Update(int? customerId)
    {
        var customer = _db.Customers.Find(customerId);
        if (customer == null)
        {
            return NotFound();
        }
            
        return View(customer);
    }
    
    [HttpPost]
    public IActionResult Update(Customer customer)
    {
        if (_db.Customers.Any(c => c.PhoneNumber == customer.PhoneNumber && c.Id != customer.Id))
        {
            ModelState.AddModelError("PhoneNumber", "Клиент с таким номером телефона уже существует");
        }

        if (!string.IsNullOrEmpty(customer.Email) && 
            _db.Customers.Any(c => c.Email == customer.Email && c.Id != customer.Id))
        {
            ModelState.AddModelError("Email", "Клиент с таким email уже существует");
        }
        
        if (ModelState.IsValid)
        {
            _db.Customers.Update(customer); 
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        return View(customer);
    }
    
    [HttpPost]
    public IActionResult Delete(int customerId)
    {
        var customer = _db.Customers.FirstOrDefault(c => c.Id == customerId);
        if (customer == null)
        {
            return NotFound();
        }

        _db.Customers.Remove(customer);
        _db.SaveChanges();

        return RedirectToAction("Index");
    }
}