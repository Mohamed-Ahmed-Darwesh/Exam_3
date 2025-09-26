using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Exam.Statuses_Enums
{
    internal enum LoanStatuses : byte
    {
        Borrowed = 1,
        Returned = 2,
        Overdue = 3
    }
}
