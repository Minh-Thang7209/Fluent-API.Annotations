namespace Free_API.Annotations.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        
        List<Film> Films { get; set; } = null!;
    }
}
