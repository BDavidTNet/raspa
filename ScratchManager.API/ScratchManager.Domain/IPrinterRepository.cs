using ScratchManager.Shared.Dtos;

namespace ScratchManager.Domain
{
    public interface IPrinterRepository
    {
        public PrinterOutDto Add(PrinterInDto printerDto);

        public PrinterOutDto Update(PrinterInDto printerDto);

        public PrinterOutDto GetById(int id);

        public IEnumerable<PrinterOutDto> GetAll();

        public void ValidateIsActive(int id);
    }
}
