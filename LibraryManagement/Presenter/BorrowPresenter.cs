using Library.Data.Context;
using Library.Data.Models;
using Library.Data.ViewModel;
using LibraryManagement.IViews;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;


namespace LibraryManagement.Presenter
{
    public class BorrowPresenter
    {
        private readonly LibraryDbContext _db;
        private  IBookBorrow _view;


        public BorrowPresenter(LibraryDbContext db)
        {
            _db = db;

        }

        public void SetView(IBookBorrow view)
        {
            _view = view;
        }

        public async Task<BorrowViewModel> LoadAllData()
        {
            var members = await _db.Members.ToListAsync();
            var books = await _db.Books.ToListAsync();

            return new BorrowViewModel
            {
                Members = members,
                Books = books
            };
        }

        public async Task<decimal> ReturnBook(int memberId, int bookId)
        {
            var borrow = await _db.Borrows
                .Include(b => b.Member)
                .FirstOrDefaultAsync(b => b.MemberId == memberId && b.BookId == bookId);

            if (borrow == null) {
                _view.ShowMessage("Borrow record not found");
                return 0;
            }


            // set return date
            var returnDay = DateTime.Now;

            // calculate days
            var days = (returnDay - borrow.BorrowDate).TotalDays;
            if (days < 1) days = 1; // minimum 1 day charge

            // rate based on position
            decimal ratePerDay = borrow.Member.MemberType == "Faculty" ? 0.50m : 2.00m;

            decimal totalAmount = (decimal)days * ratePerDay;
            _db.Borrows.Remove(borrow);
            await _db.SaveChangesAsync();

            return Math.Round(totalAmount, 2);
        }


        public async Task<int> NumberofDays(int memberId, int bookId)
        {
            var borrow = await _db.Borrows
                .FirstOrDefaultAsync(b => b.MemberId == memberId && b.BookId == bookId);

            if (borrow == null)
            {
                _view.ShowMessage("Borrow record not found");
                return 0;
            }

            var returnDay = DateTime.Now;

            var days = (returnDay - borrow.BorrowDate).TotalDays;

            if (days < 1)
                days = 1;

            return (int)days;
        }

        public async Task AddBorrow(int memberId, int bookId)
        {
            // check if member exists
            var member = await _db.Members.FindAsync(memberId);
            if (member == null)
            {
                _view.ShowMessage("Member not found");
                return;
            }

            // check if book exists
            var book = await _db.Books.FindAsync(bookId);
            if (book == null)
            {
                _view.ShowMessage("Book not found");
                return;
            }

            // optional: prevent duplicate borrow
            var existingBorrow = await _db.Borrows
                .FirstOrDefaultAsync(b => b.MemberId == memberId && b.BookId == bookId);

            if (existingBorrow != null)
            {
                _view.ShowMessage("This book is already borrowed by this member");
                return;
            }

            // create borrow record
            var borrow = new Borrow
            {
                MemberId = memberId,
                BookId = bookId,
                BorrowDate = DateTime.Now
            };

            _db.Borrows.Add(borrow);
            await _db.SaveChangesAsync();

            _view.ShowMessage("Book successfully borrowed");
        }


    }
}
