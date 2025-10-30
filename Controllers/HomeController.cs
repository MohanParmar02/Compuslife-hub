using CampusLifeHub.Models;
using CampusLifeHub.Models.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace CampusLifeHub.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        ViewBag.CollegeName = "Excellence Institute of Technology";
        ViewBag.Established = 1995;
        ViewBag.Location = "Surat, Gujarat";
        
        var hour = DateTime.Now.Hour;
        string greeting;
        string imageUrl;
        
        if (hour >= 5 && hour < 12)
        {
            greeting = "Good Morning! Start your day with knowledge 🌅";
            imageUrl = "https://images.unsplash.com/photo-1506905925346-21bda4d32df4?w=800";
        }
        else if (hour >= 12 && hour < 17)
        {
            greeting = "Good Afternoon! Keep learning 🌞";
            imageUrl = "https://images.unsplash.com/photo-1534237710431-e2fc698436d0?w=800";
        }
        else
        {
            greeting = "Good Evening! Time to review your day 🌆";
            imageUrl = "https://images.unsplash.com/photo-1495954380655-77a23bf7e481?w=800";
        }
        
        ViewBag.Greeting = greeting;
        ViewBag.ImageUrl = imageUrl;
        ViewBag.CurrentTime = DateTime.Now.ToString("hh:mm tt");
        
        return View("MyView");
    }
    
    public IActionResult Welcome()
    {
        var courses = new List<dynamic>
        {
            new { Id = 1, Name = "Computer Engineering", Duration = "4 Years", Seats = 120 },
            new { Id = 2, Name = "Information Technology", Duration = "4 Years", Seats = 60 },
            new { Id = 3, Name = "Mechanical Engineering", Duration = "4 Years", Seats = 90 },
            new { Id = 4, Name = "Civil Engineering", Duration = "4 Years", Seats = 60 },
            new { Id = 5, Name = "Electrical Engineering", Duration = "4 Years", Seats = 60 },
            new { Id = 6, Name = "Electronics & Communication", Duration = "4 Years", Seats = 60 },
            new { Id = 7, Name = "Chemical Engineering", Duration = "4 Years", Seats = 30 },
            new { Id = 8, Name = "Biotechnology", Duration = "4 Years", Seats = 30 },
            new { Id = 9, Name = "Automobile Engineering", Duration = "4 Years", Seats = 30 },
            new { Id = 10, Name = "Artificial Intelligence & ML", Duration = "4 Years", Seats = 60 }
        };
        
        ViewBag.Courses = courses;
        return View();
    }
    
    public async Task<IActionResult> GetCollegeNews()
    {
        var news = await DownloadCollegeNewsAsync();
        ViewBag.News = news;
        return View("MyView");
    }
    
    private async Task<string> DownloadCollegeNewsAsync()
    {
        await Task.Delay(1000);
        return "📰 Latest: Annual Tech Fest scheduled for next month! New AI Lab inaugurated. Placement drive starts soon.";
    }
    
    public IActionResult SetCookie(string studentName)
    {
        Response.Cookies.Append("StudentName", studentName, new CookieOptions
        {
            Expires = DateTimeOffset.Now.AddDays(7)
        });
        return RedirectToAction("Index");
    }
    
    public IActionResult GetCookie()
    {
        var studentName = Request.Cookies["StudentName"];
        ViewBag.CookieData = studentName ?? "No cookie found";
        return View("MyView");
    }
    
    public IActionResult SetSession(int studentId)
    {
        HttpContext.Session.SetInt32("StudentId", studentId);
        HttpContext.Session.SetString("Department", "Computer Engineering");
        return RedirectToAction("Index");
    }
    
    public IActionResult GetSession()
    {
        var studentId = HttpContext.Session.GetInt32("StudentId");
        var department = HttpContext.Session.GetString("Department");
        ViewBag.SessionData = $"Student ID: {studentId}, Department: {department}";
        return View("MyView");
    }
    
    public IActionResult FilterByDepartment(string dept, int semester)
    {
        ViewBag.FilterData = $"Filtering: {dept} - Semester {semester}";
        return View("MyView");
    }
    
    [HttpPost]
    public IActionResult SubmitStudent(Student student, string hiddenToken)
    {
        var fullName = student.GetFullName();
        ViewBag.SubmitResult = $"Student Registered: {fullName}, Token: {hiddenToken}";
        return View("MyView");
    }
}