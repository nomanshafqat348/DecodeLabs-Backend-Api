using System.ComponentModel.DataAnnotations;

namespace DecodeLabs_BackendAPI.Models
{
    public class User
    {
        public int Id {  get; set; }

        [Required(ErrorMessage ="Name is Required")]
        public string Name { get; set; }

        [Required(ErrorMessage ="Email is Required")]
        [EmailAddress(ErrorMessage ="Invalid Email Address")]
        public string Email {  get; set; }
    }
}
