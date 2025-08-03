using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using T.Models;
using T.ViewModels;

namespace T.Controllers;

[Authorize]
public class PatientsController : Controller
{
    public readonly HosbitalContext context;

    public PatientsController(HosbitalContext context)
    {
        this.context = context;
    }


    public IActionResult Index(PatientFilterVM patientFilters)
    {

        List<PatientVM>? patientFiltiredVM = context.Patients
                    .Where(p => patientFilters.Id == null || patientFilters.Id == p.Id)
                    .Where(p => patientFilters.FirstName == null || p.FirstName.Contains(patientFilters.FirstName))
                    .Where(p => patientFilters.LastName == null || p.LastName.Contains(patientFilters.LastName))
                    .Where(p => patientFilters.Email == null || p.Email.Contains(patientFilters.Email))
                    .Select(p => p.ToPatientVM())
                    .ToList();

        PatientFilteredListVM vm = new PatientFilteredListVM
        {
            Filter = patientFilters,
            patients = patientFiltiredVM
        };

        return View(vm);
    }

    public IActionResult Details(int id)
    {
        var patient = context.Patients
                .Include(p => p.Appointments)
                .ThenInclude(d => d.Doctor)
                .FirstOrDefault(p => p.Id == id);


        if (patient == null)
        {
            return NotFound();
        }



        var vm = patient.ToPatientVM();


        return View(vm);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PatientCreateVM createVM)
    {
        if (ModelState.IsValid)
        {
            var patient = new Patient
            {
                FirstName = createVM.FirstName,
                LastName = createVM.LastName,
                Email = createVM.Email,
                PhoneNumber = createVM.PhoneNumber,
                DateOfBirth = createVM.DateOfBirth
            };

            context.Patients.Add(patient);
            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(createVM);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var patient = await context.Patients.FirstOrDefaultAsync(p => p.Id == id);
        if (patient == null)
        {
            return NotFound();
        }

        var editVM = new PatientCreateVM
        {
            FirstName = patient.FirstName,
            LastName = patient.LastName,
            Email = patient.Email,
            PhoneNumber = patient.PhoneNumber,
            DateOfBirth = patient.DateOfBirth
        };

        return View(editVM);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PatientCreateVM editVM)
    {
        if (id <= 0)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var patient = await context.Patients.FirstOrDefaultAsync(p => p.Id == id);
            if (patient == null)
            {
                return NotFound();
            }

            // Start Update the data
            patient.FirstName = editVM.FirstName;
            patient.LastName = editVM.LastName;
            patient.Email = editVM.Email;
            patient.PhoneNumber = editVM.PhoneNumber;
            patient.DateOfBirth = editVM.DateOfBirth;
            // End Update the data

            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(editVM);
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(int id)
    {
        var patient = await context.Patients.FirstOrDefaultAsync(p => p.Id == id);
        if (patient == null)
        {
            return NotFound();
        }

        context.Patients.Remove(patient);
        await context.SaveChangesAsync();
        return Ok();
    }
}