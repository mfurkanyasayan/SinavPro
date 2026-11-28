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
                .ForMember(d => d.Questions, o => o.Ignore());

            // ---------- Question ----------
            CreateMap<Question, QuestionModel>()
                .ForMember(d => d.ExamTitle, o => o.MapFrom(s => s.Exam != null ? s.Exam.Title : string.Empty))
                .ForMember(d => d.ImageFile, o => o.Ignore())
                .ForMember(d => d.Exams, o => o.Ignore());

            CreateMap<QuestionModel, Question>()
                .ForMember(d => d.Exam, o => o.Ignore());

            // ---------- Register (Üyelik) ----------
            CreateMap<RegisterViewModel, User>()
                .ForMember(d => d.Password, o => o.Ignore())   // şifre controller'da MD5+Salt ile hashlenir
                .ForMember(d => d.Role, o => o.Ignore());      // rol controller'da "User" olarak atanır
        }
    }
}
