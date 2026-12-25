using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Services;
using ClosedXML.Excel;
using System.Globalization;

namespace Arise.Infrastructure.FileReaders
{
    public class ExcelService : IExcelService
    {
        public List<FileRow> Read(Stream content)
        {
            var result = new List<FileRow>();

            using var workbook = new XLWorkbook(content);
            var worksheet = workbook.Worksheet(1);

            var headerRow = worksheet.FirstRowUsed();

            var headers = new Dictionary<int, string>();

            if (headerRow is null)
            {
                return result;
            }

            foreach (var cell in headerRow.CellsUsed())
            {
                var header = CleanHeader(cell);

                if (!string.IsNullOrEmpty(header))
                {
                    headers[cell.Address.ColumnNumber] = header;
                }
            }

            foreach (var row in worksheet.RowsUsed().Skip(1))
            {
                var rowValues = new Dictionary<string, string>();

                foreach (var (colIndex, headerName) in headers)
                {
                    var cell = row.Cell(colIndex);

                    var cellValue = cell.DataType == XLDataType.DateTime
                        ? cell.GetDateTime().ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
                        : cell.GetString();
                    rowValues[headerName] = cellValue;
                }

                result.Add(new FileRow(row.RowNumber(), rowValues));
            }

            return result;
        }

        public List<string>? ReadHeaders(Stream content)
        {
            List<string> result = [];

            using var workbook = new XLWorkbook(content);
            var worksheet = workbook.Worksheet(1);

            var headerRow = worksheet.FirstRowUsed();

            if (headerRow is null)
            {
                return null;
            }

            foreach (var cell in headerRow.CellsUsed())
            {
                var header = CleanHeader(cell);

                if (!string.IsNullOrEmpty(header))
                {
                    result.Add(header);
                }
            }

            return result;
        }

        public int CountRows(Stream content)
        {
            using var workbook = new XLWorkbook(content);
            var worksheet = workbook.Worksheet(1);

            return Math.Max(0, worksheet.RowsUsed().Count());
        }

        private static string CleanHeader(IXLCell cell) 
        { 
           return cell.GetString().Trim().TrimEnd('*').Trim();
        }
    }
}
