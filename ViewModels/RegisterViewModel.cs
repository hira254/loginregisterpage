using System.ComponentModel.DataAnnotations;

namespace IdentityWithEF.ViewModels
{
  public class RegisterViewModel
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Course { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
}

}
