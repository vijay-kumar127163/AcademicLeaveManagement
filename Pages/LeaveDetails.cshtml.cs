using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace AcademicLeaveManagement.Pages;
public class LeaveDetailsModel : PageModel {
    public string? Name {get;set;} public string? Role {get;set;} public string? FromDate {get;set;} public string? ToDate {get;set;}
    public int TotalDays {get;set;} public string? LeaveReason {get;set;} public string? ReasonDetails {get;set;} public string? Status {get;set;}
    public IActionResult OnGet() {
        var s = HttpContext.Session; Name=s.GetString("LeaveName"); if(Name==null) return RedirectToPage("/Index");
        Role=s.GetString("LeaveRole"); FromDate=s.GetString("FromDate"); ToDate=s.GetString("ToDate"); TotalDays=s.GetInt32("TotalDays")??0;
        LeaveReason=s.GetString("LeaveReason"); ReasonDetails=s.GetString("ReasonDetails"); Status=s.GetString("LeaveStatus"); return Page();
    }
}