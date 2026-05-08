using Library.Data.Context;
using Library.Data.Models;
using LibraryManagement.IViews;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Presenter
{
    public class AuthorAddPresenter
    {

        private  IAddAuthorView _authorView;
        private readonly LibraryDbContext _db;

        public AuthorAddPresenter(LibraryDbContext db)
        {
            _db = db;
        }

        public void SetView(IAddAuthorView view)
        {
            _authorView = view;
        }


        public async Task AddAuthor()
        {
            var authorName = _authorView.AuthorName;
            if (string.IsNullOrWhiteSpace(authorName))
            {
                _authorView.ShowMessage("Author name cannot be empty.");
                return;
            }
            var newAuthor = new Author { Name = authorName };
            _db.Authors.Add(newAuthor);
            await _db.SaveChangesAsync();
        }
    }
}
