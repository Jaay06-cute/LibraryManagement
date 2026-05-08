using Library.Data.Context;
using Library.Data.Models;
using LibraryManagement.IViews;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Presenter
{
    public class MemberAddPresenter
    {

        private readonly LibraryDbContext _db;
        private IAddMemberViews _memberView;

        public MemberAddPresenter( LibraryDbContext db)
        {
            _db = db;
        }
        public void SetView(IAddMemberViews view)
        {
            _memberView = view;
        }

        

        public async Task AddMember()
        {
            var authorName = _memberView.MemberName;
            var memberType = _memberView.MemberType;
            if (string.IsNullOrWhiteSpace(authorName))
            {
                _memberView.ShowMessage("Author name cannot be empty.");
                return;
            }
            var newMember = new Member { Name = authorName, MemberType = memberType };
            _db.Members.Add(newMember);
            await _db.SaveChangesAsync();
        }
    }
}
