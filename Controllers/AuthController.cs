
using LeaveManagement.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagement.Controllers
{
    public class AuthController : Controller
    {
        private readonly FirebaseAuthService _auth;
        private readonly FirestoreService _fire;

        public AuthController(FirebaseAuthService auth, FirestoreService fire)
        {
            _auth = auth;
            _fire = fire;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password, string role)
        {
            if(string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
            {
                ViewBag.Error = "All fields are required";
                return View();
            }

            var authResp = await _auth.SignInAsync(email, password);
            if (authResp == null)
            {
                ViewBag.Error = "Invalid credentials or Firebase sign-in failed.";
                return View();
            }

            var userDoc = await _fire.GetUserAsync(role, authResp.localId);
            if (userDoc == null)
            {
                ViewBag.Error = "User not found under the selected role in Firestore.";
                return View();
            }

            Response.Cookies.Append("uid", authResp.localId);
            Response.Cookies.Append("role", role);
            var name = userDoc.ContainsField("firstName") ? userDoc.GetValue<string>("firstName") : authResp.email;
            Response.Cookies.Append("name", name);

            return RedirectToAction("index", "Dashboard");
        }

        [HttpGet]
        public IActionResult ForgotPassword() => View();

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                ViewBag.Error = "Email is required";
                return View();
            }

            try
            {
                var success = await _auth.SendPasswordResetEmailAsync(email);
                if (success)
                {
                    ViewBag.Success = "Password reset email sent! Check your inbox.";
                }
                else
                {
                    ViewBag.Error = "Failed to send password reset email. Please check your email address.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred while processing your request.";
            }

            return View();
        }

        public IActionResult Logout()
        {

            Response.Cookies.Delete("uid");
            Response.Cookies.Delete("role");
            Response.Cookies.Delete("name");
            return RedirectToAction("Login");
        }
    }
}
