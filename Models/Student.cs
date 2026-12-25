using System.ComponentModel.DataAnnotations;

namespace NetCoreAPI_Test.Models;

public class Student
{
    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ.")]
    [Display(Name = "Địa chỉ")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên trường đại học.")]
    [Display(Name = "Trường đại học")]
    public string University { get; set; } = string.Empty;
}
