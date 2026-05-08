using Library.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.IViews
{
    public interface IAddBookView
    {


        public string Title { get; }
        public string ISBN { get;  }
        public int Quantity { get; }
        List<Author> SelectedAuthor { get;  }
        void ShowMessage(string message);
    }
}
