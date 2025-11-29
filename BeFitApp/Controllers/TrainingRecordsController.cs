using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using BeFitApp.Data;
using BeFitApp.Models;
using BeFitApp.Models.DTOs;

namespace BeFitApp.Controllers 
{
    [Authorize]
    public class TrainingRecordsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public TrainingRecordsController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private string GetCurrentUserId()
        {
            return _userManager.GetUserId(User)!;
        }

        // GET: TrainingRecords
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();

            var applicationDbContext = _context.TrainingRecords
                .Include(t => t.ExerciseType)
                .Include(t => t.TrainingSession)
                .Where(r => r.AppUserId == userId);

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: TrainingRecords/Details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var userId = GetCurrentUserId();
            var trainingRecord = await _context.TrainingRecords
                .Include(t => t.ExerciseType)
                .Include(t => t.TrainingSession)
                // Zabezpieczenie
                .FirstOrDefaultAsync(m => m.Id == id && m.AppUserId == userId);

            if (trainingRecord == null) return NotFound();

            return View(trainingRecord);
        }

        // GET: TrainingRecords/Create
        public IActionResult Create()
        {
            var userId = GetCurrentUserId();

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name");
            ViewData["TrainingSessionId"] = new SelectList(
                _context.TrainingSessions
                    .Where(s => s.AppUserId == userId)
                    .OrderByDescending(s => s.StartTime),
                "Id", "StartTime");

            return View();
        }

        // POST: TrainingRecords/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TrainingRecordDto recordDto)
        {
            if (ModelState.IsValid)
            {
                var trainingRecord = new TrainingRecord
                {
                    Weight = recordDto.Weight,
                    Sets = recordDto.Sets,
                    Reps = recordDto.Reps,
                    ExerciseTypeId = recordDto.ExerciseTypeId,
                    TrainingSessionId = recordDto.TrainingSessionId,
                    AppUserId = GetCurrentUserId() 
                };

                _context.Add(trainingRecord);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            var userId = GetCurrentUserId();
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", recordDto.ExerciseTypeId);
            ViewData["TrainingSessionId"] = new SelectList(
                _context.TrainingSessions
                    .Where(s => s.AppUserId == userId)
                    .OrderByDescending(s => s.StartTime),
                "Id", "StartTime", recordDto.TrainingSessionId);

            return View(recordDto);
        }

        // GET: TrainingRecords/Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userId = GetCurrentUserId();
            // Zabezpieczenie pobierania
            var trainingRecord = await _context.TrainingRecords.FirstOrDefaultAsync(r => r.Id == id && r.AppUserId == userId);

            if (trainingRecord == null) return NotFound();

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", trainingRecord.ExerciseTypeId);
            ViewData["TrainingSessionId"] = new SelectList(
                _context.TrainingSessions
                    .Where(s => s.AppUserId == userId)
                    .OrderByDescending(s => s.StartTime),
                "Id", "StartTime", trainingRecord.TrainingSessionId);

            return View(trainingRecord);
        }

        // POST: TrainingRecords/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Weight,Sets,Reps,ExerciseTypeId,TrainingSessionId")] TrainingRecord trainingRecord)
        {
            if (id != trainingRecord.Id) return NotFound();

            var userId = GetCurrentUserId();
            var existingRecord = await _context.TrainingRecords.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);

            if (existingRecord == null || existingRecord.AppUserId != userId)
            {
                return NotFound();
            }

            trainingRecord.AppUserId = userId; 

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(trainingRecord);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.TrainingRecords.Any(e => e.Id == id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", trainingRecord.ExerciseTypeId);
            ViewData["TrainingSessionId"] = new SelectList(
                _context.TrainingSessions
                    .Where(s => s.AppUserId == userId)
                    .OrderByDescending(s => s.StartTime),
                "Id", "StartTime", trainingRecord.TrainingSessionId);

            return View(trainingRecord);
        }

        // GET: TrainingRecords/Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var userId = GetCurrentUserId();
            var trainingRecord = await _context.TrainingRecords
                .Include(t => t.ExerciseType)
                .Include(t => t.TrainingSession)
                // Zabezpieczenie
                .FirstOrDefaultAsync(m => m.Id == id && m.AppUserId == userId);

            if (trainingRecord == null) return NotFound();

            return View(trainingRecord);
        }

        // POST: TrainingRecords/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = GetCurrentUserId();
            var trainingRecord = await _context.TrainingRecords.FirstOrDefaultAsync(r => r.Id == id && r.AppUserId == userId);

            if (trainingRecord != null)
            {
                _context.TrainingRecords.Remove(trainingRecord);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
} 