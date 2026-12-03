using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace C__Bascis_Session05
{
    enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }

    internal class Book
    {
        private string password = "secret";

        internal int copiesInStock = 5;

        public string Title;

        public Genre Genre {  get; set; }

    }
}
