using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using T.Models;
using T.ViewModels;
using T.Hlpers.Enums;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.AspNetCore.Authorization;

namespace T.Controllers;

[Authorize]
public class DoctorController : Controller
{
    public readonly HosbitalContext context;

    public DoctorController(HosbitalContext context)
    {
        this.context = context;
    }

    public IActionResult Index(DoctorFilteredVM filters)
    {

        List<DoctorVM>? FilteredDcotors = context.Doctors
                            .Where(d => filters.Id == null || d.Id == filters.Id)
                            .Where(d => filters.FirstName == null || d.FirstName.Contains(filters.FirstName))
                            .Where(d => filters.LastName == null || d.LastName.Contains(filters.LastName))
                            .Where(d => !filters.Specialty.HasValue || d.Specialty == filters.Specialty.Value)
                            .Select(d => d.ToDoctorVM())
                            .ToList();



        DoctorFilteredListVM vm = new DoctorFilteredListVM
        {
            Filter = filters,
            Doctors = FilteredDcotors
        };

        return View(vm);
    }

    public IActionResult Details(int id)
    {
        var doctor = context.Doctors
                            .Include(a => a.Appointments)
                            .ThenInclude(p => p.Patient)
                            .FirstOrDefault(d => d.Id == id);

        if (doctor == null)
        {
            return NotFound();
        }

        var doctorVM = doctor.ToDoctorVM();

        return View(doctorVM);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DoctorCreateVM createVM)
    {
        if (ModelState.IsValid)
        {
            var doctor = new Doctor
            {
                FirstName = createVM.FirstName,
                LastName = createVM.LastName,
                Specialty = createVM.Specialty
            };

            context.Doctors.Add(doctor);
            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(createVM);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var doctor = await context.Doctors.FirstOrDefaultAsync(d => d.Id == id);
        if (doctor == null)
        {
            return NotFound();
        }

        var editVM = new DoctorCreateVM
        {
            FirstName = doctor.FirstName,
            LastName = doctor.LastName,
            Specialty = doctor.Specialty
        };

        return View(editVM);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DoctorCreateVM editVM)
    {
        if (id <= 0)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var doctor = await context.Doctors.FirstOrDefaultAsync(d => d.Id == id);
            if (doctor == null)
            {
                return NotFound();
            }

            // Update the doctor properties
            doctor.FirstName = editVM.FirstName;
            doctor.LastName = editVM.LastName;
            doctor.Specialty = editVM.Specialty;

            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(editVM);
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(int id)
    {
        var doctor = await context.Doctors.FirstOrDefaultAsync(d => d.Id == id);
        if (doctor == null)
        {
            return NotFound();
        }

        context.Doctors.Remove(doctor);
        await context.SaveChangesAsync();
        return Ok();
    }
}