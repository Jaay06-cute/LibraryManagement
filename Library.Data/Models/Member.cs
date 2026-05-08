using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Data.Models
{
    public class Member
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string MemberType { get; set; }

        public ICollection<Borrow> Borrows { get; set; }
    }
}
