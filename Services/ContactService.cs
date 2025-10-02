using Microsoft.EntityFrameworkCore;
using TestTaskForBits.Entities;
using TestTaskForBitsOrchestra.Models;
using TestTaskForBitsOrchestra.Data;

namespace TestTaskForBitsOrchestra.Services
{
    public class ContactService : IContactService
    {
        private readonly ApplicationDbContext _context;

        public ContactService(ApplicationDbContext context)
        {
            _context = context;
        }

        private ContactDto MapToDto(Contact entity)
        {
            return new ContactDto
            {
                Id = entity.Id,
                Name = entity.Name,
                DateOfBirth = entity.DateOfBirth,
                Married = entity.Married,
                Phone = entity.Phone,
                Salary = entity.Salary
            };
        }

        private Contact MapToEntity(ContactDto dto)
        {
            return new Contact
            {
                Id = dto.Id,
                Name = dto.Name,
                DateOfBirth = dto.DateOfBirth,
                Married = dto.Married,
                Phone = dto.Phone,
                Salary = dto.Salary
            };
        }

        public async Task<IEnumerable<ContactDto>> GetAllAsync()
        {
            var entities = await _context.Contacts.ToListAsync();
            return entities.Select(MapToDto).ToList();
        }

        public async Task<ContactDto?> GetByIdAsync(int id)
        {
            var entity = await _context.Contacts.FindAsync(id);
            return entity != null ? MapToDto(entity) : null;
        }

        public async Task AddAsync(ContactDto dto)
        {
            var entity = MapToEntity(dto);
            _context.Contacts.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ContactDto dto)
        {
            var entity = MapToEntity(dto);
            _context.Contacts.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Contacts.FindAsync(id);
            if (entity != null)
            {
                _context.Contacts.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task ImportFromCsvAsync(IEnumerable<ContactDto> contacts)
        {
            var entities = contacts.Select(MapToEntity).ToList();
            await _context.Contacts.AddRangeAsync(entities);
            await _context.SaveChangesAsync();
        }
    }
}
