using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca.Application.Dtos.Book
{
    public class SaveBookDto
    {
        public string Title { get; set; }

        public string Author { get; set; }

        public string Isbn { get; set; }

        public int Year { get; set; }
    }
}
