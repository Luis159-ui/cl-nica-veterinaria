using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PetCareService.Web.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class LoginModel : PageModel
{
 private readonly SignInManager<IdentityUser> _signInManager;

 public LoginModel(SignInManager<IdentityUser> signInManager)
 {
 _signInManager = signInManager;
 }

 [BindProperty]
 public InputModel Input { get; set; } = new();
 public string? ReturnUrl { get; set; }

 public class InputModel
 {
 [Required, EmailAddress]
 public string Email { get; set; } = string.Empty;
 [Required, DataType(DataType.Password)]
 public string Password { get; set; } = string.Empty;
 [Display(Name = "Recordarme")]
 public bool RememberMe { get; set; }
 }

 public void OnGet(string? returnUrl = null)
 {
 // Si no hay ReturnUrl, llevar al Panel tras login
 ReturnUrl = returnUrl ?? Url.Page("/Dashboard/Index");
 }

 public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
 {
 if (!ModelState.IsValid)
 return Page();
 var result = await _signInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: false);
 if (result.Succeeded)
 {
 var fallback = Url.Page("/Dashboard/Index") ?? "/Dashboard";
 return LocalRedirect(returnUrl ?? fallback);
 }
 ModelState.AddModelError(string.Empty, "Intento de inicio de sesión inválido.");
 return Page();
 }
}
