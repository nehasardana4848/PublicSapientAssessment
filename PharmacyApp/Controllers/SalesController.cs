using Microsoft.AspNetCore.Mvc;
using PharmacyApp.Models;
using PharmacyApp.Services;

namespace PharmacyApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly DataService _dataService;

    public SalesController(DataService dataService)
    {
        _dataService = dataService;
    }

    [HttpGet]
    public ActionResult<List<SaleRecord>> GetAll()
    {
        return Ok(_dataService.GetSales());
    }

    [HttpPost]
    public ActionResult<SaleRecord> Add(SaleRecord sale)
    {
        var medicines = _dataService.GetMedicines();
        var medicine = medicines.FirstOrDefault(m => m.Id == sale.MedicineId);
        if (medicine == null) return BadRequest("Medicine not found");
        if (medicine.Quantity < sale.QuantitySold) return BadRequest("Insufficient stock");

        medicine.Quantity -= sale.QuantitySold;
        _dataService.SaveMedicines(medicines);

        var sales = _dataService.GetSales();
        sale.Id = sales.Any() ? sales.Max(s => s.Id) + 1 : 1;
        sale.MedicineName = medicine.FullName;
        sale.TotalPrice = medicine.Price * sale.QuantitySold;
        sale.SaleDate = DateTime.Now;
        sales.Add(sale);
        _dataService.SaveSales(sales);

        return Ok(sale);
    }
}
