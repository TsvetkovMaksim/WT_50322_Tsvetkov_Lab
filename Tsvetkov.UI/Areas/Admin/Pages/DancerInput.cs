using System.ComponentModel.DataAnnotations;
using Tsvetkov.Domain.Entities;

namespace Tsvetkov.UI.Areas.Admin.Pages;

// В форме редактируются только эти поля; Id и URL изображения берутся на сервере.
public class DancerInput
{
    [Required(ErrorMessage = "Введите имя.")]
    [StringLength(100)]
    [Display(Name = "Имя")]
    public string Name { get; set; } = string.Empty;
    [Required(ErrorMessage = "Введите фамилию.")]
    [StringLength(100)]
    [Display(Name = "Фамилия")]
    public string Surname { get; set; } = string.Empty;
    [Range(1, 300, ErrorMessage = "Укажите рост от 1 до 300 см.")]
    [Display(Name = "Рост, см")]
    public int Height { get; set; }
    [Range(1, 120, ErrorMessage = "Укажите возраст от 1 до 120 лет.")]
    [Display(Name = "Возраст")]
    public int Age { get; set; }
    [Required(ErrorMessage = "Введите описание.")]
    [StringLength(2000)]
    [Display(Name = "Описание")]
    public string Description { get; set; } = string.Empty;
    [Range(1, int.MaxValue, ErrorMessage = "Выберите группу.")]
    [Display(Name = "Группа")]
    public int CategoryId { get; set; }

    public Dancer ToEntity(int id = 0, string? image = null) => new()
    { Id = id, Name = Name, Surname = Surname, Height = Height, Age = Age,
      Description = Description, CategoryId = CategoryId, Image = image };
    public static DancerInput FromEntity(Dancer value) => new()
    { Name = value.Name, Surname = value.Surname, Height = value.Height, Age = value.Age,
      Description = value.Description, CategoryId = value.CategoryId };
}
