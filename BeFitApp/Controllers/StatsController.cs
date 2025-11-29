using BeFitApp.Data;
using BeFitApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace BeFitApp.Controllers
{
    [Authorize]
    public class StatsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public StatsController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        private string GetCurrentUserId()
        {
            return _userManager.GetUserId(User)!;
        }

        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            var fourWeeksAgo = DateTime.Now.AddDays(-28);

            var stats = await _context.TrainingRecords
                .Include(r => r.TrainingSession)
                .Include(r => r.ExerciseType)
                // ZABEZPIECZENIE: (userId)
                .Where(r => r.AppUserId == userId &&
                            r.TrainingSession != null &&
                            r.TrainingSession.StartTime >= fourWeeksAgo)
                .GroupBy(r => r.ExerciseType!.Name)
                .Select(g => new ExerciseStatsViewModel
                {
                    ExerciseName = g.Key,
                    ExecutionCount = g.Count(),
                    TotalReps = g.Sum(r => (long)r.Sets * r.Reps),
                    AverageWeight = (decimal)Math.Round(g.Average(r => (double)r.Weight), 2),
                    MaxWeight = (decimal)g.Max(r => r.Weight)
                })
                .OrderByDescending(s => s.ExecutionCount)
                .ToListAsync();

            return View(stats);
        }
    }
}