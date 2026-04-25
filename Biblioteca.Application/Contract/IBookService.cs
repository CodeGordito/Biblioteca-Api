using Biblioteca.Application.Core;
using Biblioteca.Application.Dtos.Book;

namespace Biblioteca.Application.Contract
{
    public interface IBookService
    {
        ServiceResult GetAll();

        ServiceResult GetById(int id);

        ServiceResult Save(SaveBookDto dto);

        ServiceResult Update(UpdateBookDto dto);

        ServiceResult Remove(int id);
    }
}