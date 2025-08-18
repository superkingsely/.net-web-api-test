namespace MyFirstApi.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }= string.Empty; // Fix
        public string Email {get;set;}=string.Empty;
    }
}
