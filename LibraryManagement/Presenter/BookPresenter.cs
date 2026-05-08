using Library.Data.Context;
using Library.Data.Models;
using Library.Data.ViewModel;
using LibraryManagement.IViews;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Reflection.Metadata.BlobBuilder;

namespace LibraryManagement.Presenter
{
    public class BookPresenter
    {

        private readonly LibraryDbContext _db;
        public BookPresenter(LibraryDbContext db)
        {
            _db = db;
        }
        public async Task<List<BookViewModel>> SearchBook(string keyword)
        {
            return await _db.Books
                .Where(b => b.Title.Contains(keyword))
                .Select(b => new BookViewModel
                {
                    Title = b.Title,
                    ISBN = b.ISBN,
                    Quantity = b.Quantity,
                    AvailabilityQuantity = b.AvailableQuantity
                })
                .ToListAsync();
        }

        public async Task<List<BookViewModel>> ShowBook()
        {

            return await _db.Books
                .Select(b => new BookViewModel
                {
                    Title = b.Title,
                    ISBN = b.ISBN,
                    Quantity = b.Quantity,
                    AvailabilityQuantity = b.Quantity - b.Borrows.Count()

                })
                .ToListAsync();
        }
    }
}
