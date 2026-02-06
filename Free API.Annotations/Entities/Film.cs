namespace Free_API.Annotations.Entities
{
    public class Film
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Year { get; set; }
        public string? Description { get; set; }
        public DateTime AddDT { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
