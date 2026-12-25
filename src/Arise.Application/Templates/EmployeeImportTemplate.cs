namespace Arise.Application.Templates
{
    public static class EmployeeImportTemplate
    {
        public const string Dni = "DNI";
        public const string Gender = "GÉNERO";
        public const string BirthDate = "FECHA NACIMIENTO";
        public const string FirstName = "PRIMER NOMBRE";
        public const string MiddleName = "SEGUNDO NOMBRE";
        public const string PaternalLastName = "APELLIDO PATERNO";
        public const string MaternalLastName = "APELLIDO MATERNO";
        public const string Position = "PUESTO";
        public const string Nationality = "NACIONALIDAD";
        public const string Phone = "TELEFONO";
        public const string Supervisor = "SUPERVISOR";
        public const string StartDate = "FECHA INICIO DE CONTRATO";
        public const string EndDate = "FECHA FIN DE CONTRATO";

        public static readonly string[] Headers =
        [
            Dni, Gender, BirthDate, FirstName,
            MiddleName, PaternalLastName, MaternalLastName
        ];

        public static readonly string[] RequiredColumns =
        [
            Dni, Gender, BirthDate, FirstName, PaternalLastName,
            Position, Nationality, StartDate
        ];

        //public static string? ValidateHeaders(List<string>? headers)
        //{
        //    if (headers is null)
        //        return "El archivo no es un Excel válido.";

        //    var missing = Headers
        //        .Except(headers, StringComparer.OrdinalIgnoreCase)
        //        .ToList();

        //    return missing.Count > 0
        //        ? $"Faltan las columnas: {string.Join(", ", missing)}. Usa la plantilla oficial."
        //        : null;
        //}
    }
}
