using Arise.Application.Common.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;

namespace Arise.Api.ModelBinding
{
    public class FileUploadModelBinder : IModelBinder
    {
        public async Task BindModelAsync(ModelBindingContext bindingContext)
        {
            var request = bindingContext.HttpContext.Request;

            if (!request.HasFormContentType)
                return;

            var form = await request.ReadFormAsync(bindingContext.HttpContext.RequestAborted);
            var file = form.Files.GetFile(bindingContext.ModelName);

            if (file is null)
                return;

            bindingContext.Result = ModelBindingResult.Success(new FileUpload
            {
                Content = file.OpenReadStream(),
                FileName = file.FileName,
                ContentType = file.ContentType,
                Length = file.Length
            });
        }
    }

    public class FileUploadModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder? GetBinder(ModelBinderProviderContext context) =>
            context.Metadata.ModelType == typeof(FileUpload)
                ? new BinderTypeModelBinder(typeof(FileUploadModelBinder))
                : null;
    }
}
