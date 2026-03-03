using ScratchManager.Application.Shared;
using ScratchManager.Domain;
using ScratchManager.Shared.Dtos;

namespace ScratchManager.Application
{
    public class PrinterService(IPrinterRepository printerRepository)
    {
        private readonly IPrinterRepository _printerRepository = printerRepository;

        public Response<PrinterOutDto> Create(PrinterInDto printerDto)
        {
            var created = _printerRepository.Add(printerDto);
            return new Response<PrinterOutDto>
            {
                Success = true,
                Message = "Impresora creada correctamente",
                Detail = [$"Se ha creado la impresora {created.Name} con Id {created.Id}."],
                Result = created
            };
        }

        public Response<PrinterOutDto> Update(PrinterInDto printerDto)
        {
            var updated = _printerRepository.Update(printerDto);
            return new Response<PrinterOutDto>
            {
                Success = true,
                Message = "Impresora actualizada correctamente",
                Detail = [$"Se ha actualizado la impresora {updated.Name} con Id {updated.Id}."],
                Result = updated
            };
        }

        public Response<PrinterOutDto> GetById(int id)
        {
            var printer = _printerRepository.GetById(id);
            return new Response<PrinterOutDto>
            {
                Success = true,
                Message = "Impresora encontrada",
                Detail = [$"Impresora {printer.Name} encontrada."],
                Result = printer
            };
        }

        public Response<IEnumerable<PrinterOutDto>> GetAll()
        {
            var printers = _printerRepository.GetAll();
            return new Response<IEnumerable<PrinterOutDto>>
            {
                Success = true,
                Message = "Listado de impresoras",
                Detail = [$"Se encontraron {printers.Count()} impresoras en total."],
                Result = printers
            };
        }

    }
}
