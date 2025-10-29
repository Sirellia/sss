using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UtilitiesPortal_MVC.Data;
using UtilitiesPortal_MVC.Models.Entities;
using UtilitiesPortal_MVC.Models.ViewModels;

namespace UtilitiesPortal_MVC.Controllers;

public class AddressController : Controller
{
    private readonly ApplicationDbContext _db;

    public AddressController(ApplicationDbContext db)
    {
        _db = db;
    }
    
    public IActionResult Index(string countryFilter, string cityFilter)
    {
        var addresses = _db.Addresses.Include(a => a.Customer).AsQueryable();

        // Фильтрация по стране
        if (!string.IsNullOrEmpty(countryFilter))
        {
            addresses = addresses.Where(a => a.Country.Contains(countryFilter));
        }

        // Фильтрация по городу
        if (!string.IsNullOrEmpty(cityFilter))
        {
            addresses = addresses.Where(a => a.City.Contains(cityFilter));
        }

        var viewModel = new AddressFilterVM
        {
            CountryFilter = countryFilter,
            CityFilter = cityFilter,
            Addresses = addresses.ToList()
        };

        return View(viewModel);
    }

    public IActionResult Details(int id)
    {
        var address = _db.Addresses
            .Include(a => a.Customer)
            .FirstOrDefault(a => a.Id == id);

        if (address == null)
        {
            return NotFound();
        }

        return View(address);
    }

        public IActionResult Create()
        {
            // Получаем ID клиентов, у которых уже есть адрес
            var customersWithAddress = _db.Addresses.Select(a => a.CustomerId).ToList();
            
            // Выбираем только клиентов без адреса
            ViewBag.Customers = _db.Customers
                .Where(c => !customersWithAddress.Contains(c.Id))
                .Select(c => new SelectListItem 
                {
                    Value = c.Id.ToString(),
                    Text = $"{c.LastName} {c.FirstName} {c.MiddleName}"
                })
                .ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(Address address)
        {
            if (ModelState.IsValid)
            {
                
                _db.Addresses.Add(address);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            var customersWithAddress = _db.Addresses.Select(a => a.CustomerId).ToList();
            ViewBag.Customers = _db.Customers
                .Where(c => !customersWithAddress.Contains(c.Id))
                .Select(c => new SelectListItem 
                {
                    Value = c.Id.ToString(),
                    Text = $"{c.LastName} {c.FirstName} {c.MiddleName}"
                })
                .ToList();

            return View(address);
        }

    public IActionResult Update(int id)
    {
        var address = _db.Addresses.Find(id);
        if (address == null)
        {
            return NotFound();
        }
        
        var customersWithAddress = _db.Addresses
            .Where(a => a.Id != id) // исключаем текущий адрес
            .Select(a => a.CustomerId)
            .ToList();

        ViewBag.Customers = _db.Customers
            .Where(c => !customersWithAddress.Contains(c.Id) || c.Id == address.CustomerId)
            .Select(c => new SelectListItem 
            {
                Value = c.Id.ToString(),
                Text = $"{c.LastName} {c.FirstName} {c.MiddleName}",
                Selected = c.Id == address.CustomerId
            })
            .ToList();

        return View(address);
    }

    [HttpPost]
    public IActionResult Update(Address address)
    {
        if (ModelState.IsValid)
        {
            _db.Addresses.Update(address);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
        
        var customersWithAddress = _db.Addresses
            .Where(a => a.Id != address.Id)
            .Select(a => a.CustomerId)
            .ToList();

        ViewBag.Customers = _db.Customers
            .Where(c => !customersWithAddress.Contains(c.Id) || c.Id == address.CustomerId)
            .Select(c => new SelectListItem 
            {
                Value = c.Id.ToString(),
                Text = $"{c.LastName} {c.FirstName} {c.MiddleName}",
                Selected = c.Id == address.CustomerId
            })
            .ToList();

        return View(address);
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var address = _db.Addresses.FirstOrDefault(a => a.Id == id);
        if (address == null)
        {
            return NotFound();
        }

        _db.Addresses.Remove(address);
        _db.SaveChanges();

        return RedirectToAction("Index");
    }
}