using AutoMapper;
using SinavPro.Models;
using SinavPro.ViewModels;

namespace SinavPro.Mapping
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            // ---------- Category ----------
            CreateMap<Category, CategoryModel>()
                .ForMember(d => d.ExamCount, o => o.MapFrom(s => s.Exams != null ? s.Exams.Count : 0));

            CreateMap<CategoryModel, Category>()
                .ForMember(d => d.Exams, o => o.Ignore());

            // ---------- Exam ----------
            CreateMap<Exam, ExamModel>()
                .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : string.Empty))
                .ForMember(d => d.CategoryColor, o => o.MapFrom(s => s.Category != null ? s.Category.ColorCode : "#4e73df"))
                .ForMember(d => d.CategoryIcon, o => o.MapFrom(s => s.Category != null ? s.Category.IconClass : "fas fa-folder"))
                .ForMember(d => d.QuestionCount, o => o.MapFrom(s => s.Questions != null ? s.Questions.Count : 0))
                .ForMember(d => d.Categories, o => o.Ignore());

            CreateMap<ExamModel, Exam>()
                .ForMember(d => d.Category, o => o.Ignore())
                .ForMember(d => d.Questions, o => o.Ignore())
                .ForMember(d => d.Attempts, o => o.Ignore());

            // ---------- Question ----------
            CreateMap<Question, QuestionModel>()
                .ForMember(d => d.ExamTitle, o => o.MapFrom(s => s.Exam != null ? s.Exam.Title : string.Empty))
                .ForMember(d => d.ImageFile, o => o.Ignore())
                .ForMember(d => d.Exams, o => o.Ignore());

            CreateMap<QuestionModel, Question>()
                .ForMember(d => d.Exam, o => o.Ignore())
                .ForMember(d => d.UserAnswers, o => o.Ignore());

            // ---------- Kullanıcı (Identity) ----------
            // Parola ve roller Identity (UserManager) üzerinden yönetilir, map'e dahil edilmez.
            CreateMap<AppUser, UserModel>()
                .ForMember(d => d.Password, o => o.Ignore())
                .ForMember(d => d.PhotoFile, o => o.Ignore())
                .ForMember(d => d.Roles, o => o.Ignore())
                .ForMember(d => d.IsLocked, o => o.Ignore())
                .ForMember(d => d.LockoutEnd, o => o.Ignore())
                .ForMember(d => d.AttemptCount, o => o.MapFrom(s => s.ExamAttempts != null ? s.ExamAttempts.Count : 0));

            CreateMap<RegisterModel, AppUser>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.PhotoUrl, o => o.Ignore());   // fotoğrafı controller kaydeder

            CreateMap<AppUser, ProfileModel>()
                .ForMember(d => d.PhotoFile, o => o.Ignore())
                .ForMember(d => d.TotalAttempts, o => o.Ignore())
                .ForMember(d => d.PassedAttempts, o => o.Ignore())
                .ForMember(d => d.AverageScore, o => o.Ignore());

            // ---------- Rol ----------
            CreateMap<AppRole, RoleModel>()
                .ForMember(d => d.UserCount, o => o.Ignore());

            CreateMap<RoleModel, AppRole>()
                .ForMember(d => d.NormalizedName, o => o.Ignore())
                .ForMember(d => d.ConcurrencyStamp, o => o.Ignore());

            // ---------- Sınav çözme / sonuç ----------
            CreateMap<Question, ExamQuestionModel>()
                .ForMember(d => d.QuestionId, o => o.MapFrom(s => s.Id))
                .ForMember(d => d.Order, o => o.Ignore())
                .ForMember(d => d.SelectedOption, o => o.Ignore());

            CreateMap<UserAnswer, AnswerResultModel>()
                .ForMember(d => d.Order, o => o.Ignore())
                .ForMember(d => d.QuestionText, o => o.MapFrom(s => s.Question != null ? s.Question.Text : string.Empty))
                .ForMember(d => d.ImageUrl, o => o.MapFrom(s => s.Question != null ? s.Question.ImageUrl : null))
                .ForMember(d => d.OptionA, o => o.MapFrom(s => s.Question != null ? s.Question.OptionA : string.Empty))
                .ForMember(d => d.OptionB, o => o.MapFrom(s => s.Question != null ? s.Question.OptionB : string.Empty))
                .ForMember(d => d.OptionC, o => o.MapFrom(s => s.Question != null ? s.Question.OptionC : string.Empty))
                .ForMember(d => d.OptionD, o => o.MapFrom(s => s.Question != null ? s.Question.OptionD : string.Empty))
                .ForMember(d => d.CorrectOption, o => o.MapFrom(s => s.Question != null ? s.Question.CorrectOption : string.Empty))
                .ForMember(d => d.Points, o => o.MapFrom(s => s.Question != null ? s.Question.Points : 0));

            CreateMap<ExamAttempt, ExamResultModel>()
                .ForMember(d => d.AttemptId, o => o.MapFrom(s => s.Id))
                .ForMember(d => d.ExamTitle, o => o.MapFrom(s => s.Exam != null ? s.Exam.Title : string.Empty))
                .ForMember(d => d.PassingScore, o => o.MapFrom(s => s.Exam != null ? s.Exam.PassingScore : 0))
                .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Exam != null && s.Exam.Category != null ? s.Exam.Category.Name : string.Empty))
                .ForMember(d => d.CategoryColor, o => o.MapFrom(s => s.Exam != null && s.Exam.Category != null ? s.Exam.Category.ColorCode : "#4e73df"))
                .ForMember(d => d.CategoryIcon, o => o.MapFrom(s => s.Exam != null && s.Exam.Category != null ? s.Exam.Category.IconClass : "fas fa-folder"))
                .ForMember(d => d.UserFullName, o => o.MapFrom(s => s.User != null ? s.User.FullName : string.Empty))
                .ForMember(d => d.SpentMinutes, o => o.MapFrom(s => s.FinishedAt.HasValue ? (int)Math.Ceiling((s.FinishedAt.Value - s.StartedAt).TotalMinutes) : 0));

            CreateMap<ExamAttempt, AttemptHistoryModel>()
                .ForMember(d => d.AttemptId, o => o.MapFrom(s => s.Id))
                .ForMember(d => d.ExamTitle, o => o.MapFrom(s => s.Exam != null ? s.Exam.Title : string.Empty))
                .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Exam != null && s.Exam.Category != null ? s.Exam.Category.Name : string.Empty))
                .ForMember(d => d.CategoryColor, o => o.MapFrom(s => s.Exam != null && s.Exam.Category != null ? s.Exam.Category.ColorCode : "#4e73df"))
                .ForMember(d => d.CategoryIcon, o => o.MapFrom(s => s.Exam != null && s.Exam.Category != null ? s.Exam.Category.IconClass : "fas fa-folder"))
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.User != null ? s.User.UserName : string.Empty))
                .ForMember(d => d.UserFullName, o => o.MapFrom(s => s.User != null ? s.User.FullName : string.Empty));
        }
    }
}
