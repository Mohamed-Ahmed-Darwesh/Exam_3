using EF_Core_Exam.Statuses_Enums;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Exam.models
{
    internal class Loan
    {
        public int Id { get; set; }
        public DateTime LoanDate { get; set; }
        public LoanStatuses Status { get; set; }

        //Loan fine relationship
        public Fine Fine { get; set; } = null!;

        //member book loans relationship
        public MemberBookLoan MemberBookLoan { get; set; } = null!;

    }
}
