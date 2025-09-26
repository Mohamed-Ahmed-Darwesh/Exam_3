using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Exam.models
{
    internal class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public int PublicationYear { get; set; }
        //backing field
        private int _availableCopies;
        public int AvailableCopies
        {
            get => _availableCopies;
            set
            {
                if (value < 0)
                    _availableCopies = 0;
                else if (value > TotalCopies)
                    _availableCopies = TotalCopies;
                else
                    _availableCopies = value;
            }
        }
        public int TotalCopies { get; set; }
        //Auther book relationship
        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;
        //Book Author relationship
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        //member book loans relationship
        public ICollection<MemberBookLoan> MemberBookLoans { get; set; } = new HashSet<MemberBookLoan>();
    }
}
