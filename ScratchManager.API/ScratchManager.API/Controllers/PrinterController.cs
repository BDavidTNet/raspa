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
    public class PrinterController(PrinterService printerService) : ControllerBase
    {
        
        private readonly PrinterService _printerService = printerService;

        [HttpPost]
        [Route("Create")]
        //[JwtAuthorization(Role.Admin, Role.Supervisor)]
        [SwaggerOperation(
            Summary = $"[{Role.Admin}, {Role.Supervisor}]",
            Description = "Crea una nueva impresora en el sistema."
        )]
        public ActionResult<Response<PrinterOutDto>> Create([FromBody] PrinterInDto printerDto)
        {
            var result = _printerService.Create(printerDto);
            return Ok(result);
        }

        [HttpPost]
        [Route("Update")]
        //[JwtAuthorization(Role.Admin, Role.Supervisor)]
        [SwaggerOperation(
            Summary = $"[{Role.Admin}, {Role.Supervisor}]",
            Description = "Actualiza una impresora existente."
        )]
        public ActionResult<Response<PrinterOutDto>> Update([FromBody] PrinterInDto printerDto)
        {
            var result = _printerService.Update(printerDto);
            return Ok(result);
        }

        [HttpGet]
        [Route("GetById/{id}")]
        //[JwtAuthorization(Role.Admin, Role.Supervisor, Role.PrintOperator)]
        [SwaggerOperation(
            Summary = $"[{Role.Admin}, {Role.Supervisor}, {Role.PrintOperator}]",
            Description = "Obtiene una impresora por su Id."
        )]
        public ActionResult<Response<PrinterOutDto>> GetById(int id)
        {
            var result = _printerService.GetById(id);
            return Ok(result);
        }

        [HttpGet]
        [Route("GetAll")]
        //[JwtAuthorization(Role.Admin, Role.Supervisor)]
        [SwaggerOperation(
            Summary = $"[{Role.Admin}, {Role.Supervisor}]",
            Description = "Obtiene todas las impresoras registradas."
        )]
        public ActionResult<Response<IEnumerable<PrinterOutDto>>> GetAll()
        {
            var result = _printerService.GetAll();
            return Ok(result);
        }
    }

}
