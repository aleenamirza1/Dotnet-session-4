using System.Collections.Generic;
using System.Threading.Tasks;
using BookStore.DTOs;

namespace BookStore.Services
{
    public interface IBookService
    {
        Task<List<BookResponseDto>> GetAllAsync(string? author = null, int page = 1, int pageSize = 10);
        Task<BookResponseDto> GetByIdAsync(int id);
        Task<BookResponseDto> CreateAsync(BookCreateDto bookDto);
        Task<BookResponseDto> UpdateAsync(BookUpdateDto bookDto);
        Task<bool> DeleteAsync(int id);
    }
}