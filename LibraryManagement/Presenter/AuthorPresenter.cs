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
    public class AuthorPresenter
    {

        private readonly LibraryDbContext _db;
        

        public AuthorPresenter(LibraryDbContext db)
        {
            _db = db;
           
        }

        public async Task<List<AuthorViewModel>> ShowAuthor()
        {
            return await _db.Authors
                .Select(a => new AuthorViewModel
                {
                    Id = a.Id,
                    Name = a.Name,
                    NumberofBooks = a.Books.Count()
                })
                .ToListAsync();
        }


    }
}
