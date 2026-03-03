using ScratchManager.Application.Shared;
using ScratchManager.Infrastructure.Models;
using ScratchManager.Shared.Dtos;
using ScratchManager.Tests.Services;
using System.Net;
using System.Net.Http.Json;

namespace ScratchManager.Tests
{

    public class ClientTests : BaseTest
    {

        private List<ClientDto> _testClientsDto;
        private List<Client> _testClientsEntities;

        public ClientTests(CustomWebApplicationFactory factory): base(factory)
        {
            _testClientsDto = new List<ClientDto>
            {
                new ClientDto { Name = "ClienteA", Prefix = "AAA", IsActive = true },
                new ClientDto { Name = "ClienteB", Prefix = "BBB", IsActive = true },
                new ClientDto { Name = "ClienteC", Prefix = "CCC", IsActive = false }
            };

            _testClientsEntities = new()
            {
                new Client { Name = "ClienteA", Prefix = "AAA", IsActive = true },
                new Client { Name = "ClienteB", Prefix = "BBB", IsActive = true },
                new Client { Name = "ClienteC", Prefix = "CCC", IsActive = false }
            };
        }

        [Fact]
        public async Task AddOk()
        {
            // Arrange
            var dto = _testClientsDto[0];

            // Act
            var response = await _client.PostAsJsonAsync("/api/Client/Create", dto);

            // Assert API
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<Response<ClientDto>>();

            Assert.True(result!.Success);

            // Assert DB
            var clientInDb = _context.Clients.FirstOrDefault(c => c.Name == dto.Name);
            Assert.NotNull(clientInDb);
            Assert.Equal(dto.Prefix, clientInDb.Prefix);

            // Reporte
            ReportsCollector.Reports.Add(new TestCaseReport
            {
                TestName = nameof(AddOk),
                Url = "/api/Client/Create",
                HttpMethod = "POST",
                Input = dto,
                StatusCode = (int)response.StatusCode,
                Output = result,
                AllAssertionsPassed = true,
                Description = "Debe crear cliente válido con éxito"
            });

        }

        [Fact]
        public async Task AddError_DuplicatePrefixAndName()
        {
            // Arrange: crear cliente en base de datos
            _context.Clients.Add(_testClientsEntities[0]);
            _context.SaveChanges();

            var dtoPrefix = new ClientDto { Name = "OtroCliente", Prefix = "AAA", IsActive = true };

            // Act 1: intentar crear otro cliente con mismo Prefix pero distinto Name
            var responsePrefix = await _client.PostAsJsonAsync("/api/Client/Create", dtoPrefix);

            // Assert 1: debe fallar por prefijo duplicado
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, responsePrefix.StatusCode);
            var resultPrefix = await responsePrefix.Content.ReadFromJsonAsync<Response<ClientDto>>();
            Assert.NotNull(resultPrefix);
            Assert.False(resultPrefix.Success);
            Assert.Contains("prefijo", resultPrefix.Detail![0], StringComparison.OrdinalIgnoreCase);

            // Reporte Act 1
            ReportsCollector.Reports.Add(new TestCaseReport
            {
                TestName = nameof(AddError_DuplicatePrefixAndName) + "_DuplicatePrefix",
                Url = "/api/Client/Create",
                HttpMethod = "POST",
                Input = dtoPrefix,
                StatusCode = (int)responsePrefix.StatusCode,
                Output = resultPrefix,
                AllAssertionsPassed = true, // aquí esperas que falle
                Description = "Debe fallar al crear cliente con prefijo duplicado"
            });

            // Act 2: intentar crear otro cliente con mismo Name pero distinto Prefix
            var dtoName = new ClientDto { Name = "ClienteA", Prefix = "XYZ", IsActive = true };
            var responseName = await _client.PostAsJsonAsync("/api/Client/Create", dtoName);

            // Assert 2: debe fallar por nombre duplicado
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, responseName.StatusCode);
            var resultName = await responseName.Content.ReadFromJsonAsync<Response<ClientDto>>();
            Assert.NotNull(resultName);
            Assert.False(resultName.Success);
            Assert.Contains("nombre", resultName.Detail![0], StringComparison.OrdinalIgnoreCase);

