using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Data.Models
{
    public class Books
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public int Quantity { get; set; }



        public ICollection<Author> Authors { get; set; }
        public ICollection<Borrow> Borrows { get; set; }

        public int AvailableQuantity => Quantity - (Borrows?.Count ?? 0);
    }
}
