using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogueOfBooks
{
    internal class Book
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string Publisher { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }

        public bool IsBorrowed { get; set; } = false;
        public bool IsReserved { get; set; } = false;

        public DateTime BorrowDate { get; set; }

        public Book()
        {
            IsBorrowed = false;
            IsReserved = false;
        }
    }
}
