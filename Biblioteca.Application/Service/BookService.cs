using Biblioteca.Application.Contract;
using Biblioteca.Application.Core;
using Biblioteca.Application.Dtos.Book;

namespace Biblioteca.Application.Service
{
    public class BookService : IBookService
    {
        private static List<BookDto> books = new List<BookDto>();

        public ServiceResult GetAll()
        {
            return new ServiceResult
            {
                Success = true,
                Message = "Libros obtenidos correctamente",
                Data = books
            };
        }

        public ServiceResult GetById(int id)
        {
            var book = books.FirstOrDefault(x => x.Id == id);

            if (book == null)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "El libro no existe"
                };
            }

            return new ServiceResult
            {
                Success = true,
                Message = "Libro encontrado",
                Data = book
            };
        }

        public ServiceResult Save(SaveBookDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "El título del libro es requerido"
                };
            }

            if (string.IsNullOrWhiteSpace(dto.Author))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "El autor del libro es requerido"
                };
            }

            if (dto.Year <= 0)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "El año del libro no es válido"
                };
            }

            var book = new BookDto
            {
                Id = books.Count + 1,
                Title = dto.Title,
                Author = dto.Author,
                Isbn = dto.Isbn,
                Year = dto.Year,
                IsAvailable = true
            };

            books.Add(book);

            return new ServiceResult
            {
                Success = true,
                Message = "Libro guardado correctamente",
                Data = book
            };
        }

        public ServiceResult Update(UpdateBookDto dto)
        {
            var book = books.FirstOrDefault(x => x.Id == dto.Id);

            if (book == null)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "El libro no existe"
                };
            }

            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "El título del libro es requerido"
                };
            }

            book.Title = dto.Title;
            book.Author = dto.Author;
            book.Isbn = dto.Isbn;
            book.Year = dto.Year;
            book.IsAvailable = dto.IsAvailable;

            return new ServiceResult
            {
                Success = true,
                Message = "Libro actualizado correctamente",
                Data = book
            };
        }

        public ServiceResult Remove(int id)
        {
            var book = books.FirstOrDefault(x => x.Id == id);

            if (book == null)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "El libro no existe"
                };
            }

            books.Remove(book);

            return new ServiceResult
            {
                Success = true,
                Message = "Libro eliminado correctamente"
            };
        }
    }
}