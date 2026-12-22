namespace Arise.Application.Features.Settings.Query.PasswordPolicy
{
    public class GetPasswordPolicyResponse
    {
        public int MinLength { get; set; }
        public bool RequireUppercase { get; set; }
        public bool RequireLowercase { get; set; }
        public bool RequireDigit { get; set; }
        public bool RequireSpecialChar { get; set; }
    }
}
