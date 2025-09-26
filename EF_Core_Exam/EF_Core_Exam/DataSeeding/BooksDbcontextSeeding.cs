using EF_Core_Exam.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EF_Core_Exam.DataSeeding
{
    internal static class BooksDbcontextSeeding
    {
        public static bool DataSeeding(LibraryDbcontext dbcontext)
        {
            try
            {
                if (dbcontext.Books.Any()) return false;
                var BooksData = File.ReadAllText("DataSeedingFiles/Books.json");
                if (string.IsNullOrWhiteSpace(BooksData)) return false;
                var Books = JsonSerializer.Deserialize<List<Book>>(BooksData, new JsonSerializerOptions { PropertyNameCaseInsensitive = true, Converters = { new JsonStringEnumConverter() } });
                if (Books == null || Books.Count == 0) return false;
                dbcontext.Books.AddRange(Books);
                return dbcontext.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
