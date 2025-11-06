using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PetCareService.Web.Areas.Identity.Pages.Account;

[Authorize]
public class LogoutModel : PageModel
{
 private readonly SignInManager<IdentityUser> _signInManager;

 public LogoutModel(SignInManager<IdentityUser> signInManager)
 {
 _signInManager = signInManager;
 }

 public async Task<IActionResult> OnPost()
 {
 await _signInManager.SignOutAsync();
 return LocalRedirect(Url.Content("~/"));
 }
}
