using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JuliePro.Models;
using JuliePro.Services;
using JuliePro.ViewModels;

namespace JuliePro.Controllers
{
    public class RecordController : Controller
    {
        private readonly RecordService _service;
        private readonly IServiceBaseAsync<Trainer> _trainerService;

        public RecordController(RecordService service, IServiceBaseAsync<Trainer> trainerService)
        {
            _service = service;
            _trainerService = trainerService;
        }

        // GET: Record
        public async Task<IActionResult> Index()
        {
            return View(await _service.GetAllAsync());
        }

        // GET: Record/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var x = await _service.GetByIdAsync(id.Value);
            if (x == null)
            {
                return NotFound();
            }

            return View(x);
        }
        // GET: Record/TrainerIndex?trainerId=5
        public async Task<IActionResult> TrainerIndex(int trainerId)
        {
            var trainer = await _trainerService.GetByIdAsync(trainerId);
            if (trainer == null)
            {
                return NotFound();
            }

            // Nom complet affiché dans le titre de la vue
            ViewData["TrainerName"] = trainer.FullName;

            return View(await _service.GetAllByTrainerAsync(trainerId));
        }
        // GET: Record/Create
        public async Task<IActionResult> Create()
        {
            return View(await _service.GetViewModelAsync());
        }

        // POST: Record/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RecordViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                await _service.CreateAsync(viewModel.Record);
                return RedirectToAction(nameof(Index));
            }
            return View(await _service.GetViewModelAsync(viewModel.Record));
        }

        // GET: Record/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var x = await _service.GetByIdAsync(id.Value);
            if (x == null)
            {
                return NotFound();
            }

            return View(await _service.GetViewModelAsync(x));
        }

        // POST: Record/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RecordViewModel viewModel)
        {
            if (id != viewModel.Record.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _service.EditAsync(viewModel.Record);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _service.ExistsAsync(viewModel.Record.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(await _service.GetViewModelAsync(viewModel.Record));
        }

        // GET: Record/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var x = await _service.GetByIdAsync(id.Value);
            if (x == null)
            {
                return NotFound();
            }

            return View(x);
        }

        // POST: Record/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}