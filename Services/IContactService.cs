using TestTaskForBitsOrchestra.Models;

namespace TestTaskForBitsOrchestra.Services
{
    public interface IContactService
    {
        Task<IEnumerable<ContactDto>> GetAllAsync();
        Task<ContactDto?> GetByIdAsync(int id);
        Task AddAsync(ContactDto dto);
        Task UpdateAsync(ContactDto dto);
        Task DeleteAsync(int id);
        Task ImportFromCsvAsync(IEnumerable<ContactDto> contacts);
    }
}
