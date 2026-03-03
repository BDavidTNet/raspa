using ScratchManager.Shared.Dtos;

namespace ScratchManager.Domain
{
    public interface IClientRepository
    {

        public ClientDto Add(ClientDto clientDto);

        public ClientDto Update(ClientDto clientDto);

        public ClientDto GetById(int id);

        public IEnumerable<ClientDto> GetAll();

        public IEnumerable<ClientDto> GetActive();

        public void ValidateIsActive(int id);

    }

}
