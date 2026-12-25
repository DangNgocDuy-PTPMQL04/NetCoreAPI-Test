using Microsoft.AspNetCore.Mvc;
using NetCoreAPI_Test.Models;

namespace NetCoreAPI_Test.Controllers;

public class StudentController : Controller
{
    /// <summary>Hiển thị trang quản lý sinh viên.</summary>
    public IActionResult Index()
    {
        ViewBag.Title = "Danh sách sinh viên";
        ViewData["Introduction"] = "Thông tin sinh viên ASP.NET Core MVC";

        return View();
    }

    /// <summary>Hiển thị form nhập thông tin sinh viên.</summary>
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    /// <summary>Nhận và kiểm tra dữ liệu sinh viên được gửi từ form.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Student student)
    {
        if (!ModelState.IsValid)
        {
            return View(student);
        }

        ViewBag.ConfirmationMessage = "Thông tin sinh viên đã được gửi thành công.";
        ViewData["University"] = student.University;

        return View("Details", student);
    }
}
