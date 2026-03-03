using Microsoft.AspNetCore.Mvc;
using ScratchManager.API.Filters;
using ScratchManager.Application;
using ScratchManager.Application.Shared;
using ScratchManager.Shared.Dtos;
using Swashbuckle.AspNetCore.Annotations;

namespace ScratchManager.API.Controllers
{

    [ValidModel]
    [Route("api/[controller]")]
    public class ClientController(ClientService clientService) : ControllerBase
    {
        
        private readonly ClientService _clientService = clientService;

        [HttpPost]
        [Route("Create")]
        //[JwtAuthorization(Role.Admin, Role.Supervisor)]
        [SwaggerOperation(
            Summary = $"[{Role.Admin}, {Role.Supervisor}]",
            Description = "Crea un nuevo cliente en el sistema."
        )]
        public ActionResult<Response<ClientDto>> Create([FromBody] ClientDto clientDto)
        {
            var result = _clientService.Create(clientDto);
            return Ok(result);
        }

        [HttpPost]
        [Route("Update")]
        //[JwtAuthorization(Role.Admin, Role.Supervisor)]
        [SwaggerOperation(
            Summary = $"[{Role.Admin}, {Role.Supervisor}]",
            Description = "Actualiza un cliente existente."
        )]
        public ActionResult<Response<ClientDto>> Update([FromBody] ClientDto clientDto)
        {
            var result = _clientService.Update(clientDto);
            return Ok(result);
        }

        [HttpGet]
        [Route("GetById/{id}")]
        //[JwtAuthorization(Role.Admin, Role.Supervisor, Role.PrintOperator)]
        [SwaggerOperation(
            Summary = $"[{Role.Admin}, {Role.Supervisor}, {Role.PrintOperator}]",
            Description = "Obtiene un cliente por su Id."
        )]
        public ActionResult<Response<ClientDto>> GetById(int id)
        {
            var result = _clientService.GetById(id);
            return Ok(result);
        }

        [HttpGet]
        [Route("GetAll")]
        //[JwtAuthorization(Role.Admin, Role.Supervisor)]
        [SwaggerOperation(
            Summary = $"[{Role.Admin}, {Role.Supervisor}]",
            Description = "Obtiene todos los clientes registrados."
        )]
        public ActionResult<Response<IEnumerable<ClientDto>>> GetAll()
        {
            var result = _clientService.GetAll();
            return Ok(result);
        }

        [HttpGet]
        [Route("GetActive")]
        //[JwtAuthorization(Role.Admin, Role.Supervisor)]
        [SwaggerOperation(
            Summary = $"[{Role.Admin}, {Role.Supervisor}]",
            Description = "Obtiene todos los clientes activos."
        )]
        public ActionResult<Response<IEnumerable<ClientDto>>> GetActive()
        {
            var result = _clientService.GetActive();
            return Ok(result);
        }
    }

}
