using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Data.Models
{
    public class Borrow
    {
        public int Id { get; set; }

        public int MemberId { get; set; }
        public Member Member { get; set; }

        public int BookId { get; set; }
        public Books Book { get; set; }

        public DateTime BorrowDate { get; set; } = DateTime.Now;
    }
}
