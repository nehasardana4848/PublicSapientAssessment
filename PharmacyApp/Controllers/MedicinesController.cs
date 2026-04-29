using Microsoft.AspNetCore.Mvc;
using PharmacyApp.Models;
using PharmacyApp.Services;

namespace PharmacyApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MedicinesController : ControllerBase
{
    private readonly DataService _dataService;

    public MedicinesController(DataService dataService)
    {
        _dataService = dataService;
    }

    [HttpGet]
    public ActionResult<List<Medicine>> GetAll([FromQuery] string? search)
    {
        var medicines = _dataService.GetMedicines();
        if (!string.IsNullOrWhiteSpace(search))
        {
            medicines = medicines.Where(m =>
                m.FullName.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        return Ok(medicines);
    }

    [HttpGet("{id}")]
    public ActionResult<Medicine> GetById(int id)
    {
        var medicines = _dataService.GetMedicines();
        var medicine = medicines.FirstOrDefault(m => m.Id == id);
        if (medicine == null) return NotFound();
        return Ok(medicine);
    }

    [HttpPost]
    public ActionResult<Medicine> Add(Medicine medicine)
    {
        var medicines = _dataService.GetMedicines();
        medicine.Id = medicines.Any() ? medicines.Max(m => m.Id) + 1 : 1;
        medicines.Add(medicine);
        _dataService.SaveMedicines(medicines);
        return CreatedAtAction(nameof(GetById), new { id = medicine.Id }, medicine);
    }
}
