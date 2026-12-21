using HeatTransferCalculation.Services;
using Microsoft.AspNetCore.Mvc;
using Practic_MPIS_AndreevaD.D_.Models;

namespace Practic_MPIS_AndreevaD.D_.Controllers
{
    public class HomeController : Controller
    {
        private readonly HeatTransferCalculator _calculator = new HeatTransferCalculator();

        [HttpGet]
        public IActionResult Index()
        {
            // ѕуста€ модель Ч пол€ ввода не предзаполнены
            return View(new IndexViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(IndexViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                model.Result = _calculator.Calculate(model.Input);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            return View(model);
        }
    }
}