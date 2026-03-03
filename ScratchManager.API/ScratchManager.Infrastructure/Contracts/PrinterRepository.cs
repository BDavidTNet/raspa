using ScratchManager.Domain;
using ScratchManager.Domain.Exeptions;
using ScratchManager.Infrastructure.Models;
using ScratchManager.Shared.Dtos;
using ScratchManager.Utility;

namespace ScratchManager.Infrastructure.Contracts
{
    public class PrinterRepository(DBContext dbContext, Encryption encryption) : IPrinterRepository
    {
        private readonly DBContext _dbContext = dbContext;
        private readonly Encryption _encryption = encryption;

        public PrinterOutDto Add(PrinterInDto printerDto)
        {
            printerDto.Id = 0;
            ValidatePrinterNameUnique(printerDto.Id, printerDto.Name);

            var printer = MapToPrinter(printerDto);

            _dbContext.Printers.Add(printer);
            _dbContext.SaveChanges();

            return MapToPrinterOutDto(printer);
        }

        public PrinterOutDto Update(PrinterInDto printerDto)
        {
            ValidatePrinterExists(printerDto.Id);
            ValidatePrinterNameUnique(printerDto.Id, printerDto.Name);

            var printer = MapToPrinter(printerDto);

            _dbContext.Printers.Update(printer);
            _dbContext.SaveChanges();

            return MapToPrinterOutDto(printer);
        }

        public PrinterOutDto GetById(int id)
        {
            var printer = _dbContext.Printers.FirstOrDefault(p => p.Id == id)
                ?? throw new Exception400($"No se encontró la impresora con Id {id}.");

            return MapToPrinterOutDto(printer);
        }

        public IEnumerable<PrinterOutDto> GetAll()
        {
            return _dbContext.Printers.ToList().Select(p => MapToPrinterOutDto(p));
        }

        public void ValidateIsActive(int id)
        {
            var printer = _dbContext.Printers.FirstOrDefault(p => p.Id == id) ??
                throw new Exception400($"No se encontró la impresora con Id {id}.");

            if (!printer.IsActive)
                throw new Exception400($"La impresora con Id {id} existe pero no está activo.");
        }


        private void ValidatePrinterNameUnique(int id, string name)
        {
            var exists = _dbContext.Printers.Any(p => p.Name == name && p.Id != id);

            if (exists)
                throw new Exception400($"Ya existe una impresora con el nombre '{name}'.");
        }

        private void ValidatePrinterExists(int id)
        {
            var exists = _dbContext.Printers.Any(p => p.Id == id);
            if (!exists)
                throw new Exception400($"No se encontró la impresora con Id {id}.");
        }

        private Printer MapToPrinter(PrinterInDto dto)
        {
            var printer = new Printer
            {
                Id = dto.Id,
                Name = dto.Name,
                IsActive = dto.IsActive
            };

            var (encPathText, encPathIv) = _encryption.AesEncrypt(dto.SharedFolderPath ?? string.Empty);
            var (encUserText, encUserIv) = _encryption.AesEncrypt(dto.SharedFolderUser ?? string.Empty);
            var (encPassText, encPassIv) = _encryption.AesEncrypt(dto.SharedFolderPassword ?? string.Empty);

            printer.SharedForlderPath = encPathText;
            printer.IvSharedForlderPath = encPathIv;

            printer.SharedFolderUser = encUserText;
            printer.IvSharedFolderUser = encUserIv;

            printer.SharedForderPassword = encPassText;
            printer.IvSharedForderPassword = encPassIv;

            return printer;
        }

        private PrinterOutDto MapToPrinterOutDto(Printer p)
        {
            var dto = new PrinterOutDto
            {
                Id = p.Id,
                Name = p.Name,
                IsActive = p.IsActive
            };

            try
            {
                dto.SharedFolderPath = _encryption.AesDecrypt(p.SharedForlderPath, p.IvSharedForlderPath);
            }
            catch
            {
                dto.SharedFolderPath = string.Empty;
            }

            return dto;
        }

    }
}