            // Reporte Act 2
            ReportsCollector.Reports.Add(new TestCaseReport
            {
                TestName = nameof(AddError_DuplicatePrefixAndName) + "_DuplicateName",
                Url = "/api/Client/Create",
                HttpMethod = "POST",
                Input = dtoName,
                StatusCode = (int)responseName.StatusCode,
                Output = resultName,
                AllAssertionsPassed = true, // aquí también esperas que falle
                Description = "Debe fallar al crear cliente con nombre duplicado"
            });
        }

        /*[Fact]
        public async Task UpdateAdd()
        {
            // Arrange: crear cliente en base de datos
            var context = GetDbContext();
            context.Clients.Add(_testClientsEntities[0]);
            context.SaveChanges();

            // Act 1: intentar actualizar un cliente existente
            var dto = new ClientDto { Id = 1, Name = "OtroNombre", Prefix = "XXX", IsActive = false };
            var response = await _client.PostAsJsonAsync("/api/Client/Update", dto);

            // Assert API
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<Response<ClientDto>>();
            Assert.True(result!.Success);

            // Assert DB
            var clientInDb = context.Clients.FirstOrDefault(c => c.Id == dto.Id);
            context.Entry(clientInDb).Reload(); //<--- Investigar çómo funciona
            Assert.NotNull(clientInDb);
            // Comentamos la línea de abajo porque se está comparando dos objetos distintos por referencia, no por valores
            //Assert.Equal(dto, Mapper.Map<Client, ClientDto>(clientInDb));
            // Una posible solución sería comparar los valores del dto y del clientInDb
            Assert.Equal(dto.Id, clientInDb.Id);
            Assert.Equal(dto.Name, clientInDb.Name);
            Assert.Equal(dto.Prefix, clientInDb.Prefix);
            Assert.Equal(dto.IsActive, clientInDb.IsActive);

            // Reporte
            ReportsCollector.Reports.Add(new TestCaseReport
            {
                TestName = nameof(UpdateAdd),
                Url = "/api/Client/Update",
                HttpMethod = "POST",
                Input = dto,
                StatusCode = (int)response.StatusCode,
                Output = result,
                AllAssertionsPassed = true,
                Description = "Debe actualizar un cliente correctamente"
            });
        }*/

        /*[Fact]
        public async Task UpdateError_DuplicatePrefixAndName()
        {
            // Arrange: crear cliente en base de datos
            var context = GetDbContext();
            context.Clients.AddRange(_testClientsEntities); //<-- Quitamos el [0] para agregar al test los 3 clientes creados con _testClientsEntities
            context.SaveChanges();

            var dtoPrefix = new ClientDto { Id = 1, Name = "OtroCliente", Prefix = "BBB", IsActive = true };

            // Act 1: intentar actualizar otro cliente con mismo Prefix pero distinto Name
            var responsePrefix = await _client.PostAsJsonAsync("/api/Client/Update", dtoPrefix);

            // Assert 1: debe fallar por prefijo duplicado
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, responsePrefix.StatusCode);
            var resultPrefix = await responsePrefix.Content.ReadFromJsonAsync<Response<ClientDto>>();
            Assert.NotNull(resultPrefix);
            Assert.False(resultPrefix.Success);
            Assert.Contains("prefijo", resultPrefix.Detail![0], StringComparison.OrdinalIgnoreCase);

            // Reporte Act 1
            ReportsCollector.Reports.Add(new TestCaseReport
            {
                TestName = nameof(AddError_DuplicatePrefixAndName) + "_DuplicatePrefix",
                Url = "/api/Client/Update",
                HttpMethod = "POST",
                Input = dtoPrefix,
                StatusCode = (int)responsePrefix.StatusCode,
                Output = resultPrefix,
                AllAssertionsPassed = true, // aquí esperas que falle
                Description = "Debe fallar al actualizar cliente con prefijo duplicado"
            });

            // Act 2: intentar actualizar otro cliente con mismo Name pero distinto Prefix
            var dtoName = new ClientDto { Id = 1, Name = "ClienteB", Prefix = "XYZ", IsActive = true };
            var responseName = await _client.PostAsJsonAsync("/api/Client/Update", dtoName);

            // Assert 2: debe fallar por nombre duplicado
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, responseName.StatusCode);
            var resultName = await responseName.Content.ReadFromJsonAsync<Response<ClientDto>>();
            Assert.NotNull(resultName);
            Assert.False(resultName.Success);
            Assert.Contains("nombre", resultName.Detail![0], StringComparison.OrdinalIgnoreCase);

            // Reporte Act 2
            ReportsCollector.Reports.Add(new TestCaseReport
            {
                TestName = nameof(AddError_DuplicatePrefixAndName) + "_DuplicateName",
                Url = "/api/Client/Update",
                HttpMethod = "POST",
                Input = dtoName,
                StatusCode = (int)responseName.StatusCode,
                Output = resultName,
                AllAssertionsPassed = true, // aquí también esperas que falle
                Description = "Debe fallar al editar cliente con nombre duplicado"
            });
        }*/

        [Fact]
        public async Task GetByIdOk()
        {
            // Arrange
            _context.Clients.AddRange(_testClientsEntities);
            _context.SaveChanges();

            var id = 1;

            // Act
            var response = await _client.GetAsync($"/api/Client/GetById/{id}");
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<Response<ClientDto>>();

            // Assert
            Assert.NotNull(result);
            Assert.True(result!.Success);

            var clientInDb = _context.Clients.Single(c => c.Id == id);
            Assert.Equal(_testClientsEntities[0].Name, clientInDb.Name);

            ReportsCollector.Reports.Add(new TestCaseReport
            {
                TestName = nameof(GetByIdOk),
                Url = $"/api/Client/GetById/{id}",
                HttpMethod = "GET",
                Input = id,
                StatusCode = (int)response.StatusCode,
                Output = result,
                AllAssertionsPassed = true,
                Description = "Debe retornar un cliente existente correctamente"
            });
        }

        [Fact]
        public async Task GetByIdError()
        {
            // Arrange
            _context.Clients.AddRange(_testClientsEntities);
            _context.SaveChanges();

            var id = 4;

            // Act
            var response = await _client.GetAsync($"/api/Client/GetById/{id}");
            var statusCode = (int)response.StatusCode;

            var result = await response.Content.ReadFromJsonAsync<Response<ClientDto>>();

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.NotNull(result);
            Assert.False(response.IsSuccessStatusCode);
            Assert.Null(result.Result);

            // Report
            ReportsCollector.Reports.Add(new TestCaseReport
            {
                TestName = nameof(GetByIdError),
                Url = $"/api/Client/GetById/{id}",
                HttpMethod = "GET",
                Input = id,
                StatusCode = statusCode,
                Output = result,
                AllAssertionsPassed = true,
                Description = "Debe fallar al retornar cliente inexistente"
            });
        }

        [Fact]
        public async Task GetAll()
        {
            // Arrange
            _context.Clients.AddRange(_testClientsEntities);
            _context.SaveChanges();

            // Act
            var response = await _client.GetAsync($"/api/Client/GetAll");
            var statusCode = (int)response.StatusCode;

            var result = await response.Content.ReadFromJsonAsync<Response<List<ClientDto>>>();

            // Assert
            Assert.NotNull(result);
            Assert.True(result!.Success);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            // Report
            ReportsCollector.Reports.Add(new TestCaseReport
            {
                TestName = nameof(GetAll),
                Url = $"/api/Client/GetAll",
                HttpMethod = "GET",
                Input = null,
                StatusCode = statusCode,
                Output = result,
                AllAssertionsPassed = true,
                Description = "Debe retornar todos los clientes existentes"
            });
        }

        [Fact]
        public async Task GetActive()
        {
            // Arrange
            _context.Clients.AddRange(_testClientsEntities);
            _context.SaveChanges();

            // Act
            var response = await _client.GetAsync("/api/Client/GetActive");
            var statusCode = (int)response.StatusCode;

            var result = await response.Content
                .ReadFromJsonAsync<Response<List<ClientDto>>>();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(result);
            Assert.True(result!.Success);
            Assert.NotEmpty(result.Result);

            // Report
            ReportsCollector.Reports.Add(new TestCaseReport
            {
                TestName = nameof(GetActive),
                Url = "/api/Client/GetActive",
                HttpMethod = "GET",
                Input = null,
                StatusCode = statusCode,
                Output = result,
                AllAssertionsPassed = true,
                Description = "Debe retornar todos los clientes activos"
            });

        }

    }

}