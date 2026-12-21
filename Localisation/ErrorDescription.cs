using Microsoft.AspNetCore.Identity;

namespace SinavPro.Localisation
{
    public class ErrorDescription : IdentityErrorDescriber
    {
        public override IdentityError DuplicateUserName(string userName)
        {
            return new() { Code = "DuplicateUserName", Description = $"{userName}, kullanıcı adı kayıtlıdır!" };
        }
        public override IdentityError DuplicateEmail(string email)
        {
            return new() { Code = "DuplicateEmail", Description = $"{email}, E-Posta adresi kayıtlıdır!" };
        }
        public override IdentityError PasswordRequiresNonAlphanumeric()
        {
            return new() { Code = "PasswordRequiresNonAlphanumeric", Description = "Parola en az bir alfanumerik olmayan karakter içermelidir!" };
        }
        public override IdentityError PasswordRequiresDigit()
        {
            return new() { Code = "PasswordRequiresDigit", Description = "Parola en az bir rakamdan (0-9) oluşmalıdır!" };
        }
        public override IdentityError PasswordTooShort(int length)
        {
            return new() { Code = "PasswordTooShort", Description = $"Parola en az {length} karakter olmalıdır!" };
        }
        public override IdentityError PasswordRequiresLower()
        {
            return new() { Code = "PasswordRequiresLower", Description = $"Parolada en az bir küçük harf ('a'-'z') olmalıdır!" };
        }

        public override IdentityError PasswordRequiresUpper()
        {
            return new() { Code = "PasswordRequiresUpper", Description = $"Parolada en az bir büyük harf ('A'-'Z') olmalıdır!" };
        }


        public override IdentityError PasswordMismatch()
        {
            return new() { Code = "PasswordMismatch", Description = "Mevcut parola hatalıdır!" };
        }
        public override IdentityError InvalidUserName(string? userName)
        {
            return new() { Code = "InvalidUserName", Description = $"'{userName}' kullanıcı adı geçersizdir! Sadece harf ve rakam kullanın." };
        }
        public override IdentityError InvalidEmail(string? email)
        {
            return new() { Code = "InvalidEmail", Description = $"'{email}' geçerli bir E-Posta adresi değildir!" };
        }
        public override IdentityError DuplicateRoleName(string role)
        {
            return new() { Code = "DuplicateRoleName", Description = $"{role}, rol adı kayıtlıdır!" };
        }
        public override IdentityError InvalidRoleName(string? role)
        {
            return new() { Code = "InvalidRoleName", Description = $"'{role}' rol adı geçersizdir!" };
        }
        public override IdentityError UserAlreadyInRole(string role)
        {
            return new() { Code = "UserAlreadyInRole", Description = $"Kullanıcı zaten '{role}' rolündedir!" };
        }
        public override IdentityError UserNotInRole(string role)
        {
            return new() { Code = "UserNotInRole", Description = $"Kullanıcı '{role}' rolünde değildir!" };
        }
        public override IdentityError DefaultError()
        {
            return new() { Code = "DefaultError", Description = "Bilinmeyen bir hata oluştu!" };
        }
    }
}
