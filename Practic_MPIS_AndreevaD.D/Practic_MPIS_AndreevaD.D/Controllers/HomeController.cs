using System.Security.Claims;
using HeatTransferCalculation.Models;
using HeatTransferCalculation.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practic_MPIS_AndreevaD.D_.Data;
using Practic_MPIS_AndreevaD.D_.Models;

namespace Practic_MPIS_AndreevaD.D_.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly TeploobmenContext _context;
        private readonly HeatTransferCalculator _calculator = new HeatTransferCalculator();

        public HomeController(ILogger<HomeController> logger, TeploobmenContext context)
        {
            _logger = logger;
            _context = context;
        }

        [HttpGet]
        public IActionResult Index(int? id)
        {
            if (id.HasValue)
            {
                var variant = _context.InputDatas.FirstOrDefault(x => x.Id == id.Value);
                if (variant != null)
                {
                    var model = new IndexViewModel
                    {
                        Input = new InputModel
                        {
                            H0 = variant.H0,
                            Dapparatus = variant.Dapparatus,
                            tMaterial = variant.tMaterial,
                            tGas = variant.tGas,
                            wGas = variant.wGas,
                            Cgas = variant.Cgas,
                            Gmaterial = variant.Gmaterial,
                            Cmaterial = variant.Cmaterial,
                            alphaV = variant.alphaV,
                            Step = variant.Step
                        }
                    };

                    try
                    {
                        // Сразу выполняем расчёт по загруженным данным
                        model.Result = _calculator.Calculate(model.Input);
                        _logger.LogInformation("Загружен вариант Id = {Id} и выполнен расчёт.", id.Value);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Ошибка расчёта для сохранённого варианта Id = {Id}.", id.Value);
                        ModelState.AddModelError("", ex.Message);
                    }

                    return View(model);
                }
            }

            _logger.LogInformation("Открыта страница расчёта теплообмена (GET).");
            return View(new IndexViewModel());
        }

        public IActionResult List()
        {

            int? userId = null;

            if (this.User.Identity.IsAuthenticated)
            {
                userId = int.Parse(this.User.FindFirst("UserId").Value);
            }

            var model =  _context.InputDatas
                .Where(x => x.UserId == null || x.UserId == userId)
                .ToList();
            return View(model);
        }

        public IActionResult Remove(int id)
        {
            //var variant = _context.InputDatas.FirstOrDefault(x => x.Id == id);

            //if (variant != null)
            //{
            //    _context.InputDatas.Remove(variant);
            //    _context.SaveChanges();
            //}
            _context.InputDatas
                .Where(x => x.Id == id)
                .ExecuteDelete();
            return RedirectToAction(nameof(List));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(IndexViewModel model)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Форма расчёта отправлена с ошибками валидации.");
                return View(model);
            }

            try
            {
                model.Result = _calculator.Calculate(model.Input);
                _logger.LogInformation("Расчёт теплообмена успешно выполнен.");

                // Сохранение исходных данных варианта в БД
                var input = model.Input;
                

                int? userId = null;

                if (this.User.Identity.IsAuthenticated)
                {
                    userId = int.Parse(this.User.FindFirst("UserId").Value);
                }
                             

                var record = new InputData
                {
                    UserId = userId,
                    H0 = input.H0 ?? 0,
                    Dapparatus = input.Dapparatus ?? 0,
                    tMaterial = input.tMaterial ?? 0,
                    tGas = input.tGas ?? 0,
                    wGas = input.wGas ?? 0,
                    Cgas = input.Cgas ?? 0,
                    Gmaterial = input.Gmaterial ?? 0,
                    Cmaterial = input.Cmaterial ?? 0,
                    alphaV = input.alphaV ?? 0,
                    Step = input.Step ?? 0,
                    CreatedAt = DateTime.Now,
                };

                _context.InputDatas.Add(record);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Вариант расчёта сохранён в БД. Id = {Id}", record.Id);
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Не удалось сохранить вариант расчёта в базу данных.");
                // Результат расчёта всё равно покажем пользователю
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при выполнении расчёта теплообмена.");
                ModelState.AddModelError("", ex.Message);
            }

            return View(model);
        }
    }
}