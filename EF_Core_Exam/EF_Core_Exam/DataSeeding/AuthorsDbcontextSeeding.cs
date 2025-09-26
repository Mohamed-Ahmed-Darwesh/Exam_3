using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using EF_Core_Exam.models;

namespace EF_Core_Exam.DataSeeding
{
    internal static class AuthorsDbcontextSeeding
    {
        public static bool DataSeeding(LibraryDbcontext dbcontext)
        {
            try
            {
                if (dbcontext.Authors.Any()) return false;
                var AuthorsData = File.ReadAllText("DataSeedingFiles/Authors.json");
                if (string.IsNullOrWhiteSpace(AuthorsData)) return false;
                var Authors = JsonSerializer.Deserialize<List<Author>>(AuthorsData , new JsonSerializerOptions { PropertyNameCaseInsensitive = true});
                if (Authors == null || Authors.Count == 0) return false;
                dbcontext.Authors.AddRange(Authors) ;
                return dbcontext.SaveChanges() > 0;
            }   
            catch
            {
                return false;
            }
        }
    }
}
