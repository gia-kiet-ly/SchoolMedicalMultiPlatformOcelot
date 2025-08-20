using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SchoolMedicalManagement.Common.Shared.KietLG
{
    public class Ultilities
    {
        private static string loggerFilePath = Directory.GetCurrentDirectory() + @"\DataLog.txt";

        public static string ConvertObjectToJSONString<T>(T entity)
        {

            string jsonString = JsonSerializer.Serialize(entity, new JsonSerializerOptions { WriteIndented = false });

            return jsonString;
        }


        public static async Task WriteLoggerFileAsync(string content)
        {
            try
            {
                using (var file = File.Open(loggerFilePath, FileMode.Append, FileAccess.Write))
                using (var writer = new StreamWriter(file))
                {
                    await writer.WriteLineAsync(content);
                    await writer.FlushAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing to log file: {ex.Message}");
            }
        }
    }
}
