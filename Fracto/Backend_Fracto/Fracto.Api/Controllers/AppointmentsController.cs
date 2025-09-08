using Microsoft.AspNetCore.Mvc;
using Fracto.Models;
using Fracto.Data;
using Fracto.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Fracto.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AppointmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAppointments()
        {
            return Ok(_context.Appointments.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetAppointment(int id)
        {
            var appointment = _context.Appointments.Find(id);
            if (appointment == null) return NotFound();
            return Ok(appointment);
        }

        // [HttpPost]
        // public IActionResult CreateAppointment(Appointment appointment)
        // {
        //     _context.Appointments.Add(appointment);
        //     _context.SaveChanges();
        //     return CreatedAtAction(nameof(GetAppointment), new { id = appointment.AppointmentId }, appointment);
        // }

    
        [HttpPut("{id}")]
        public IActionResult UpdateAppointment(int id, Appointment appointment)
        {
            var existing = _context.Appointments.Find(id);
            if (existing == null) return NotFound();

            existing.AppointmentDate = appointment.AppointmentDate;
            existing.TimeSlot = appointment.TimeSlot;
            existing.Status = appointment.Status;

            _context.SaveChanges();
            return NoContent();
        }

        // [HttpDelete("{id}")]
        // public IActionResult DeleteAppointment(int id)
        // {
        //     var appointment = _context.Appointments.Find(id);
        //     if (appointment == null) return NotFound();

        //     _context.Appointments.Remove(appointment);
        //     _context.SaveChanges();
        //     return NoContent();
        // }


        /// -----------------my new methods are here okay 
        [Authorize]
        [HttpPost]
        public IActionResult CreateAppointment([FromBody] AppointmentCreateDto dto)
        {
            // get logged in user id from token
            var uid = User.FindFirst("uid")?.Value;
            if (string.IsNullOrEmpty(uid)) return Unauthorized();
            int userId = int.Parse(uid);

            // validate doctor exists
            var doctor = _context.Doctors.Find(dto.DoctorId);
            if (doctor == null) return BadRequest(new { message = "Doctor not found" });

            var dateOnly = dto.AppointmentDate.Date;

            // check slot availability
            var conflict = _context.Appointments.Any(a =>
                a.DoctorId == dto.DoctorId &&
                a.AppointmentDate.Date == dateOnly &&
                a.TimeSlot == dto.TimeSlot);

            if (conflict) return BadRequest(new { message = "Slot already booked" });

            var appt = new Appointment
            {
                UserId = userId,
                DoctorId = dto.DoctorId,
                AppointmentDate = dateOnly,
                TimeSlot = dto.TimeSlot,
                Status = "Booked"
            };

            _context.Appointments.Add(appt);
            _context.SaveChanges();

            var response = new AppointmentResponseDto
            {
                AppointmentId = appt.AppointmentId,
                DoctorId = appt.DoctorId,
                DoctorName = doctor.Name,
                AppointmentDate = appt.AppointmentDate,
                TimeSlot = appt.TimeSlot,
                Status = appt.Status
            };

            return Ok(response); // or CreatedAtAction if you want location header
        }
        // get appointments for current user
        [Authorize]
        [HttpGet("my")]
        public IActionResult GetMyAppointments()
        {
            var uid = User.FindFirst("uid")?.Value;
            if (string.IsNullOrEmpty(uid)) return Unauthorized();
            int userId = int.Parse(uid);

            var list = _context.Appointments
                .Where(a => a.UserId == userId)
                .Include(a => a.Doctor)
                .Select(a => new AppointmentResponseDto
                {
                    AppointmentId = a.AppointmentId,
                    DoctorId = a.DoctorId,
                    DoctorName = a.Doctor!.Name,
                    AppointmentDate = a.AppointmentDate,
                    TimeSlot = a.TimeSlot,
                    Status = a.Status
                })
                .OrderByDescending(a => a.AppointmentDate)
                .ToList();

            return Ok(list);
        }
        // cancel appointment (soft cancel by status)
        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult CancelAppointment(int id)
        {
            var uid = User.FindFirst("uid")?.Value;
            if (string.IsNullOrEmpty(uid)) return Unauthorized();
            int userId = int.Parse(uid);

            var appt = _context.Appointments.Find(id);
            if (appt == null) return NotFound();

            // only owner or admin can cancel
            var isAdmin = User.IsInRole("Admin");
            if (appt.UserId != userId && !isAdmin) return Forbid();

            appt.Status = "Cancelled";
            _context.SaveChanges();

            return Ok(new { message = "Appointment cancelled" });
        }




    }
}
