using EF_Core_Exam.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace EF_Core_Exam.DataSeeding
{
    internal static class CategoriesDbcontextSeeding
    {
        public static bool DataSeeding(LibraryDbcontext dbcontext)
        {
            try
            {
                if (dbcontext.Categories.Any()) return false;
                var CategoriesData = File.ReadAllText("DataSeedingFiles/Categories.json");
                if (string.IsNullOrWhiteSpace(CategoriesData)) return false;
                var Categories = JsonSerializer.Deserialize<List<Category>>(CategoriesData, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (Categories == null || Categories.Count == 0) return false;
                dbcontext.Categories.AddRange(Categories);
                return dbcontext.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
