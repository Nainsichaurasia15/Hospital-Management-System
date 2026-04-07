using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HospitalBackend.Data;
using HospitalBackend.DTOs;
using HospitalBackend.Models;

namespace HospitalBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorsController : ControllerBase
    {
        private readonly HospitalDbContext _context;

        public DoctorsController(HospitalDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<DoctorResponseDto>> AddDoctor(CreateDoctorDto doctorDto)
        {
            var doctor = new Doctor
            {
                Name = doctorDto.Name,
                Specialization = doctorDto.Specialization,
                AvailableDays = doctorDto.AvailableDays,
                StartTime = doctorDto.StartTime,
                EndTime = doctorDto.EndTime
            };

            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();

            var response = new DoctorResponseDto
            {
                Id = doctor.Id,
                Name = doctor.Name,
                Specialization = doctor.Specialization,
                AvailableDays = doctor.AvailableDays,
                StartTime = doctor.StartTime.ToString(@"hh\:mm"),
                EndTime = doctor.EndTime.ToString(@"hh\:mm")
            };

            return CreatedAtAction(nameof(GetDoctor), new { id = doctor.Id }, response);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DoctorResponseDto>>> GetAllDoctors()
        {
            var doctors = await _context.Doctors
                .Select(d => new DoctorResponseDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Specialization = d.Specialization,
                    AvailableDays = d.AvailableDays,
                    StartTime = d.StartTime.ToString(@"hh\:mm"),
                    EndTime = d.EndTime.ToString(@"hh\:mm")
                })
                .ToListAsync();

            return Ok(doctors);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DoctorResponseDto>> GetDoctor(int id)
        {
            var doctor = await _context.Doctors
                .Where(d => d.Id == id)
                .Select(d => new DoctorResponseDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Specialization = d.Specialization,
                    AvailableDays = d.AvailableDays,
                    StartTime = d.StartTime.ToString(@"hh\:mm"),
                    EndTime = d.EndTime.ToString(@"hh\:mm")
                })
                .FirstOrDefaultAsync();

            if (doctor == null)
            {
                return NotFound("Doctor not found");
            }

            return Ok(doctor);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<DoctorResponseDto>> UpdateDoctor(int id, UpdateDoctorDto doctorDto)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null)
            {
                return NotFound("Doctor not found");
            }

            doctor.Name = doctorDto.Name;
            doctor.Specialization = doctorDto.Specialization;
            doctor.AvailableDays = doctorDto.AvailableDays;
            doctor.StartTime = doctorDto.StartTime;
            doctor.EndTime = doctorDto.EndTime;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DoctorExists(id))
                {
                    return NotFound("Doctor not found");
                }
                else
                {
                    throw;
                }
            }

            var response = new DoctorResponseDto
            {
                Id = doctor.Id,
                Name = doctor.Name,
                Specialization = doctor.Specialization,
                AvailableDays = doctor.AvailableDays,
                StartTime = doctor.StartTime.ToString(@"hh\:mm"),
                EndTime = doctor.EndTime.ToString(@"hh\:mm")
            };

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDoctor(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null)
            {
                return NotFound("Doctor not found");
            }

            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool DoctorExists(int id)
        {
            return _context.Doctors.Any(e => e.Id == id);
        }
    }
}
