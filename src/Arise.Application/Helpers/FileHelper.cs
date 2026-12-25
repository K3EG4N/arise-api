using Arise.Application.Common.Models;

namespace Arise.Application.Helpers
{
    public class FileHelper
    {
        private const long BytesPerMb = 1024 * 1024;

        public static string? ValidateSize(FileUpload file, int maxSizeInMb)
        {
            if (file.Length == 0)
                return "El archivo está vacío.";

            if (file.Length > maxSizeInMb * BytesPerMb)
                return $"El archivo no debe superar los {maxSizeInMb} MB.";

            return null;
        }
    }
}
