using Library.Data.Context;
using Library.Data.Models;
using Library.Data.ViewModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Presenter
{
    public class MemberPresenter
    {

        private readonly LibraryDbContext _db;

        public MemberPresenter(LibraryDbContext db)
        {
            _db = db;
        }

        public async Task<List<MemberViewModel>> ShowMember()
        {
            return await Task.Run(() =>
            {
                return _db.Members.Select(m => new MemberViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    MemberType = m.MemberType
                }).ToList();
            });
        }
    }
}
