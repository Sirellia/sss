using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UtilitiesPortal_MVC.Data;
using UtilitiesPortal_MVC.Models.Entities;
using UtilitiesPortal_MVC.Models.ViewModels;

namespace UtilitiesPortal_MVC.Controllers;

public class BillController : Controller
{
    private readonly ApplicationDbContext _db;

    public BillController(ApplicationDbContext db)
    {
        _db = db;
    }
    
    public IActionResult Index(string billNumberFilter, bool? isPaidFilter)
    {
        var bills = _db.Bills
            .Include(b => b.Customer)
            .Include(b => b.Services)
            .Include(b => b.Payments)
            .AsQueryable();

        // Фильтрация по номеру счета
        if (!string.IsNullOrEmpty(billNumberFilter))
        {
            bills = bills.Where(b => b.BillNumber.Contains(billNumberFilter));
        }

        // Фильтрация по статусу оплаты
        if (isPaidFilter.HasValue)
        {
            bills = bills.Where(b => b.IsPaid == isPaidFilter.Value);
        }

        var viewModel = new BillFilterVM
        {
            BillNumberFilter = billNumberFilter,
            IsPaidFilter = isPaidFilter,
            Bills = bills.ToList()
        };

        return View(viewModel);
    }
    
    public IActionResult Create()
    {
        ViewBag.Customers = _db.Customers
            .Select(c => new SelectListItem 
            {
                Value = c.Id.ToString(),
                Text = $"{c.LastName} {c.FirstName} {c.MiddleName}"
            })
            .ToList();

        ViewBag.Services = _db.Services
            .Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Description
            })
            .ToList();

        return View();
    }
    
    [HttpPost]
    public IActionResult Create(Bill bill, List<int> selectedServices)
    {
        if (ModelState.IsValid)
        {
            if (_db.Bills.Any(b => b.BillNumber == bill.BillNumber))
            {
                ModelState.AddModelError("BillNumber", "Счет с таким номером уже существует");
                return ViewWithSelectLists(bill, selectedServices);
            }
            
            if (selectedServices != null && selectedServices.Any())
            {
                bill.Services = _db.Services.Where(s => selectedServices.Contains(s.Id)).ToList();
            }

            _db.Bills.Add(bill);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        return ViewWithSelectLists(bill, selectedServices);
    }
    
    public IActionResult Update(int id)
    {
        var bill = _db.Bills
            .Include(b => b.Services)
            .FirstOrDefault(b => b.Id == id);
    
        if (bill == null)
        {
            return NotFound();
        }
        
        var billServiceIds = bill.Services.Select(s => s.Id).ToList();

        ViewBag.Customers = _db.Customers
            .Select(c => new SelectListItem 
            {
                Value = c.Id.ToString(),
                Text = $"{c.LastName} {c.FirstName} {c.MiddleName}",
                Selected = c.Id == bill.CustomerId
            })
            .ToList();

        ViewBag.Services = _db.Services
            .AsEnumerable() 
            .Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Description,
                Selected = billServiceIds.Contains(s.Id)
            })
            .ToList();

        return View(bill);
    }
    
    [HttpPost]
    public IActionResult Update(Bill bill, List<int> selectedServices)
    {
        if (ModelState.IsValid)
        {
            if (_db.Bills.Any(b => b.BillNumber == bill.BillNumber && b.Id != bill.Id))
            {
                ModelState.AddModelError("BillNumber", "Счет с таким номером уже существует");
                return ViewWithSelectLists(bill, selectedServices);
            }

            var existingBill = _db.Bills
                .AsNoTracking()
                .Include(b => b.Services)
                .FirstOrDefault(b => b.Id == bill.Id);
            
            bill.Services = _db.Services.Where(s => selectedServices.Contains(s.Id)).ToList();
        
            _db.Update(bill);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        return ViewWithSelectLists(bill, selectedServices);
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
    
    
    private IActionResult ViewWithSelectLists(Bill bill, List<int> selectedServices)
    {
        ViewBag.Customers = _db.Customers
            .Select(c => new SelectListItem 
            {
                Value = c.Id.ToString(),
                Text = $"{c.LastName} {c.FirstName} {c.MiddleName}",
                Selected = c.Id == bill.CustomerId
            })
            .ToList();

        ViewBag.Services = _db.Services
            .Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Description,
                Selected = selectedServices != null && selectedServices.Contains(s.Id)
            })
            .ToList();

        return View(bill);
    }
    
    
}