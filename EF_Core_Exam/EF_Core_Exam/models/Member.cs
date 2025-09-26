using EF_Core_Exam.Statuses_Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Exam.models
{
    internal class Member
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [RegularExpression(@"^01[0125][0-9]{8}$")]
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public DateTime MembershipDate { get; set; }
        public MemberStatuses Status { get; set; }
        //member book loans relationship
        public ICollection<MemberBookLoan> MemberBookLoans { get; set; } = new HashSet<MemberBookLoan>();
    }
}
