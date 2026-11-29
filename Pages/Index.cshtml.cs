using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace AcademicLeaveManagement.Pages;
public class IndexModel : PageModel
{
    [BindProperty] public string? Role { get; set; }
    [BindProperty] public string? Name { get; set; }
    [BindProperty] public DateTime? FromDate { get; set; }
    [BindProperty] public DateTime? ToDate { get; set; }
    [BindProperty] public string? LeaveReason { get; set; }
    [BindProperty] public string? ReasonDetails { get; set; }
    [BindProperty] public bool RememberMe { get; set; }
    public string? ErrorMessage { get; set; }
    public void OnGet() { Name = Request.Cookies["UserName"]; Role = Request.Cookies["UserRole"]; RememberMe = Name != null; }
    public IActionResult OnPost()
    {
        if (Role is not ("Student" or "Faculty")) ErrorMessage = "Please select your role.";
        else if (string.IsNullOrWhiteSpace(Name)) ErrorMessage = "Please enter your name.";
        else if (!FromDate.HasValue) ErrorMessage = "Please select From Date.";
        else if (!ToDate.HasValue) ErrorMessage = "Please select To Date.";
        else if (ToDate < FromDate) ErrorMessage = "To Date cannot be before From Date.";
        else if (string.IsNullOrWhiteSpace(LeaveReason)) ErrorMessage = "Please select a leave reason.";
        else if (string.IsNullOrWhiteSpace(ReasonDetails)) ErrorMessage = "Please enter reason details.";
        if (ErrorMessage != null || !ModelState.IsValid) return Page();
        var s = HttpContext.Session;
        s.SetString("LeaveName", Name!.Trim()); s.SetString("LeaveRole", Role!);
        s.SetString("FromDate", FromDate!.Value.ToString("yyyy-MM-dd"));
        s.SetString("ToDate", ToDate!.Value.ToString("yyyy-MM-dd"));
        s.SetInt32("TotalDays", (ToDate.Value.Date - FromDate.Value.Date).Days + 1);
        s.SetString("LeaveReason", LeaveReason!); s.SetString("ReasonDetails", ReasonDetails!.Trim());
        s.SetString("LeaveStatus", "Waiting for Approval");
        if (RememberMe) {
            var options = new CookieOptions { Expires = DateTimeOffset.Now.AddDays(30), HttpOnly = true, IsEssential = true, SameSite = SameSiteMode.Lax };
            Response.Cookies.Append("UserName", Name.Trim(), options); Response.Cookies.Append("UserRole", Role!, options);
        } else { Response.Cookies.Delete("UserName"); Response.Cookies.Delete("UserRole"); }
        return RedirectToPage("/LeaveDetails");
    }
}