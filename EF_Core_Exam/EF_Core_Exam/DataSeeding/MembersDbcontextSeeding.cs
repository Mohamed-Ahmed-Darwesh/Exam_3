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
    internal static class MembersDbcontextSeeding
    {
        public static bool DataSeeding(LibraryDbcontext dbcontext)
        {
            try
            {
                if (dbcontext.Members.Any()) return false;
                var MembersData = File.ReadAllText("DataSeedingFiles/Members.json");
                if (string.IsNullOrWhiteSpace(MembersData)) return false;
                var Members = JsonSerializer.Deserialize<List<Member>>(MembersData, new JsonSerializerOptions { PropertyNameCaseInsensitive = true , Converters = { new JsonStringEnumConverter() } } );
                if (Members == null || Members.Count == 0) return false;
                dbcontext.Members.AddRange(Members);
                return dbcontext.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
