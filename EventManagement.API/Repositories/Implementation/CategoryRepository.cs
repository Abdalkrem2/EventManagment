using EventManagement.API.Data;
using EventManagement.API.Models;
using EventManagement.API.Repositories.Interfaces;

namespace EventManagement.API.Repositories.Implementation
{
    public class CategoryRepository : BaseRepository<Category, int>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
