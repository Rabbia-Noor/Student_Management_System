namespace StudentDatabase.DTOs
{
    public class StudentUpdateDto
    {
        public int Id { get; set; }

        public string? Name { get; set; }
        public string? FatherName { get; set; }
        public string? Gender { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
    }
}
