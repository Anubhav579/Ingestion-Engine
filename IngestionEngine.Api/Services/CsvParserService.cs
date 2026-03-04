using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;

namespace IngestionEngine.Api.Services
{
    public class CsvParserService
    {
        public async Task<List<Dictionary<string, string>>> ParseCsvAsync(Stream csvStream)
        {
            var records = new List<Dictionary<string, string>>();

            try
            {
                using (var reader = new StreamReader(csvStream))
                {
                    var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                    {
                        HasHeaderRecord = true,
                        Delimiter = ","
                    };

                    using (var csv = new CsvReader(reader, config))
                    {
                        await csv.ReadAsync(); // Read header

                        while (await csv.ReadAsync())
                        {
                            var record = new Dictionary<string, string>();

                            // Get all field names from header
                            foreach (var headerName in csv.HeaderRecord)
                            {
                                record[headerName] = csv.GetField(headerName) ?? "";
                            }

                            records.Add(record);
                        }
                    }
                }

                return records;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error parsing CSV: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Parse CSV file from disk
        /// </summary>
        public async Task<List<Dictionary<string, string>>> ParseCsvFromFileAsync(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"CSV file not found: {filePath}");

            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                return await ParseCsvAsync(stream);
            }
        }
    }
}
