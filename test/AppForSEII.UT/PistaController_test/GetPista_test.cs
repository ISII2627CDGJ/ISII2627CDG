using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.PistaDTOs;
using AppForSEII.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace AppForSEII.UT.PistaController_test
{
    public class GetPistas_test : AppForSEII4SqliteUT
    {
        public GetPistas_test()
        {
            var tiposDeporte = new List<TipoDeporte>()
            {
                new TipoDeporte { Id = 1, Nombre = "Fútbol" },
                new TipoDeporte { Id = 2, Nombre = "Tenis" },
                new TipoDeporte { Id = 3, Nombre = "Pádel" }
            };

            var pistas = new List<Pista>()
            {
                new Pista { IdPista = 1, NombrePista = "Pista Futbol", NPersonas = "20", Precio = 30.0, Stock = 1, TipoDeporte = tiposDeporte[0] },
                new Pista { IdPista = 2, NombrePista = "Pista Tenis 1", NPersonas = "4", Precio = 10.0, Stock = 2, TipoDeporte = tiposDeporte[1] },
                new Pista { IdPista = 3, NombrePista = "Pista Pádel 1", NPersonas = "4", Precio = 20.0, Stock = 3, TipoDeporte = tiposDeporte[2] }
            };

            _context.AddRange(tiposDeporte);
            _context.AddRange(pistas);
            _context.SaveChanges();
        }

        [Theory]
        [InlineData(null, null, new[] { 1, 3, 2 })]
        [InlineData("Tenis", null, new[] { 2 })]
        [InlineData(null, "Pádel", new[] { 3 })]
        [InlineData("Futbol", "Tenis", new int[0])]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetPistas_OK_test(string? nombrePista, string? tipoDeporte, int[] expectedIds)
        {
            var allDtos = new Dictionary<int, PistaItemDTO>
            {
                { 1, new PistaItemDTO(1, "Pista Futbol", "20", 30.0, 1, "Fútbol") },
                { 2, new PistaItemDTO(2, "Pista Tenis 1", "4", 10.0, 2, "Tenis") },
                { 3, new PistaItemDTO(3, "Pista Pádel 1", "4", 20.0, 3, "Pádel") }
            };

            var expectedPistas = new List<PistaItemDTO>();
            foreach (var id in expectedIds)
            {
                expectedPistas.Add(allDtos[id]);
            }

            var mockLogger = new Mock<ILogger<PistasController>>();
            var controller = new PistasController(_context, mockLogger.Object);

            var result = await controller.GetPistas(nombrePista, tipoDeporte);

            var actionResult = Assert.IsType<ActionResult<IList<PistaItemDTO>>>(result);
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var actualPistas = Assert.IsAssignableFrom<IList<PistaItemDTO>>(okResult.Value);

            Assert.Equal(expectedPistas, actualPistas);
        }

        [Fact]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetPista_OK_test()
        {
            var mockLogger = new Mock<ILogger<PistasController>>();
            var controller = new PistasController(_context, mockLogger.Object);

            var expectedPista = new PistaDetailDTO(1, "Pista Futbol", "20", 30.0, 1, 1, "Fútbol");

            var result = await controller.GetPista(1);

            var actionResult = Assert.IsType<ActionResult<PistaDetailDTO>>(result);
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var actualPista = Assert.IsType<PistaDetailDTO>(okResult.Value);

            Assert.Equal(expectedPista, actualPista);
        }

        [Fact]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetPista_NotFound_test()
        {
            var mockLogger = new Mock<ILogger<PistasController>>();
            var controller = new PistasController(_context, mockLogger.Object);

            var result = await controller.GetPista(999);

            var actionResult = Assert.IsType<ActionResult<PistaDetailDTO>>(result);
            Assert.IsType<NotFoundResult>(actionResult.Result);
        }
    }
}