using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Exam.models
{
    internal class Category
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        //Category book relationship
        public ICollection<Book> Books { get; set; } = new HashSet<Book>();
    }
}
