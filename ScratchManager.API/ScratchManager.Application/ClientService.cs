using ScratchManager.Application.Shared;
using ScratchManager.Domain;
using ScratchManager.Shared.Dtos;

namespace ScratchManager.Application
{

    public class ClientService(IClientRepository clientRepository)
    {
        
        private readonly IClientRepository _clientRepository = clientRepository;

        public Response<ClientDto> Create(ClientDto clientDto)
        {
            var created = _clientRepository.Add(clientDto);

            return new Response<ClientDto>
            {
                Success = true,
                Message = "Cliente creado correctamente",
                Detail = [$"Se ha creado el cliente {created.Name} con prefijo {created.Prefix}."],
                Result = created
            };
        }

        public Response<ClientDto> Update(ClientDto clientDto)
        {
            var updated = _clientRepository.Update(clientDto);

            return new Response<ClientDto>
            {
                Success = true,
                Message = "Cliente actualizado correctamente",
                Detail = [$"Se ha actualizado el cliente {updated.Name} con prefijo {updated.Prefix}."],
                Result = updated
            };
        }

        public Response<ClientDto> GetById(int id)
        {
            var client = _clientRepository.GetById(id);

            return new Response<ClientDto>
            {
                Success = true,
                Message = "Cliente encontrado",
                Detail = [$"Cliente {client.Name} con prefijo {client.Prefix}."],
                Result = client
            };
        }

        public Response<IEnumerable<ClientDto>> GetAll()
        {
            var clients = _clientRepository.GetAll();

            return new Response<IEnumerable<ClientDto>>
            {
                Success = true,
                Message = "Listado de clientes",
                Detail = [$"Se encontraron {clients.Count()} clientes en total."],
                Result = clients
            };
        }

        public Response<IEnumerable<ClientDto>> GetActive()
        {
            var clients = _clientRepository.GetActive();

            return new Response<IEnumerable<ClientDto>>
            {
                Success = true,
                Message = "Listado de clientes activos",
                Detail = [$"Se encontraron {clients.Count()} clientes activos."],
                Result = clients
            };
        }

        public Response<bool> ValidateClientIsActive(int id)
        {
            _clientRepository.ValidateIsActive(id);

            return new Response<bool>
            {
                Success = true,
                Message = "Cliente válido y activo",
                Detail = [$"El cliente con Id {id} existe y está activo."],
                Result = true
            };
        }

    }

}
