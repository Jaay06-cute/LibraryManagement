using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.IViews
{
    public interface IAddAuthorView
    {

        string AuthorName { get; }

        void ShowMessage(string message);
    }
}
