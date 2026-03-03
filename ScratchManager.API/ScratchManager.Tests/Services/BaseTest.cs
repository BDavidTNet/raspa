using Microsoft.Extensions.DependencyInjection;
using ScratchManager.Infrastructure.Models;

namespace ScratchManager.Tests.Services
{

    [Collection("Report Collection")]
    public abstract class BaseTest : IClassFixture<CustomWebApplicationFactory>
    {
        protected readonly CustomWebApplicationFactory _factory;
        protected readonly HttpClient _client;
        protected readonly DBContext _context;

        public BaseTest(CustomWebApplicationFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();

            // Crear un contexto global
            _context = _factory.Services.CreateScope().ServiceProvider.GetRequiredService<DBContext>();

            // Limpiar base antes de cada prueba
            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();
        }

    }

}
