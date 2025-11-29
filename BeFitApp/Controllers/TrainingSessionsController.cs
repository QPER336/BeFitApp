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
    public class TrainingSessionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public TrainingSessionsController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private string GetCurrentUserId()
        {
            return _userManager.GetUserId(User)!;
        }

        // GET: TrainingSessions
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            var mySessions = await _context.TrainingSessions
                .Where(s => s.AppUserId == userId)
                .OrderByDescending(s => s.StartTime)
                .ToListAsync();

            return View(mySessions);
        }

        // GET: TrainingSessions/Details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var userId = GetCurrentUserId();

            var trainingSession = await _context.TrainingSessions
                .Include(s => s.TrainingRecords!) 
                .ThenInclude(r => r.ExerciseType)
                // ZABEZPIECZENIE
                .FirstOrDefaultAsync(m => m.Id == id && m.AppUserId == userId);

            if (trainingSession == null) return NotFound();

            return View(trainingSession);
        }

        // GET: TrainingSessions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TrainingSessions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TrainingSessionDto sessionDto)
        {
            if (ModelState.IsValid)
            {
                var trainingSession = new TrainingSession
                {
                    StartTime = sessionDto.StartTime,
                    Description = sessionDto.Description,
                    AppUserId = GetCurrentUserId()
                };

                _context.Add(trainingSession);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(sessionDto);
        }

        // GET: TrainingSessions/Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userId = GetCurrentUserId();
            var trainingSession = await _context.TrainingSessions
                .FirstOrDefaultAsync(s => s.Id == id && s.AppUserId == userId);

            if (trainingSession == null) return NotFound();

            return View(trainingSession);
        }

        // POST: TrainingSessions/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StartTime,Description")] TrainingSession trainingSession)
        {
            if (id != trainingSession.Id) return NotFound();

            var userId = GetCurrentUserId();
            var existingSession = await _context.TrainingSessions
                .FirstOrDefaultAsync(s => s.Id == id && s.AppUserId == userId);

            if (existingSession == null) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    existingSession.StartTime = trainingSession.StartTime;
                    existingSession.Description = trainingSession.Description;

                    _context.Update(existingSession);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.TrainingSessions.Any(e => e.Id == id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(trainingSession);
        }

        // GET: TrainingSessions/Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var userId = GetCurrentUserId();
            var trainingSession = await _context.TrainingSessions
                .FirstOrDefaultAsync(m => m.Id == id && m.AppUserId == userId);

            if (trainingSession == null) return NotFound();

            return View(trainingSession);
        }

        // POST: TrainingSessions/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = GetCurrentUserId();
            var trainingSession = await _context.TrainingSessions
                .FirstOrDefaultAsync(s => s.Id == id && s.AppUserId == userId);

            if (trainingSession != null)
            {
                _context.TrainingSessions.Remove(trainingSession);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}