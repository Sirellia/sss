using Microsoft.AspNetCore.Mvc;
using UtilitiesPortal_MVC.Data;
using UtilitiesPortal_MVC.Models.Entities;
using UtilitiesPortal_MVC.Models.Enums;
using UtilitiesPortal_MVC.Models.ViewModels;

namespace UtilitiesPortal_MVC.Controllers;

public class TariffController : Controller
{
    private readonly ApplicationDbContext _db;

    public TariffController(ApplicationDbContext db)
    {
        _db = db;
    }
    
    public IActionResult Index(string typeFilter)
    {
        var tariffs = _db.Tariffs.AsQueryable();

        // Фильтрация по типу услуги
        if (!string.IsNullOrEmpty(typeFilter) && Enum.TryParse(typeFilter, out ServiceType serviceType))
        {
            tariffs = tariffs.Where(t => t.Type == serviceType);
        }

        var viewModel = new TariffFilterVM
        {
            TypeFilter = typeFilter,
            Tariffs = tariffs.ToList()
        };
    
        return View(viewModel);
    }
    
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Tariff tariff)
    {
        if (ModelState.IsValid)
        {
            if (tariff.EffectiveTo.HasValue && tariff.EffectiveTo < tariff.EffectiveFrom)
            {
                ModelState.AddModelError("EffectiveTo", "Дата окончания не может быть раньше даты начала");
                return View(tariff);
            }

            _db.Tariffs.Add(tariff);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
            
        return View(tariff);
    }
    
    public IActionResult Update(int? id)
    {
        var tariff = _db.Tariffs.Find(id);
        if (tariff == null)
        {
            return NotFound();
        }
            
        return View(tariff);
    }
    
    [HttpPost]
    public IActionResult Update(Tariff tariff)
    {
        if (ModelState.IsValid)
        {
            if (tariff.EffectiveTo.HasValue && tariff.EffectiveTo < tariff.EffectiveFrom)
            {
                ModelState.AddModelError("EffectiveTo", "Дата окончания не может быть раньше даты начала");
                return View(tariff);
            }

            _db.Tariffs.Update(tariff); 
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        return View(tariff);
    }
    
    [HttpPost]
    public IActionResult Delete(int id)
    {
        var tariff = _db.Tariffs.FirstOrDefault(t => t.Id == id);
        if (tariff == null)
        {
            return NotFound();
        }

        _db.Tariffs.Remove(tariff);
        _db.SaveChanges();

        return RedirectToAction("Index");
    }
}