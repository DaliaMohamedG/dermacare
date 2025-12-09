using EgyptionPioneersProject.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Services;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EgyptionPioneersProject.Controllers
{
    public class AppointmentPageController : Controller
    {
        private readonly IAppointmentService _service;

        public AppointmentPageController(IAppointmentService service)
        {
            _service = service;
        }

        public async Task<IActionResult> AvailableAppointments()
        {
            var appointments = await _service.GetAllAsync();

            var available = appointments
                .Where(a => a.A_Status == "Available")
                .ToList();

            return View("~/Views/AvailableAppointments.cshtml", available);
        }

        public async Task<IActionResult> ConfirmBooking(int appointmentId)
        {
            var appointment = (await _service.GetAllAsync())
                .FirstOrDefault(a => a.Ap_Id == appointmentId);

            if (appointment == null)
                return RedirectToAction("AvailableAppointments");

            var model = new ConfirmBookingViewModel
            {
                AppointmentId = appointment.Ap_Id,
                DoctorName = appointment.Doctor?.D_Name ?? "Unknown Doctor",
                Date = appointment.A_Date,
                Time = appointment.A_Time,
                BookingNumber = new Random().Next(1000, 9999)
            };

            return View("~/Views/ConfirmBooking.cshtml", model);
        }
    }
}
