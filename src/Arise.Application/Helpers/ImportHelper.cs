using Arise.Application.Common.Models;
using Arise.Domain.Entities;
using System.Globalization;

namespace Arise.Application.Helpers
{
    public static class ImportHelper
    {
        public static List<ImportJobError> ValidateRequired(FileRow row, string[] requiredColumns)
        {
            return [.. requiredColumns
                .Where(column => string.IsNullOrWhiteSpace(row.Values.GetValueOrDefault(column)))
                .Select(column => new ImportJobError
                {
                    RowNumber = row.Index,
                    ColumnName = column,
                    Message = $"El campo {column} es obligatorio."
                })];
        }

        public static DateOnly? ParseDate(FileRow row, string column, List<ImportJobError> errors)
        {
            var text = row.Values.GetValueOrDefault(column)?.Trim();

            if (string.IsNullOrEmpty(text))
                return null;

            if (DateOnly.TryParseExact(text, "d/M/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                return date;

            errors.Add(new ImportJobError
            {
                RowNumber = row.Index,
                ColumnName = column,
                Message = $"La fecha '{text}' no es válida. Usa el formato dd/mm/aaaa."
            });

            return null;
        }
    }
}