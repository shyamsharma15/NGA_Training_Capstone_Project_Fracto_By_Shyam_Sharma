using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fracto.Data;
using Fracto.Models;
using Fracto.Api.DTOs;

namespace Fracto.Api.Controllers
{
    [ApiController]
    [Route("api/admin/appointments")]
    [Authorize(Roles = "Admin")] // sirf Admin hi access kar paaye
    public class AdminAppointmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AdminAppointmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Get all appointments
        [HttpGet]
        public IActionResult GetAllAppointments()
        {
            var list = _context.Appointments
                .Include(a => a.User)
                .Include(a => a.Doctor)
                .OrderByDescending(a => a.AppointmentDate)
                .ToList()  // <-- yahan pe database se data memory me aa gaya mera 
                .Select(a => new AdminAppointmentDto
                {
                    AppointmentId = a.AppointmentId,
                    UserName = a.User?.Username ?? "Unknown User", // agar database se null user aaya toh Unknown User show hoga yahan mera 
                    DoctorName = a.Doctor?.Name ?? "Unknown Doctor",
                    AppointmentDate = a.AppointmentDate,
                    TimeSlot = a.TimeSlot,
                    Status = a.Status
                })
                .ToList();

            return Ok(list);
        }

        // 2. Get appointment by Id
        [HttpGet("{id}")]
        public IActionResult GetAppointment(int id)
        {
            var appt = _context.Appointments
                .Include(a => a.User)
                .Include(a => a.Doctor)
                .FirstOrDefault(a => a.AppointmentId == id);

            if (appt == null) return NotFound();

            var dto = new AdminAppointmentDto
            {
                AppointmentId = appt.AppointmentId,
                UserName = appt.User?.Username?? "Unknown User", 
                DoctorName = appt.Doctor?.Name?? "Unknown Doctor",
                AppointmentDate = appt.AppointmentDate,
                TimeSlot = appt.TimeSlot,
                Status = appt.Status
            };

            return Ok(dto);
        }

        // 3. Create appointment
        [HttpPost]
        public IActionResult CreateAppointment(Appointment appointment)
        {
            var doctor = _context.Doctors.Find(appointment.DoctorId);
            if (doctor == null) return BadRequest(new { message = "Doctor not found" });

            var user = _context.Users.Find(appointment.UserId);
            if (user == null) return BadRequest(new { message = "User not found" });

            var conflict = _context.Appointments.Any(a =>
                a.DoctorId == appointment.DoctorId &&
                a.AppointmentDate.Date == appointment.AppointmentDate.Date &&
                a.TimeSlot == appointment.TimeSlot);

            if (conflict) return BadRequest(new { message = "Slot already booked" });

            appointment.Status = "Booked";
            _context.Appointments.Add(appointment);
            _context.SaveChanges();

            var dto = new AdminAppointmentDto
            {
                AppointmentId = appointment.AppointmentId,
                UserName = user.Username,
                DoctorName = doctor.Name,
                AppointmentDate = appointment.AppointmentDate,
                TimeSlot = appointment.TimeSlot,
                Status = appointment.Status
            };

            return CreatedAtAction(nameof(GetAppointment), new { id = appointment.AppointmentId }, dto);
        }

        // 4. Update appointment
        [HttpPut("{id}")]
        public IActionResult UpdateAppointment(int id, Appointment appointment)
        {
            var existing = _context.Appointments.Find(id);
            if (existing == null) return NotFound();

            existing.AppointmentDate = appointment.AppointmentDate;
            existing.TimeSlot = appointment.TimeSlot;
            existing.Status = appointment.Status;

            _context.SaveChanges();

            var dto = new AdminAppointmentDto
            {
                AppointmentId = existing.AppointmentId,
                UserName = _context.Users.Find(existing.UserId)?.Username ?? "",
                DoctorName = _context.Doctors.Find(existing.DoctorId)?.Name ?? "",
                AppointmentDate = existing.AppointmentDate,
                TimeSlot = existing.TimeSlot,
                Status = existing.Status
            };

            return Ok(dto);
        }

        // 5. Cancel appointment
        [HttpDelete("{id}")]
        public IActionResult CancelAppointment(int id)
        {
            var appt = _context.Appointments.Find(id);
            if (appt == null) return NotFound();

            appt.Status = "Cancelled";
            _context.SaveChanges();

            return Ok(new { message = "Appointment cancelled by admin" });
        }
    }
}
