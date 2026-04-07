using System.ComponentModel.DataAnnotations;
using HospitalBackend.Models;

namespace HospitalBackend.DTOs
{
    public class BookAppointmentDto
    {
        [Required(ErrorMessage = "Patient ID is required")]
        public int PatientId { get; set; }

        [Required(ErrorMessage = "Doctor ID is required")]
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "Appointment date is required")]
        public DateTime AppointmentDate { get; set; }

        [Required(ErrorMessage = "Time slot is required")]
        [StringLength(10, ErrorMessage = "Time slot cannot exceed 10 characters")]
        public string TimeSlot { get; set; } = string.Empty;
    }

    public class UpdateAppointmentStatusDto
    {
        [Required(ErrorMessage = "Status is required")]
        public AppointmentStatus Status { get; set; }
    }

    public class AppointmentResponseDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }
        public string TimeSlot { get; set; } = string.Empty;
        public AppointmentStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
