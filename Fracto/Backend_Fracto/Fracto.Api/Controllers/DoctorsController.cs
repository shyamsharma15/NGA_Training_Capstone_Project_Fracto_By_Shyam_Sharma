using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fracto.Models;
using Fracto.Data;
using Microsoft.AspNetCore.Authorization;
using Fracto.Api.DTOs;


namespace Fracto.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DoctorsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetDoctors()
        {
            return Ok(_context.Doctors.ToList());
        }
        [AllowAnonymous]
        [HttpGet("{id}")]
        public IActionResult GetDoctor(int id)
        {
            var doctor = _context.Doctors.Find(id);
            if (doctor == null) return NotFound();
            return Ok(doctor);
        }


        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult CreateDoctor(Doctor doctor)
        {
            _context.Doctors.Add(doctor);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetDoctor), new { id = doctor.DoctorId }, doctor);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateDoctor(int id, Doctor doctor)
        {
            var existing = _context.Doctors.Find(id);
            if (existing == null) return NotFound();

            existing.Name = doctor.Name;
            existing.City = doctor.City;
            existing.SpecializationId = doctor.SpecializationId;
            existing.Rating = doctor.Rating;

            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteDoctor(int id)
        {
            var doctor = _context.Doctors.Find(id);
            if (doctor == null) return NotFound();

            _context.Doctors.Remove(doctor);
            _context.SaveChanges();
            return NoContent();
        }

        [HttpGet("secure")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetSecureData()
        {
            return Ok("Only Admin can see this");
        }


        // ...
        [AllowAnonymous]
        [HttpGet("cities")]

        public IActionResult GetCities()
        {
            var cities = _context.Doctors
                .Select(d => d.City)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
            return Ok(cities);
        }

        [AllowAnonymous]
        [HttpGet("search")]

        public IActionResult Search([FromQuery] string? city, [FromQuery] int? specializationId, [FromQuery] DateTime? date, [FromQuery] double? minRating)
        {
            var q = _context.Doctors.AsQueryable();

            if (!string.IsNullOrWhiteSpace(city))
                q = q.Where(d => d.City == city);

            if (specializationId.HasValue && specializationId.Value > 0)
                q = q.Where(d => d.SpecializationId == specializationId.Value);
            
            if (minRating.HasValue)
            q = q.Where(d => d.Rating >= minRating.Value);

            // Availability by date: doctor ko exclude karo agar us date par koi appointment hai 
           if (date.HasValue)
        {
            var target = date.Value.Date;
            q = q.Where(d => !_context.Appointments.Any(a =>
                a.DoctorId == d.DoctorId &&
                a.AppointmentDate.Date == target));
        }

            var result = q
                .Include(d => d.Specialization)
                .Select(d => new DoctorListItemDto
                {
                    DoctorId = d.DoctorId,
                    Name = d.Name,
                    City = d.City,
                    SpecializationId = d.SpecializationId,
                    SpecializationName = d.Specialization!.SpecializationName,
                    Rating = d.Rating
                })
                .OrderBy(d => d.Name)
                .ToList();

            return Ok(result);
        }
        // GET: api/Doctors/{id}/slots?date=2025-09-10
        [AllowAnonymous]
        [HttpGet("{id}/slots")]
        public IActionResult GetSlots(int id, [FromQuery] DateTime date)
        {
            // build standard slots (09:00 - 17:00, every 30 mins)
            var slots = new List<string>();
            var start = new TimeSpan(9, 0, 0);
            var end = new TimeSpan(17, 0, 0);

            for (var t = start; t < end; t = t.Add(TimeSpan.FromMinutes(30)))
            {
                var a = DateTime.Today.Add(t).ToString("hh:mm tt");
                var b = DateTime.Today.Add(t.Add(TimeSpan.FromMinutes(30))).ToString("hh:mm tt");
                slots.Add($"{a} - {b}");
            }

            var booked = _context.Appointments
                .Where(a => a.DoctorId == id && a.AppointmentDate.Date == date.Date)
                .Select(a => a.TimeSlot)
                .ToList();

            var list = slots.Select(s => new TimeSlotDto { Slot = s, IsAvailable = !booked.Contains(s) }).ToList();
            return Ok(list);
        }



    }
}
