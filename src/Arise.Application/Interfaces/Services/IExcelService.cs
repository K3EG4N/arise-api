using Arise.Application.Common.Models;

namespace Arise.Application.Interfaces.Services
{
    public interface IExcelService
    {
        List<FileRow> Read(Stream content);

        List<string>? ReadHeaders(Stream content);

        int CountRows(Stream content);
    }
}
