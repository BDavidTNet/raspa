using ScratchManager.Domain;
using ScratchManager.Domain.Exeptions;
using ScratchManager.Infrastructure.Models;
using ScratchManager.Shared.Dtos;
using ScratchManager.Utility;

namespace ScratchManager.Infrastructure.Contracts
{
    public class ClientRepository(DBContext dbContext) : IClientRepository
    {

        private readonly DBContext _dbContext = dbContext;

        public ClientDto Add(ClientDto clientDto)
        {
            clientDto.Id = 0;
            ValidateClientUniqueness(clientDto);

            var client = Mapper.Map<ClientDto, Client>(clientDto);
            _dbContext.Clients.Add(client);
            _dbContext.SaveChanges();
            
            return Mapper.Map<Client, ClientDto>(client);
        }

        public ClientDto Update(ClientDto clientDto)
        {
            var client = _dbContext.Clients.FirstOrDefault(c => c.Id == clientDto.Id)
                ?? throw new Exception400($"No se encontró el cliente con Id {clientDto.Id}.");

            ValidateClientUniqueness(clientDto);

            client.Name = clientDto.Name;
            client.Prefix = clientDto.Prefix;
            client.IsActive = clientDto.IsActive;

            _dbContext.SaveChanges();
            return Mapper.Map<Client, ClientDto>(client);
        }

        public ClientDto GetById(int id)
        {
            var client = _dbContext.Clients.FirstOrDefault(c => c.Id == id)
               ?? throw new Exception400($"No se encontró el cliente con Id {id}.");

            return Mapper.Map<Client, ClientDto>(client);
        }

        public IEnumerable<ClientDto> GetAll()
        {
            return _dbContext.Clients.Select(c => new ClientDto 
            {
                Id = c.Id, 
                Name = c.Name, 
                Prefix = c.Prefix, 
                IsActive = c.IsActive 
            });
        }

        public IEnumerable<ClientDto> GetActive()
        {
            return _dbContext.Clients.Where(c => c.IsActive).Select(c => new ClientDto
            {
                Id = c.Id,
                Name = c.Name,
                Prefix = c.Prefix,
                IsActive = c.IsActive
            });
        }

        public void ValidateIsActive(int id)
        {
            var client = _dbContext.Clients.FirstOrDefault(c => c.Id == id)
                ?? throw new Exception400($"No se encontró el cliente con Id {id}.");

            if (!client.IsActive)
                throw new Exception400($"El cliente con Id {id} existe pero no está activo.");
        }


        private void ValidateClientUniqueness(ClientDto client)
        {
            var conflictByName = _dbContext.Clients.Any(c => c.Name == client.Name && c.Id != client.Id);
            var conflictByPrefix = _dbContext.Clients.Any(c => c.Prefix == client.Prefix && c.Id != client.Id);

            if (conflictByName)
                throw new Exception400($"Ya existe un cliente con el nombre '{client.Name}'.");
            if (conflictByPrefix)
                throw new Exception400($"Ya existe un cliente con el prefijo '{client.Prefix}'.");
        }

    }
}
