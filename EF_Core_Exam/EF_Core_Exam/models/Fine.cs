using EF_Core_Exam.Statuses_Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Exam.models
{
    internal class Fine
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime IssuedDate { get; set; }
        public DateTime? PaidDate { get; set; }
        public FineStatuses Status { get; set; }
        //loan fine relationship
        public int LoanId { get; set; }
        public Loan Loan { get; set; } = null!;
    }
}
