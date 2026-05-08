using Library.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Data.ViewModel
{
    public class BorrowViewModel
    {
        public List<Member> Members { get; set; }
        public List<Books> Books { get; set; }

    }
}
