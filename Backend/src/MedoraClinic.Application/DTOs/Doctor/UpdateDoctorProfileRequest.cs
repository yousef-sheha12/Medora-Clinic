namespace MedoraClinic.Application.DTOs.Doctor
{
    public class UpdateDoctorProfileRequest
    {
        public int SpecialityId {  get; set; }
        public decimal Price { get; set; }
        public string Bio {  get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
    }
}
