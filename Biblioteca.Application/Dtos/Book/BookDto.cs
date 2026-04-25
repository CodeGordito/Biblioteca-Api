using System;
using Biblioteca.Application.Dtos;

namespace Biblioteca.Application.Dtos.Book
{
    public class BookDto : DtoBase
    {
        public string Title { get; set; }

        public string Author { get; set; }

        public string Isbn { get; set; }

        public int Year { get; set; }

        public bool IsAvailable { get; set; }
    }
}