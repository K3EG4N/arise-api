namespace Arise.Application.Features.Templates.Query.GetTemplateByCode
{
    public class GetTemplateByCodeResponse
    {
        public Stream Content { get; set; } = null!;
        public string ContentType { get; set; } = null!;
        public string FileName { get; set; } = null!;
    }
}
