using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SinavPro.Hubs;
using SinavPro.Models;
using SinavPro.Repositories;
using SinavPro.ViewModels;

namespace SinavPro.Services
{
    /// <summary>Olayları YALNIZCA "Admins" SignalR grubuna gönderir (Clients.Group("Admins")).</summary>
    public class AdminNotifier
    {
        private readonly IHubContext<GeneralHub> _hub;
        private readonly UserManager<AppUser> _userManager;
        private readonly ExamRepository _exams;
        private readonly QuestionRepository _questions;
        private readonly CategoryRepository _categories;
        private readonly ExamAttemptRepository _attempts;
        private readonly ILogger<AdminNotifier> _logger;

        public AdminNotifier(IHubContext<GeneralHub> hub, UserManager<AppUser> userManager, ExamRepository exams,
            QuestionRepository questions, CategoryRepository categories, ExamAttemptRepository attempts,
            ILogger<AdminNotifier> logger)
        {
            _hub = hub;
            _userManager = userManager;
            _exams = exams;
            _questions = questions;
            _categories = categories;
            _attempts = attempts;
            _logger = logger;
        }

        public async Task<StatsModel> GetStatsAsync()
        {
            var totalExams = await _exams.Where(e => true).CountAsync();
            var published = await _exams.Where(e => e.IsPublished).CountAsync();
            var completed = await _attempts.CountCompletedAsync();
            var passed = await _attempts.CountPassedAsync();

            return new StatsModel
            {
                TotalUsers = await _userManager.Users.CountAsync(),
                TotalExams = totalExams,
                PublishedExams = published,
                DraftExams = totalExams - published,
                TotalQuestions = await _questions.Where(q => true).CountAsync(),
                TotalCategories = await _categories.Where(c => c.IsActive).CountAsync(),
                TotalAttempts = completed,
                PassedAttempts = passed,
                PassRate = completed == 0 ? 0 : (int)Math.Round(passed * 100.0 / completed)
            };
        }

        public Task UserRegisteredAsync(AppUser user) =>
            SendAsync(GeneralHub.UserRegisteredEvent, "register", "Yeni kayıt",
                $"{user.FullName} (@{user.UserName}) aramıza katıldı.", "fa-solid fa-user-plus", "#10b981");

        public Task ExamCompletedAsync(ExamAttempt attempt, string fullName, string examTitle) =>
            SendAsync(GeneralHub.ExamCompletedEvent, "exam-completed", "Sınav tamamlandı",
                $"{fullName}, \"{examTitle}\" sınavını %{attempt.Score} ile bitirdi ({(attempt.IsPassed ? "Geçti" : "Kaldı")}).",
                "fa-solid fa-flag-checkered", attempt.IsPassed ? "#10b981" : "#ef4444");

        public Task ExamChangedAsync(string title, string message, string icon = "fa-solid fa-file-circle-plus", string color = "#6366f1") =>
            SendAsync(GeneralHub.DashboardChangedEvent, "exam-changed", title, message, icon, color);

        private async Task SendAsync(string eventName, string type, string title, string message, string icon, string color)
        {
            try
            {
                var activity = new ActivityModel
                {
                    Type = type,
                    Title = title,
                    Message = message,
                    Icon = icon,
                    Color = color,
                    Time = DateTime.Now.ToString("HH:mm:ss"),
                    Stats = await GetStatsAsync()
                };
                await _hub.Clients.Group(GeneralHub.AdminGroup).SendAsync(eventName, activity);
            }
            catch (Exception ex)
            {
                // Bildirim hatası asıl işlemi (kayıt, sınav bitirme...) asla bozmamalı
                _logger.LogWarning(ex, "SignalR bildirimi gönderilemedi: {Event}", eventName);
            }
        }
    }
}
