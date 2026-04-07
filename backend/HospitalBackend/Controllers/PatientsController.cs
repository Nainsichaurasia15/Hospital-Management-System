using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HospitalBackend.Data;
using HospitalBackend.DTOs;
using HospitalBackend.Models;

namespace HospitalBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly HospitalDbContext _context;

        public PatientsController(HospitalDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<ActionResult<PatientResponseDto>> RegisterPatient(RegisterPatientDto patientDto)
        {
            // Check if email already exists
            var existingEmail = await _context.Patients
                .AnyAsync(p => p.Email == patientDto.Email);
            if (existingEmail)
            {
                return BadRequest("Email already registered");
            }

            // Check if phone already exists
            var existingPhone = await _context.Patients
                .AnyAsync(p => p.Phone == patientDto.Phone);
            if (existingPhone)
            {
                return BadRequest("Phone number already registered");
            }

            var patient = new Patient
            {
                Name = patientDto.Name,
                Email = patientDto.Email,
                Phone = patientDto.Phone,
                CreatedAt = DateTime.UtcNow
            };

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();

            var response = new PatientResponseDto
            {
                Id = patient.Id,
                Name = patient.Name,
                Email = patient.Email,
                Phone = patient.Phone,
                CreatedAt = patient.CreatedAt
            };

            return CreatedAtAction(nameof(GetPatientByPhone), new { phone = patient.Phone }, response);
        }

        [HttpGet("by-phone/{phone}")]
        public async Task<ActionResult<PatientResponseDto>> GetPatientByPhone(string phone)
        {
            var patient = await _context.Patients
                .Where(p => p.Phone == phone)
                .Select(p => new PatientResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Email = p.Email,
                    Phone = p.Phone,
                    CreatedAt = p.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (patient == null)
            {
                return NotFound("Patient not found");
            }

            return Ok(patient);
        }

        [HttpGet("by-email/{email}")]
        public async Task<ActionResult<PatientResponseDto>> GetPatientByEmail(string email)
        {
            var patient = await _context.Patients
                .Where(p => p.Email == email)
                .Select(p => new PatientResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Email = p.Email,
                    Phone = p.Phone,
                    CreatedAt = p.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (patient == null)
            {
                return NotFound("Patient not found");
            }

            return Ok(patient);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PatientResponseDto>> GetPatient(int id)
        {
            var patient = await _context.Patients
                .Where(p => p.Id == id)
                .Select(p => new PatientResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Email = p.Email,
                    Phone = p.Phone,
                    CreatedAt = p.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (patient == null)
            {
                return NotFound("Patient not found");
            }

            return Ok(patient);
        }
    }
}
