using System;
using System.Collections.Generic;
using System.Text;

using Biblioteca.Application.Dtos;

namespace Biblioteca.Application.Dtos.Book
{
    public class UpdateBookDto : DtoBase
    {
        public string Title { get; set; }

        public string Author { get; set; }

        public string Isbn { get; set; }

        public int Year { get; set; }

        public bool IsAvailable { get; set; }
    }
}