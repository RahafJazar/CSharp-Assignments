using System;
using System.Collections.Generic;
using System.Text;
using assignment4.Enums;
namespace assignment4
{
    internal class Book

    {
        private string? Password { get; set; }
        internal int CopiesInStock { get; set; } = 5;
        public string ?Title { get; set; }
        public Genre? genre { get; set; } = Genre.Science;
    }
     
}
