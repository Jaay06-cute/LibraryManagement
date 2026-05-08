using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Data.ViewModel
{
    public class BookViewModel
    {
        public string Title { get; set; }
        public string ISBN { get; set; }
        public int Quantity { get; set; }
        public int AvailabilityQuantity { get; set; }
    }
}
