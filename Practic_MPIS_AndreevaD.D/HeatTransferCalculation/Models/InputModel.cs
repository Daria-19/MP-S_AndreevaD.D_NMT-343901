using System.ComponentModel.DataAnnotations;

namespace HeatTransferCalculation.Models
{
    public class InputModel
    {
        [Required(ErrorMessage = "Введите высоту слоя H0")]
        [Range(0.0001, 1e9, ErrorMessage = "Высота слоя должна быть больше 0")]
        public double? H0 { get; set; }

        [Required(ErrorMessage = "Введите диаметр аппарата D")]
        [Range(0.0001, 1e9, ErrorMessage = "Диаметр аппарата должен быть больше 0")]
        public double? Dapparatus { get; set; }

        [Required(ErrorMessage = "Введите начальную температуру материала t'")]
        [Range(-273.15, 10000, ErrorMessage = "Некорректная начальная температура материала")]
        public double? tMaterial { get; set; }

        [Required(ErrorMessage = "Введите начальную температуру газа T'")]
        [Range(-273.15, 10000, ErrorMessage = "Некорректная начальная температура газа")]
        public double? tGas { get; set; }

        [Required(ErrorMessage = "Введите скорость газа w")]
        [Range(0.0001, 1e9, ErrorMessage = "Скорость газа должна быть больше 0")]
        public double? wGas { get; set; }

        [Required(ErrorMessage = "Введите теплоёмкость газа Cг")]
        [Range(0.0001, 1e9, ErrorMessage = "Теплоёмкость газа должна быть больше 0")]
        public double? Cgas { get; set; }

        [Required(ErrorMessage = "Введите расход материала G")]
        [Range(0.0001, 1e9, ErrorMessage = "Расход материала должен быть больше 0")]
        public double? Gmaterial { get; set; }

        [Required(ErrorMessage = "Введите теплоёмкость материала Cм")]
        [Range(0.0001, 1e9, ErrorMessage = "Теплоёмкость материала должна быть больше 0")]
        public double? Cmaterial { get; set; }

        [Required(ErrorMessage = "Введите объёмный коэффициент теплоотдачи αv")]
        [Range(0.0001, 1e9, ErrorMessage = "Коэффициент теплоотдачи должен быть больше 0")]
        public double? alphaV { get; set; }

        [Required(ErrorMessage = "Введите шаг расчёта по высоте")]
        [Range(0.0001, 1e9, ErrorMessage = "Шаг по высоте должен быть больше 0")]
        public double? Step { get; set; }
    }
}