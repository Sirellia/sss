using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UtilitiesPortal_MVC.Data;
using UtilitiesPortal_MVC.Models.Entities;
using UtilitiesPortal_MVC.Models.Enums;
using UtilitiesPortal_MVC.Models.ViewModels;

namespace UtilitiesPortal_MVC.Controllers;

public class ServiceController : Controller
{
    private readonly ApplicationDbContext _db;

    public ServiceController(ApplicationDbContext db)
    {
        _db = db;
    }
    
    public IActionResult Index(ServiceType? typeFilter, string descriptionFilter)
    {
        var servicesQuery = _db.Services
            .Include(s => s.Bill)
            .Include(s => s.Tariff)
            .AsQueryable();

        // Фильтрация
        if (typeFilter.HasValue)
        {
            servicesQuery = servicesQuery.Where(s => s.Type == typeFilter.Value);
        }

        if (!string.IsNullOrEmpty(descriptionFilter))
        {
            servicesQuery = servicesQuery.Where(s => s.Description.Contains(descriptionFilter));
        }

        var model = new ServiceFilterVM
        {
            TypeFilter = typeFilter,
            DescriptionFilter = descriptionFilter,
            Services = servicesQuery.ToList()
        };

        return View(model);
    }
    
    public IActionResult Create()
    {
        ViewBag.ServiceTypes = new SelectList(Enum.GetValues(typeof(ServiceType)).Cast<ServiceType>());
        ViewBag.Tariffs = new SelectList(_db.Tariffs
                .Where(t => t.EffectiveTo == null || t.EffectiveTo > DateTime.Now)
                .Select(t => new 
                {
                    t.Id,
                    DisplayText = $"{t.Type} - {t.Rate} {t.Unit} (с {t.EffectiveFrom:dd.MM.yyyy})"
                }), 
            "Id", "DisplayText");

        ViewBag.Bills = new SelectList(_db.Bills
                .Where(b => !b.IsPaid)
                .Select(b => new 
                {
                    b.Id,
                    DisplayText = $"{b.BillNumber} - {b.TotalAmount:C} (до {b.DueDate:dd.MM.yyyy})"
                }), 
            "Id", "DisplayText");
    
        return View();
    }

    [HttpPost]
    public IActionResult Create(Service service)
    {
        if (ModelState.IsValid)
        {
            _db.Services.Add(service);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
        
        return View(service);
    }
    
    [HttpGet]
    public IActionResult Update(int id)
    {
        var service = _db.Services
            .Include(s => s.Bill)
            .Include(s => s.Tariff)
            .FirstOrDefault(s => s.Id == id);

        if (service == null)
            return NotFound();

        ViewBag.ServiceTypes = new SelectList(Enum.GetValues(typeof(ServiceType)).Cast<ServiceType>());
        ViewBag.Tariffs = new SelectList(_db.Tariffs
                .Where(t => t.EffectiveTo == null || t.EffectiveTo > DateTime.Now)
                .Select(t => new 
                {
                    t.Id,
                    DisplayText = $"{t.Type} - {t.Rate} {t.Unit} (с {t.EffectiveFrom:dd.MM.yyyy})"
                }), 
            "Id", "DisplayText");

        ViewBag.Bills = _db.Bills
            .Select(b => new SelectListItem
            {
                Text = $"{b.BillNumber} - {b.TotalAmount:C}",
                Value = b.Id.ToString(),
                Selected = b.Id == service.BillId
            })
            .ToList();
        
        return View(service);
    }

    [HttpPost]
    public IActionResult Update(Service service)
    {
        if (ModelState.IsValid)
        {
            _db.Services.Update(service);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
        
        return View(service);
    }

    
    [HttpPost]
    public IActionResult Delete(int id)
    {
        var service = _db.Services.FirstOrDefault(c => c.Id == id);
        if (service == null)
        {
            return NotFound();
        }

        _db.Services.Remove(service);
        _db.SaveChanges();

        return RedirectToAction("Index");
    }
}