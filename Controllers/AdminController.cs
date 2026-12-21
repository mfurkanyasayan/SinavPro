using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SinavPro.Hubs;
using SinavPro.Models;
using SinavPro.Repositories;
using SinavPro.Services;
using SinavPro.ViewModels;

namespace SinavPro.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class AdminController : Controller
    {
        private readonly ExamRepository _examRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly ExamAttemptRepository _attemptRepository;
        private readonly AdminNotifier _notifier;
        private readonly IMapper _mapper;

        public AdminController(ExamRepository examRepository, CategoryRepository categoryRepository,
            ExamAttemptRepository attemptRepository, AdminNotifier notifier, IMapper mapper)
        {
            _examRepository = examRepository;
            _categoryRepository = categoryRepository;
            _attemptRepository = attemptRepository;
            _notifier = notifier;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var exams = await _examRepository.GetAllWithDetailsAsync();
            var categories = (await _categoryRepository.GetAllAsync()).Where(c => c.IsActive).OrderBy(c => c.Name).ToList();
            var recent = await _examRepository.GetRecentAsync(6);
            var recentAttempts = await _attemptRepository.GetRecentAsync(8);
            var stats = await _notifier.GetStatsAsync();

            var model = new DashboardViewModel
            {
                TotalCategories = categories.Count,
                TotalExams = exams.Count,
                TotalQuestions = exams.Sum(e => e.Questions.Count),
                TotalUsers = stats.TotalUsers,
                TotalAttempts = stats.TotalAttempts,
                PassedAttempts = stats.PassedAttempts,
                OnlineUsers = GeneralHub.OnlineUserCount,
                PublishedExams = exams.Count(e => e.IsPublished),
                DraftExams = exams.Count(e => !e.IsPublished),
                EasyExams = exams.Count(e => e.Difficulty == "Kolay"),
                MediumExams = exams.Count(e => e.Difficulty == "Orta"),
                HardExams = exams.Count(e => e.Difficulty == "Zor"),
                RecentExams = _mapper.Map<List<ExamModel>>(recent),
                RecentAttempts = _mapper.Map<List<AttemptHistoryModel>>(recentAttempts),
                CategoryStats = categories.Select(c => new CategoryStat
                {
                    Name = c.Name,
                    ColorCode = c.ColorCode,
                    IconClass = c.IconClass,
                    ExamCount = exams.Count(e => e.CategoryId == c.Id),
                    QuestionCount = exams.Where(e => e.CategoryId == c.Id).Sum(e => e.Questions.Count)
                }).ToList()
            };

            return View(model);
        }

        // ---------- Sınav Sonuçları (özet + tüm denemeler) ----------
        public async Task<IActionResult> Results(int? examId, string? status, string? q)
        {
            var all = await _attemptRepository.GetAllCompletedAsync();

            var examStats = all
                .Where(a => a.Exam != null)
                .GroupBy(a => a.ExamId)
                .Select(g => new ExamStatModel
                {
                    ExamId = g.Key,
                    Title = g.First().Exam!.Title,
                    CategoryName = g.First().Exam!.Category?.Name ?? string.Empty,
                    CategoryColor = g.First().Exam!.Category?.ColorCode ?? "#4e73df",
                    AttemptCount = g.Count(),
                    AverageScore = (int)Math.Round(g.Average(a => a.Score)),
                    PassRate = (int)Math.Round(g.Count(a => a.IsPassed) * 100.0 / g.Count())
                })
                .OrderByDescending(s => s.AttemptCount)
                .ToList();

            var filtered = all.AsEnumerable();
            if (examId.HasValue) filtered = filtered.Where(a => a.ExamId == examId.Value);
            if (status == "passed") filtered = filtered.Where(a => a.IsPassed);
            else if (status == "failed") filtered = filtered.Where(a => !a.IsPassed);
            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                const StringComparison cmp = StringComparison.CurrentCultureIgnoreCase;
                filtered = filtered.Where(a =>
                    (a.User != null && (a.User.FullName.Contains(term, cmp) || (a.User.UserName ?? "").Contains(term, cmp))) ||
                    (a.Exam != null && a.Exam.Title.Contains(term, cmp)));
            }

            var model = new AdminResultsModel
            {
                TotalAttempts = all.Count,
                PassedAttempts = all.Count(a => a.IsPassed),
                FailedAttempts = all.Count(a => !a.IsPassed),
                PassRate = all.Count == 0 ? 0 : (int)Math.Round(all.Count(a => a.IsPassed) * 100.0 / all.Count),
                AverageScore = all.Count == 0 ? 0 : (int)Math.Round(all.Average(a => a.Score)),
                ExamStats = examStats,
                ExamOptions = examStats,
                Attempts = _mapper.Map<List<AttemptHistoryModel>>(filtered.ToList()),
                ExamId = examId,
                Status = status,
                Search = q
            };
            return View(model);
        }
    }
}
