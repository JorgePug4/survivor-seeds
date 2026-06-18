using System.Text;
using SurvivorSeeds.Entities;
using SurvivorSeeds.Entities.NoSql;

namespace SurvivorSeeds;

public static class CreateWeeks
{
    public static void Create()
    {
        string rutaArchivoWeeks = "../../../Data/Weeks.sql";
        var weeks = GetWeeksSeed();
        foreach (var week in weeks)
        {
            InsertMatch(week, rutaArchivoWeeks, week.Id);
        }
    }
    
    private static void InsertMatch(WeekTable week, string rutaArchivoWeeks, int idWeek)
    {
        var insertQuery = new StringBuilder();
        var now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        insertQuery.AppendLine($"INSERT INTO weeks VALUES ({week.Id}, '{week.DateStart.ToString("yyyy-MM-dd HH:mm:ss")}','{week.DateEnd.ToString("yyyy-MM-dd HH:mm:ss")}', '{week.DateString}', '{now}', NULL, 1 )");
        
        WriteOrUpdateFile(rutaArchivoWeeks, insertQuery.ToString(), true, Encoding.UTF8);
    }
    
    public static void WriteOrUpdateFile(string filePath, string content, bool append = true, Encoding encoding = null)
    {
        // Validar parámetros
        if (string.IsNullOrEmpty(filePath))
            throw new ArgumentException("La ruta del archivo no puede ser nula o vacía", nameof(filePath));
        
        if (content == null)
            throw new ArgumentNullException(nameof(content), "El contenido no puede ser nulo");
        
        // Usar UTF-8 como codificación por defecto si no se especifica
        encoding = encoding ?? Encoding.UTF8;
        
        // Crear el directorio si no existe
        string directory = Path.GetDirectoryName(filePath)!;
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
        
        // Escribir en el archivo
        using StreamWriter writer = new StreamWriter(filePath, append, encoding);
        writer.Write(content);
    }
    public static List<WeekTable> GetWeeksSeed()
        {
            var startDate = new DateTime(2026, 8, 8);
            return Enumerable.Range(0, 18)
                                .Select(i =>
                                {
                                    var dateStart = startDate.AddDays(i * 7);
                                    var dateEnd = dateStart.AddDays(6);
                                    return new WeekTable
                                    {
                                        Id = i + 1,
                                        DateStart = dateStart,
                                        DateEnd = dateEnd,
                                        DateString = ToDateString(dateStart, dateEnd),
                                        IsActive = true
                                    };
                                })
                                .ToList();
        }

        private static string ToDateString(DateTime dateStart, DateTime dateEnd)
        {
            var dates = new[] { dateStart, dateEnd };
            var months = dates.Select(d => d.Month).Distinct().ToArray();

            if (months.Length == 1)
            {
                return $"{dateStart.Day} {getMontStr(dateStart.Month)} - {dateEnd.Day}";
            }
            else
            {
                return $"{dateStart.Day} {getMontStr(dateStart.Month)} - {dateEnd.Day} {getMontStr(dateEnd.Month)}";
            }
        }


    private static string getMontStr(int month) => month switch
    {
        1 => "ENE.",
        2 => "FEB.",
        3 => "MAR.",
        4 => "ABR.",
        5 => "MAY.",
        6 => "JUN.",
        7 => "JUL.",
        8 => "AGO.",
        9 => "SEP.",
        10 => "OCT.",
        11 => "NOV.",
        12 => "DIC.",
        _ => throw new ArgumentOutOfRangeException(nameof(month), "Invalid month")
    };
}