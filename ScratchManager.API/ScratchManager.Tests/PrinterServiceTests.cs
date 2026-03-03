using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ScratchManager.Application.Shared;
using ScratchManager.Infrastructure.Models;
using ScratchManager.Shared.Dtos;
using ScratchManager.Tests.Services;
using System.Net.Http.Json;

namespace ScratchManager.Tests
{
    [Collection("Report Collection")]
    public class PrinterServiceTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;
        private readonly CustomWebApplicationFactory _factory;
        protected readonly DBContext _context;

        public PrinterServiceTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();

            // Crear un contexto global
            _context = _factory.Services.CreateScope().ServiceProvider.GetRequiredService<DBContext>();

            // Limpiar base antes de cada prueba
            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();
        }

        // Listado de impresoras de prueba
        private readonly List<PrinterInDto> _testPrintersDto = new()
        {
            new PrinterInDto
            {
                Id = 0,
                Name = "P1",
                SharedFolderPath = "\\\\desktop\\printers1",
                SharedFolderUser = "Kevin.leon",
                SharedFolderPassword = "Password1",
                IsActive = true
            },
            new PrinterInDto
            {
                Id = 0,
                Name = "P2",
                SharedFolderPath = "\\\\desktop\\printers2",
                SharedFolderUser = "Kevin.leon",
                SharedFolderPassword = "Password2",
                IsActive = true
            },
            new PrinterInDto
            {
                Id = 0,
                Name = "P3",
                SharedFolderPath = "\\\\desktop\\printers3",
                SharedFolderUser = "Kevin.leon",
                SharedFolderPassword = "Password3",
                IsActive = false
            }
        };


        // Listado de impresoras de prueba
        private readonly List<Printer> _testPrintersEntities = new()
        {
            new Printer
            {
                Id = 0,
                Name = "P1",
                SharedForlderPath = "\\\\desktop\\printers1",
                SharedFolderUser = "Kevin.leon",
                SharedForderPassword = "Password1",
                IvSharedForlderPath = "\\\\desktop\\printers1",
                IvSharedFolderUser = "Kevin.leon",
                IvSharedForderPassword = "Password1",
                IsActive = true
            },
            new Printer
            {
                Id = 0,
                Name = "P2",
                SharedForlderPath = "\\\\desktop\\printers2",
                SharedFolderUser = "Kevin.leon",
                SharedForderPassword = "Password2",
                IvSharedForlderPath = "\\\\desktop\\printers2",
                IvSharedFolderUser = "Kevin.leon",
                IvSharedForderPassword = "Password2",
                IsActive = true
            },
            new Printer
            {
                Id = 0,
                Name = "P3",
                SharedForlderPath = "\\\\desktop\\printers3",
                SharedFolderUser = "Kevin.leon",
                SharedForderPassword = "Password3",
                IvSharedForlderPath = "\\\\desktop\\printers3",
                IvSharedFolderUser = "Kevin.leon",
                IvSharedForderPassword = "Password3",
                IsActive = false
            }
        };

        private DBContext GetDbContext()
        {
            var scope = _factory.Services.CreateScope();
            return scope.ServiceProvider.GetRequiredService<DBContext>();
        }

        [Fact]
        public async Task AddOk()
        {
            // Arrange
            var dto = _testPrintersDto[0];

            // Act 
            var response = await _client.PostAsJsonAsync("/api/Printer/Create", dto);

            // Assert API
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<Response<PrinterOutDto>>();

            Assert.True(result!.Success);

            // Assert DB
            var context = GetDbContext();
            var printInDb = context.Printers.SingleOrDefault(p => p.Name == dto.Name);
            Assert.NotNull(printInDb);
            Assert.Equal(dto.Name, printInDb.Name);

            // Reporte
            ReportsCollector.Reports.Add(new TestCaseReport
            {
                TestName = nameof(AddOk),
                Url = "/api/Printer/Create",
                HttpMethod = "POST",
                Input = dto,
                StatusCode = (int)response.StatusCode,
                Output = result,
                AllAssertionsPassed = true,
                Description = "Debe crear una impresora válida con éxito"
            });
        }

        [Fact]
        public async Task AddError_DuplicateName()
        {
            // Arrange: crear impresora en base de datos
            var context = GetDbContext();
            context.Printers.Add(_testPrintersEntities[0]);
            context.SaveChanges();

            var dtoName = new PrinterInDto { Name = "P1", SharedFolderPath = "\\\\desktop\\printers1", SharedFolderUser = "Kevin.leon", SharedFolderPassword = "Password1" };

            // Act: intentar crear otra impresora con mismo Name
            var responseName = await _client.PostAsJsonAsync("/api/Printer/Create", dtoName);

            // Assert: debe fallar por nombre duplicado
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, responseName.StatusCode);
            var resultName = await responseName.Content.ReadFromJsonAsync<Response<PrinterOutDto>>();
            Assert.NotNull(resultName);
            Assert.False(resultName.Success);
            Assert.Contains("nombre", resultName.Detail![0], StringComparison.OrdinalIgnoreCase);

            // Reporte Act 
            ReportsCollector.Reports.Add(new TestCaseReport
            {
                TestName = nameof(AddError_DuplicateName),
                Url = "/api/Print/Create",
                HttpMethod = "POST",
                Input = dtoName,
                StatusCode = (int)responseName.StatusCode,
                Output = resultName,
                AllAssertionsPassed = true, // aquí esperas que falle
                Description = "Debe fallar al crear una impresora con nombre duplicado"
            });

        }

        /*[Fact]
        public async Task AddError_InvalidPath()
        {
            var context = GetDbContext();
            context.Printers.Add(_testPrintersEntities[0]);
            context.SaveChanges();

            var dtoPath = new PrinterInDto
            {
                Name = "P4",
                SharedFolderPath = "29112005",
                SharedFolderUser = "Kevin.leon",
                SharedFolderPassword = "Password4"
            };

            // Act
            var responsePath =
                await _client.PostAsJsonAsync("/api/Printer/Create", dtoPath);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, responsePath.StatusCode);

            // Assert body
            var resultPath =
                await responsePath.Content.ReadFromJsonAsync<Response<PrinterOutDto>>();

            Assert.NotNull(resultPath);
            Assert.False(resultPath.Success);
            Assert.Null(resultPath.Result);
            Assert.Equal("Solicitud incorrecta", resultPath.Message);
            Assert.Contains("SharedFolderPath inválido", resultPath.Detail![0]);

            // Reporte
            ReportsCollector.Reports.Add(new TestCaseReport
            {
                TestName = nameof(AddError_InvalidPath),
                Url = "/api/Printer/Create",
                HttpMethod = "POST",
                Input = dtoPath,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Output = resultPath,
                AllAssertionsPassed = true,
                Description = "Debe fallar cuando el SharedFolderPath es inválido"
            });

        }*/

        [Fact]
        public async Task UpdateOk()
        {
            // Arrange: crear impresora en base de datos
            var context = GetDbContext();
            context.Printers.Add(_testPrintersEntities[0]);
            context.SaveChanges();

            // Act 1: intentar actualizar una impresora existente
            var dto = new PrinterInDto { Id = 1, Name = "P4", SharedFolderPath = "\\\\desktop\\printers1", SharedFolderUser = "Kevin.leon", SharedFolderPassword = "Password4", IsActive = false };
            var response = await _client.PostAsJsonAsync("/api/Printer/Update", dto);

            // Assert API
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<Response<PrinterOutDto>>();
            Assert.True(result!.Success);

            // Assert DB
            var printerInDb = context.Printers.FirstOrDefault(p => p.Id == dto.Id);
            context.Entry(printerInDb).Reload();
            Assert.NotNull(printerInDb);
            Assert.Equal(dto.Id, printerInDb.Id);
            Assert.Equal(dto.Name, printerInDb.Name);
            //Assert.Equal(dto.SharedFolderUser, printerInDb.SharedFolderUser);
            //Assert.Equal(dto.SharedFolderPassword, printerInDb.SharedForderPassword);
            //Assert.Equal(dto.SharedFolderPath, printerInDb.IvSharedForlderPath);
            Assert.Equal(dto.IsActive, printerInDb.IsActive);

            // Reporte
            ReportsCollector.Reports.Add(new TestCaseReport
            {
                TestName = nameof(UpdateOk),
                Url = "/api/Printer/Update",
                HttpMethod = "POST",
                Input = dto,
                StatusCode = (int)response.StatusCode,
                Output = result,
                AllAssertionsPassed = true,
                Description = "Debe actualizar una impresora correctamente"
            });
        }

        [Fact]
        public async Task UpdateError_Name()
        {
            // Arrange: crear cliente en base de datos
            var context = GetDbContext();
            context.Printers.AddRange(_testPrintersEntities);
            context.SaveChanges();

            var dtoName = new PrinterInDto { Id = 1, Name = "P3", SharedFolderPath = "\\\\desktop\\printers1", SharedFolderUser = "Kevin.leon", SharedFolderPassword = "Password4", IsActive = true };

            // Act 1: intentar actualizar otra impresora con mismo Name
            var responseName = await _client.PostAsJsonAsync("/api/Printer/Update", dtoName);

            // Assert 1: debe fallar por nombre duplicado
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, responseName.StatusCode);
            var resultName = await responseName.Content.ReadFromJsonAsync<Response<PrinterOutDto>>();
            Assert.NotNull(resultName);
            Assert.False(resultName.Success);
            Assert.Contains("nombre", resultName.Detail![0], StringComparison.OrdinalIgnoreCase);

            // Reporte Act 1
            ReportsCollector.Reports.Add(new TestCaseReport
            {
                TestName = nameof(AddError_DuplicateName),
                Url = "/api/Printer/Update",
                HttpMethod = "POST",
                Input = dtoName,
                StatusCode = (int)responseName.StatusCode,
                Output = resultName,
                AllAssertionsPassed = true,
                Description = "Debe fallar al actualizar una impresora con nombre duplicado"
            });

        }

    }

}