using Library.Data.Context;
using Library.Data.Models;
using LibraryManagement.IViews;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Presenter
{
    public class BookAddPresenter
    {

        private readonly LibraryDbContext _db;
        private IAddBookView _bookView;

        public BookAddPresenter(LibraryDbContext db)
        {
            _db = db;
        }
        public void SetView(IAddBookView view)
        {
            _bookView = view;
        }

        public async Task < List < Author >> ShowAuthor()
        {
            return await Task.Run(() =>
              {
                return _db.Authors.ToList();
            });
        }


        public async Task AddBook()
        {
            var Title = _bookView.Title;
            var ISBN = _bookView.ISBN;
            int Quantity = _bookView.Quantity;


            _bookView.ShowMessage(
                 $"DEBUG VALUES:\n" +
                 $"Title: '{Title}'\n" +
                 $"ISBN: '{ISBN}'\n" +
                 $"Quantity: {Quantity}\n" +
                 $"Selected Authors: {_bookView.SelectedAuthor.Count}"
             );

            if (string.IsNullOrWhiteSpace(Title) || string.IsNullOrWhiteSpace(ISBN) || Quantity <= 0 || _bookView.SelectedAuthor.Count == 0)
             {
                    _bookView.ShowMessage("Please complete all fields.");
                    return;
            }

            var authorIds = _bookView.SelectedAuthor.Select(a => a.Id).ToList();

            var authorsFromDb = await _db.Authors
            .Where(a => authorIds.Contains(a.Id))
            .ToListAsync<Author>();




            Books book = new Books { Title = Title, ISBN = ISBN, Quantity = Quantity, Authors = authorsFromDb };
            
            await _db.Books.AddAsync(book);
            await _db.SaveChangesAsync();
        }
    }
}
