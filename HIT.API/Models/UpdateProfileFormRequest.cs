using HIT.API.Models;


namespace HIT.API.Models
{
    public class UpdateProfileFormRequest
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;

        public IFormFile? Image { get; set; }
    }
}
