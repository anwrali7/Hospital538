using Hospital538.Data;
using Hospital538.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hospital538.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class AppointmentController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();

        // Show all appointments in a table
        public IActionResult Index()
        {
            // Doctor first, then the specialization of the doctor
            var appointments = context.Appointments
                .Include(a => a.Doctor)
                .ThenInclude(d => d.Specialization)
                .OrderBy(a => a.AppointmentDate)
                .ThenBy(a => a.AppointmentTime)
                .ToList();

            return View(appointments);
        }

        // Open the booking form for the selected doctor
        public IActionResult Create(int id)
        {
            var doctor = context.Doctors
                .Include(d => d.Specialization)
                .FirstOrDefault(d => d.Id == id);

            if (doctor == null)
            {
                return NotFound();
            }

            // Show the doctor name and specialization above the form
            ViewBag.DoctorName = doctor.Name;
            ViewBag.SpecializationName = doctor.Specialization.Name;

            var appointment = new Appointment();
            appointment.DoctorId = doctor.Id;
            appointment.AppointmentDate = DateTime.Today;

            return View(appointment);
        }

        // Save the appointment after submitting the form
        [HttpPost]
        public IActionResult Create(Appointment appointment)
        {
            // Patient name is required
            if (string.IsNullOrWhiteSpace(appointment.PatientName))
            {
                var doctor = context.Doctors
                    .Include(d => d.Specialization)
                    .FirstOrDefault(d => d.Id == appointment.DoctorId);

                ViewBag.DoctorName = doctor.Name;
                ViewBag.SpecializationName = doctor.Specialization.Name;
                ViewBag.Error = "Please enter the patient name.";

                return View(appointment);
            }

            // The id in the link is the doctor id, so reset it before saving
            appointment.Id = 0;
            context.Appointments.Add(appointment);
            context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
