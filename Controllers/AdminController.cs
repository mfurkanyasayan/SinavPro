using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SinavPro.Repositories;
using SinavPro.ViewModels;

namespace SinavPro.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ExamRepository _examRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly UserRepository _userRepository;
        private readonly IMapper _mapper;

        public AdminController(ExamRepository examRepository, CategoryRepository categoryRepository,
            UserRepository userRepository, IMapper mapper)
        {
            _examRepository = examRepository;
            _categoryRepository = categoryRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var exams = await _examRepository.GetAllWithDetailsAsync();
            var categories = (await _categoryRepository.GetAllAsync()).Where(c => c.IsActive).OrderBy(c => c.Name).ToList();
            var recent = await _examRepository.GetRecentAsync(6);

            var model = new DashboardViewModel
            {
                TotalCategories = categories.Count,
                TotalExams = exams.Count,
                TotalQuestions = exams.Sum(e => e.Questions.Count),
                TotalUsers = await _userRepository.Where(u => u.IsActive).CountAsync(),
                PublishedExams = exams.Count(e => e.IsPublished),
                DraftExams = exams.Count(e => !e.IsPublished),
                EasyExams = exams.Count(e => e.Difficulty == "Kolay"),
                MediumExams = exams.Count(e => e.Difficulty == "Orta"),
                HardExams = exams.Count(e => e.Difficulty == "Zor"),
                RecentExams = _mapper.Map<List<ExamModel>>(recent),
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
    }
}
