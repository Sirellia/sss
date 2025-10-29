using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UtilitiesPortal_MVC.Data;
using UtilitiesPortal_MVC.Models.Entities;
using UtilitiesPortal_MVC.Models.Enums;
using UtilitiesPortal_MVC.Models.ViewModels;

namespace UtilitiesPortal_MVC.Controllers;

public class PaymentController : Controller
{
    private readonly ApplicationDbContext _db;

    public PaymentController(ApplicationDbContext db)
    {
        _db = db;
    }
    
    public IActionResult Index(PaymentMethod? methodFilter, DateTime? dateFromFilter, DateTime? dateToFilter)
    {
        var payments = _db.Payments
            .Include(p => p.Bill) 
            .AsQueryable();

        if (methodFilter.HasValue)
        {
            payments = payments.Where(p => p.PaymentMethod == methodFilter.Value);
        }

        if (dateFromFilter.HasValue)
        {
            payments = payments.Where(p => p.PaymentDate >= dateFromFilter.Value);
        }

        if (dateToFilter.HasValue)
        {
            var endDate = dateToFilter.Value.AddDays(1);
            payments = payments.Where(p => p.PaymentDate < endDate);
        }

        var viewModel = new PaymentFilterVM
        {
            MethodFilter = methodFilter,
            DateFromFilter = dateFromFilter,
            DateToFilter = dateToFilter,
            Payments = payments.OrderByDescending(p => p.PaymentDate).ToList()
        };

        return View(viewModel);
    }
    
    public IActionResult Create()
    {
        ViewBag.Bills = new SelectList(_db.Bills, "Id", "BillNumber");
        return View();
    }
    
    [HttpPost]
    public IActionResult Create(Payment payment)
    {
        if (ModelState.IsValid)
        {
            payment.PaymentDate = DateTime.Now;
            _db.Payments.Add(payment);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        ViewBag.Bills = new SelectList(_db.Bills, "Id", "BillNumber");
        return View(payment);
    }
    
    public IActionResult Update(int id)
    {
        var payment = _db.Payments.FirstOrDefault(p => p.Id == id);
        if (payment == null)
            return NotFound();

        ViewBag.Bills = new SelectList(_db.Bills, "Id", "BillNumber", payment.BillId);
        return View(payment);
    }

    [HttpPost]
    public IActionResult Update(Payment payment)
    {
        if (ModelState.IsValid)
        {
            _db.Payments.Update(payment);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        ViewBag.Bills = new SelectList(_db.Bills, "Id", "BillNumber", payment.BillId);
        return View(payment);
    }
    
    [HttpPost]
    public IActionResult Delete(int id)
    {
        var payment = _db.Payments.FirstOrDefault(c => c.Id == id);
        if (payment == null)
        {
            return NotFound();
        }

        _db.Payments.Remove(payment);
        _db.SaveChanges();

        return RedirectToAction("Index");
    }
}