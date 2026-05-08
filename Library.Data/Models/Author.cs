using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Data.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<Books> Books { get; set; }

        public int BookCount => Books?.Count ?? 0;
    }

}
