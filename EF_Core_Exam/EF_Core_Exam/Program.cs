using EF_Core_Exam.models;
using EF_Core_Exam.Statuses_Enums;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.RegularExpressions;

namespace EF_Core_Exam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var dbcontext = new LibraryDbcontext();
            #region Data Seeding
            //bool DataSeeded = false;
            //DataSeeded = DataSeeding.AuthorsDbcontextSeeding.DataSeeding(dbcontext);
            //if (DataSeeded)
            //{
            //    Console.WriteLine("Data was successfully added");
            //}
            //else
            //{
            //    Console.WriteLine("Data was not added");
            //}
            //DataSeeded = DataSeeding.CategoriesDbcontextSeeding.DataSeeding(dbcontext);
            //if (DataSeeded)
            //{
            //    Console.WriteLine("Data was successfully added");
            //}
            //else
            //{
            //    Console.WriteLine("Data was not added");
            //}
            //DataSeeded = DataSeeding.BooksDbcontextSeeding.DataSeeding(dbcontext);
            //if (DataSeeded)
            //{
            //    Console.WriteLine("Data was successfully added");
            //}
            //else
            //{
            //    Console.WriteLine("Data was not added");
            //}
            //DataSeeded = DataSeeding.MembersDbcontextSeeding.DataSeeding(dbcontext);
            //if (DataSeeded)
            //{
            //    Console.WriteLine("Data was successfully added");
            //}
            //else
            //{
            //    Console.WriteLine("Data was not added");
            //}
            #endregion
            #region Data Manipulation
            ////Q1 
            //var Q1Result = dbcontext.Books
            //    .Where(b => b.Price > 300)
            //    .Include(b => b.Author)
            //    .Include(b => b.Category)
            //    .Select(b => new
            //    {
            //        b.Title,
            //        AuthorName = string.Concat(b.Author.FirstName , b.Author.LastName),
            //        CategoryTitle = b.Category.Title,
            //    })
            //    .ToList();
            ////Test Output
            //Console.WriteLine("Q1 Result:");
            //foreach (var item in Q1Result)
            //{
            //    Console.WriteLine($"Title: {item.Title}, Author: {item.AuthorName}, Category: {item.CategoryTitle}");
            //}
            ////Q2
            //var Q2Result = dbcontext.Authors
            //    .Include(a => a.Books)
            //    .Select(a => new
            //    {
            //        AuthorName = string.Concat(a.FirstName, a.LastName),
            //        Books = a.Books.Count > 0 ? a.Books.Select(b => b.Title).ToList() : new List<string> { "No Books" }
            //    })
            //    .ToList();
            ////Test Output
            //Console.WriteLine("Q2 Result:");
            //foreach (var item in Q2Result)
            //{
            //    Console.WriteLine($"Author: {item.AuthorName}, Books: {string.Join(", ", item.Books)}");
            //}
            ////Q3

            //Borrow(dbcontext , 1 , 2);
            //Return(dbcontext, 1 , 2 , DateTime.Now.AddDays(5));
            ////Q4
            //Return(dbcontext, 1, 2, DateTime.Now.AddDays(10));
            ////Q5
            //var Q5Result = dbcontext.Members
            //    .Include(m => m.MemberBookLoans)
            //    .ThenInclude(mbl => mbl.Loan)
            //    .Where(m => m.MemberBookLoans.Any(mbl => mbl.Loan.Status.ToString() != "Returned"))
            //    .Select(m => new
            //    {
            //        m.Name,
            //        ActiveLoansCount = m.MemberBookLoans.Count(mbl => mbl.Loan.Status != LoanStatuses.Returned)
            //    });
            ////Test Output
            //Console.WriteLine("Q5 Result:");
            //foreach (var item in Q5Result)
            //{
            //    Console.WriteLine($"Member: {item.Name}, Active Loans Count: {item.ActiveLoansCount}");
            //}
            //it will not print because there is no match in the given seeded data
            #endregion
            #region Application Logic
            App_interface(dbcontext);
            #endregion
        }
        #region Application Logic Methods
        static void App_interface(LibraryDbcontext dbcontext) {
            Console.WriteLine("1) Search");
            Console.WriteLine("2) Borrow a book");
            Console.WriteLine("3) Return a book");
            Console.WriteLine("3) Pay a fine");
            bool flage = false;
            int choiceNum;
            do
            {
                Console.Write("Choose an option (1 , 2 , 3 , 4): ");
                flage = int.TryParse(Console.ReadLine(), out choiceNum);
            }
            while (!flage || (choiceNum != 1 && choiceNum != 2 && choiceNum != 3 && choiceNum != 4));

            switch (choiceNum)
            {
                case 1:
                    Search(dbcontext);
                    break;
                case 2:
                    Borrow(dbcontext);
                    break;
                case 3:
                    Return(dbcontext);
                    break;
                case 4:
                    PayFine(dbcontext);
                    break;
            }
        }
        static void PayFine(LibraryDbcontext dbcontext)
        {
            bool flage;
            int payChoice;
            int MemberId;
            MemberId = Check_Acc(dbcontext);
            var member = dbcontext.Members.FirstOrDefault(m => m.Id == MemberId);
            if (member == null)
            {
                Console.WriteLine("There is no such Member");
                return;
            }

            var MemberFines = dbcontext.MemberBookLoans
                .Where(mbl => mbl.MemberId == MemberId)
                .Include(mbl => mbl.Loan)
                .ThenInclude(l => l.Fine)
                .Select(l => l.Loan.Fine.Status);

            if (MemberFines.All(mf => mf == FineStatuses.Paid))
            {
                Console.WriteLine("There is no fines to pay");
                return;
            }
            if (MemberFines.Any(mf => mf == FineStatuses.Pending))
            {
                Console.WriteLine("You have pending fines to pay");
                Console.WriteLine("1) Pay fines");
                Console.WriteLine("2) Later");
                do
                {
                    Console.Write("(1 , 2):");
                    flage = int.TryParse(Console.ReadLine(), out payChoice);
                }
                while (!flage || (payChoice != 1 && payChoice != 2));
                if (payChoice == 1)
                {
                    dbcontext.Fines
                        .Where(f => f.Loan.MemberBookLoan.MemberId == MemberId && f.Status == FineStatuses.Pending)
                        .ToList()
                        .ForEach(f =>
                        {
                            f.Status = FineStatuses.Paid;
                            f.PaidDate = DateTime.Now;
                        });
                    dbcontext.MemberBookLoans
                        .Where(mbl => mbl.MemberId == MemberId)
                        .ToList()
                        .ForEach(mbl =>
                        {
                            if (mbl.Loan.Fine != null && mbl.Loan.Fine.Status == FineStatuses.Paid)
                            {
                                member.Status = MemberStatuses.Active;
                            }
                        });
                }
            }
        }
        static void Return(LibraryDbcontext dbcontext, int? memberId = null , int? bookId = null , DateTime? returnDate = null)
        {
            int MemberId = memberId ?? Check_Acc(dbcontext);
            var member = dbcontext.Members.FirstOrDefault(m => m.Id == MemberId);
            if (member == null)
            {
                Console.WriteLine("There is no such Member");
                return;
            }

            var BookIds = dbcontext.Members
                .Include(m => m.MemberBookLoans)
                .ThenInclude(mbl => mbl.Book)
                .SelectMany(m => m.MemberBookLoans
                .Select(mbl => mbl.BookId));
            bool flage;
            int BookId;
            int damaged;
            Console.Write("Enter the ID of the book you want to return: ");
            if (bookId.HasValue)
            {
                BookId = bookId.Value;
            }
            else
            {
                do
                {
                    Console.Write("Book Id:");
                    flage = int.TryParse(Console.ReadLine(), out BookId);
                }
                while (!flage);
            }
            if (!BookIds.Contains(BookId))
            {
                Console.WriteLine("there is no such book Id");
                return;
            }

            var mbl = dbcontext.MemberBookLoans
            .Include(x => x.Loan)
            .Include(x => x.Book)
            .FirstOrDefault(x => x.MemberId == MemberId
                         && x.BookId == BookId
                         && x.Loan.Status == LoanStatuses.Borrowed);

            if (mbl == null)
            {
                Console.WriteLine("No active borrowed loan found for this book.");
                return;
            }
            mbl.Loan.Status = LoanStatuses.Returned;
            if (returnDate.HasValue)
            {
                mbl.ReturnDate = returnDate.Value;
            }
            else 
            {
                mbl.ReturnDate = DateTime.Now;
            }
            Console.WriteLine("is book damaged?");
            Console.WriteLine("1) Yes");
            Console.WriteLine("2) No");
            do
            {
                Console.Write("Choose an option (1 , 2): ");
                flage = int.TryParse(Console.ReadLine(), out damaged);
            }
            while (!flage || (damaged != 1 && damaged != 2));
            if (damaged == 1 || mbl.DueDate < mbl.ReturnDate)
            {
                Fine newFine = new Fine
                {
                    Amount = 100,
                    IssuedDate = DateTime.Now,
                    Status = FineStatuses.Pending,
                    Loan = mbl.Loan,
                    LoanId = mbl.Loan.Id,
                };
                member.Status = MemberStatuses.Suspended;
            }

            mbl.Book.AvailableCopies++;

            dbcontext.SaveChanges();
        }
        static void Search(LibraryDbcontext dbcontext)
        {
            string input;
            do
            {
                Console.Write("Search:");
                input = Console.ReadLine()!;
            }
            while (string.IsNullOrWhiteSpace(input));
            var SearchResult = dbcontext.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .Where(b => b.Title.Contains(input) || b.Author.FirstName.Contains(input) || b.Author.LastName.Contains(input) || b.Category.Title.Contains(input))
                .ToList();
            if (SearchResult.Count == 0)
            {
                Console.WriteLine("No results found.");
            }
            else
            {
                Console.WriteLine($"{SearchResult.Count} result was found");
                Console.WriteLine("Search Results:");
                foreach (var book in SearchResult)
                {
                    Console.WriteLine($"Title: {book.Title}, Author: {book.Author.FirstName} {book.Author.LastName}, Category: {book.Category.Title}, Price: {book.Price}");
                }
            }
        }
        static void Borrow(LibraryDbcontext dbcontext , int? memberId = null , int? bookId = null)
        {
            bool flage;
            int MemberId = memberId ?? Check_Acc(dbcontext);
            var member = dbcontext.Members.FirstOrDefault(m => m.Id == MemberId);
            if (member == null || member.Status != MemberStatuses.Active)
            {
                Console.WriteLine("Your membership is not active. You cannot borrow books.");
                return;
            }

            int BookId;
            if (bookId.HasValue)
            {
                BookId = bookId.Value;
            }
            else
            {
                Console.Write("Enter the ID of the book you want to borrow: ");
                do
                {
                    Console.Write("Book Id:");
                    flage = int.TryParse(Console.ReadLine(), out BookId);
                }
                while (!flage);
            }
            var book = dbcontext.Books.FirstOrDefault(b => b.Id == BookId);

            if (book == null || book.AvailableCopies <= 0)
            {
                Console.WriteLine("This book is not available.");
                return;
            }

            var loan = new Loan
            {
                LoanDate = DateTime.Now,
                Status = LoanStatuses.Borrowed
            };
            dbcontext.Loans.Add(loan);
            var mbl = new MemberBookLoan
            {
                Member = member,
                Book = book,
                Loan = loan,
            };
            dbcontext.MemberBookLoans.Add(mbl);
            book.AvailableCopies--;

            dbcontext.SaveChanges();

            Console.WriteLine("Book was successfully borrowed");
        }
        static int Check_Acc(LibraryDbcontext dbcontext)
        {
            bool flage;
            int choiceNum;
            int MemberId = -1;
            Console.WriteLine("Do You have a membership?");
            Console.WriteLine("1) Yes");
            Console.WriteLine("2) No");
            do
            {
                Console.Write("Choose an option (1 , 2): ");
                flage = int.TryParse(Console.ReadLine(), out choiceNum);
            }
            while (!flage || (choiceNum != 1 && choiceNum != 2));
            switch (choiceNum)
            {
                case 1:
                    MemberId = Have_Acc(dbcontext);
                    break;
                case 2:
                    MemberId = No_Acc(dbcontext);
                    break;

            }
            if (MemberId == -1)
                Check_Acc(dbcontext);

            return MemberId;
        }
        static int Have_Acc(LibraryDbcontext dbcontext)
        {
            Console.Write("Enter Your MemberId: ");

            bool flage = false;
            int input;
            do
            {
                Console.Write("Your ID:");
                flage = int.TryParse(Console.ReadLine(), out input);
            }
            while (!flage || input <= 0);

            var member = dbcontext.Members.FirstOrDefault(m => m.Id == input);
            if (member == null)
            {
                Console.WriteLine("No member found with the provided email.");
                return -1;
            }
            else
            {
                Console.WriteLine($"Welcome back, {member.Name}!");
                return member.Id;
            }
        }
        static int No_Acc(LibraryDbcontext dbcontext)
        {
            Console.WriteLine("To create a new membership, please provide the following details:");
            string name;
            do
            {
                Console.Write("Name: ");
                name = Console.ReadLine()!;
            }
            while (string.IsNullOrWhiteSpace(name));
            string email;
            do
            {
                Console.Write("Email: ");
                email = Console.ReadLine()!;
            }
            while (string.IsNullOrWhiteSpace(email) || dbcontext.Members.Any(m => m.Email == email));
            string phoneNumber;
            do
            {
                Console.Write("Phone Number: ");
                phoneNumber = Console.ReadLine()!;
            }
            while (string.IsNullOrWhiteSpace(phoneNumber) || !Regex.IsMatch(phoneNumber, @"^01[0125][0-9]{8}$"));
            string address;
            do
            {
                Console.Write("Address: ");
                address = Console.ReadLine()!;
            }
            while (string.IsNullOrWhiteSpace(address));
            var newMember = new models.Member
            {
                Name = name,
                Email = email,
                PhoneNumber = phoneNumber,
                Address = address,
                MembershipDate = DateTime.Now,
                Status = MemberStatuses.Active
            };
            dbcontext.Members.Add(newMember);
            dbcontext.SaveChanges();
            Console.WriteLine($"Membership created Your ID is {newMember.Id}");
            return newMember.Id;
        }
        #endregion
    }
}