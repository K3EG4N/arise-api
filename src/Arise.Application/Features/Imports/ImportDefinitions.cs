using Arise.Application.Templates;
using Arise.Domain.Entities;

namespace Arise.Application.Features.Imports
{
    public record ImportDefinition(string Folder, string Queue, string[] Headers);

    public static class ImportDefinitions
    {
        private static readonly Dictionary<ImportType, ImportDefinition> Items = new()
        {
            [ImportType.Employees] = new("jobs/employees", "employee-imports", EmployeeImportTemplate.Headers)
        };

        public static ImportDefinition? Find(ImportType type) => Items.GetValueOrDefault(type);
    }
}
