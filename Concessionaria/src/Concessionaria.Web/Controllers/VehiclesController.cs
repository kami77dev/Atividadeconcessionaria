using Microsoft.AspNetCore.Mvc;


namespace Concessionaria.Web.Controllers
{
    public class VehiclesController : Controller
    {
        private readonly IVehicleService _vehicleService;
        private readonly ConcessionariaDbContext _context;


        public VehiclesController(IVehicleService vehicleService, ConcessionariaDbContext context)
        {
            _vehicleService = vehicleService;
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            var list = await _vehicleService.GetAllAsync();
            return View(list);
        }


        public async Task<IActionResult> Details(int id)
        {
            var v = await _vehicleService.GetByIdAsync(id);
            if (v == null) return NotFound();
            return View(v);
        }


        public async Task<IActionResult> Create()
        {
            ViewBag.Brands = await _context.Brands.ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateVehicleViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Brands = await _context.Brands.ToListAsync();
                return View(vm);
            }
            var dto = await _vehicleService.CreateAsync(vm);
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Edit(int id)
        {
            var v = await _vehicleService.GetByIdAsync(id);
            if (v == null) return NotFound();
            ViewBag.Brands = await _context.Brands.ToListAsync();
            var vm = new CreateVehicleViewModel { Model = v.Model, Price = v.Price, Year = v.Year, BrandId = v.BrandId };
            return View(vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CreateVehicleViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Brands = await _context.Brands.ToListAsync();
                return View(vm);
            }
            var ok = await _vehicleService.UpdateAsync(id, vm);
            if (!ok) return NotFound();
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Delete(int id)
        {
            var v = await _vehicleService.GetByIdAsync(id);
            if (v == null) return NotFound();
            return View(v);
        }


        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ok = await _vehicleService.DeleteAsync(id);
            if (!ok) return NotFound();
            return RedirectToAction(nameof(Index));
        }
    }
}