
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.MaterialDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using AppForSEII.API.Models;

namespace AppForSEII.UT.AlquilerController_test
{
    public class PostAlquilarMaterial_test : AppForSEII4SqliteUT
    {
        // Datos comunes para las pruebas
        private const string _email = "elena@uclm.es";
        private const string _metodoPago = "Tarjeta";


        // Constructor de la clase de pruebas
        public PostAlquilarMaterial_test()
        {
            var tipoMaterial = new TipoMaterial
            {
                NombreTipoMaterial = "Balones"
            };

            var tipoDeporte = new TipoDeporte
            {
                NombreTipoDeporte = "Futbol"
            };

            var material = new Material
            {
                Nombre = "Balon de futbol",
                Cantidad = 10,
                Precio = 15,
                TipoMaterial = tipoMaterial,
                TipoDeporte = tipoDeporte
            };

            _context.Add(tipoMaterial);
            _context.Add(tipoDeporte);
            _context.Add(material);
            var usuario = new ApplicationUser(
                "1", "Elena", "Navarro", _email,
                "12345678Z", 25, "Mujer")
            {
                PhoneNumber = "600123456"
            };

            _context.ApplicationUsers.Add(usuario);
            _context.SaveChanges();
        }

        // Casos de prueba que deben producir errores
        public static IEnumerable<object[]> TestCasesFor_PostAlquilarMaterial()
        {
            // Caso 1: alquiler sin materiales
            var alquilerSinMateriales = new AlquilerForCreateDTO
            {
                Email = _email,
                FechaAlquiler = DateTime.Today.AddDays(1),
                MetodoPago = _metodoPago,
                MaterialesAlquilados = new List<MaterialAlquiladoItemDTO>()
            };

            // Caso 2: fecha anterior a hoy
            var alquilerFechaIncorrecta = new AlquilerForCreateDTO
            {
                Email = _email,
                FechaAlquiler = DateTime.Today.AddDays(-1),
                MetodoPago = _metodoPago,
                MaterialesAlquilados = new List<MaterialAlquiladoItemDTO>()
            };

            // Caso 3: el usuario no está registrado
            var alquilerUsuarioNoExiste = new AlquilerForCreateDTO
            {
                Email = "noexiste@uclm.es",
                FechaAlquiler = DateTime.Today.AddDays(1),
                MetodoPago = _metodoPago,
                MaterialesAlquilados = new List<MaterialAlquiladoItemDTO>
                {
                    new MaterialAlquiladoItemDTO(1, "Balon de futbol", "Balones", "Futbol", 1, 5.00m)
                }
            };
            // Caso 4: cantidad igual a cero
            var alquilerCantidadIncorrecta = new AlquilerForCreateDTO
            {
                Email = _email,
                FechaAlquiler = DateTime.Today.AddDays(1),
                MetodoPago = _metodoPago,
                MaterialesAlquilados = new List<MaterialAlquiladoItemDTO>
                {
                    new MaterialAlquiladoItemDTO(1, "Balon de futbol", "Balones", "Futbol", 0, 15m)
                }
            };

            // Caso 5: materiales repetidos
            var alquilerMaterialRepetido = new AlquilerForCreateDTO
            {
                Email = _email,
                FechaAlquiler = DateTime.Today.AddDays(1),
                MetodoPago = _metodoPago,
                MaterialesAlquilados = new List<MaterialAlquiladoItemDTO>
                {
                    new MaterialAlquiladoItemDTO(1, "Balon de futbol", "Balones", "Futbol", 1, 15m),
                    new MaterialAlquiladoItemDTO(1, "Balon de futbol", "Balones", "Futbol", 1, 15m)
                }
            };

            // Caso 6: material inexistente
            var alquilerMaterialNoExiste = new AlquilerForCreateDTO
            {
                Email = _email,
                FechaAlquiler = DateTime.Today.AddDays(1),
                MetodoPago = _metodoPago,
                MaterialesAlquilados = new List<MaterialAlquiladoItemDTO>
                {
                    new MaterialAlquiladoItemDTO(999, "Material inexistente", "Balones", "Futbol", 1, 15m)
                }
            };

            // Caso 7: cantidad superior a la disponible
            var alquilerCantidadSuperior = new AlquilerForCreateDTO
            {
                Email = _email,
                FechaAlquiler = DateTime.Today.AddDays(1),
                MetodoPago = _metodoPago,
                MaterialesAlquilados = new List<MaterialAlquiladoItemDTO>
                {
                    new MaterialAlquiladoItemDTO(1, "Balon de futbol", "Balones", "Futbol", 11, 15m)
                }
            };

            // Caso 8: lista de materiales nula
            var alquilerMaterialesNulos = new AlquilerForCreateDTO
            {
                Email = _email,
                FechaAlquiler = DateTime.Today.AddDays(1),
                MetodoPago = _metodoPago,
                MaterialesAlquilados = null!
            };

            var allTests = new List<object[]>
            {
                new object[]
                {
                    alquilerSinMateriales,
                    "Debe seleccionar al menos un material."
                },
                new object[]
                {
                    alquilerFechaIncorrecta,
                    "La fecha del alquiler no puede ser anterior a hoy."
                },
                new object[]
                {
                    alquilerUsuarioNoExiste,
                    "El usuario con email 'noexiste@uclm.es'"
                },
                new object[]
                {
                    alquilerCantidadIncorrecta,
                    "La cantidad debe ser mayor que cero."
                },
                new object[]
                {
                    alquilerMaterialRepetido,
                    "No se puede seleccionar el mismo material varias veces."
                },
                new object[]
                {
                    alquilerMaterialNoExiste,
                    "El material con ID 999 no existe."
                },
                new object[]
                {
                    alquilerCantidadSuperior,
                    "No hay suficientes unidades del material Balon de futbol."
                },
                new object[]
                {
                    alquilerMaterialesNulos,
                    "Debe seleccionar al menos un material."
                }
            };

            return allTests;
        }

        [Theory]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        [MemberData(nameof(TestCasesFor_PostAlquilarMaterial))]
        public async Task PostAlquilarMaterial_Error_test(
            AlquilerForCreateDTO alquilerDTO,
            string errorExpected)
        {
            // Arrange
            var mock = new Mock<ILogger<AlquilerController>>();

            ILogger<AlquilerController> logger = mock.Object;

            var controller = new AlquilerController(
                _context,
                logger
            );

            // Act
            var result = await controller.PostAlquilarMaterial(
                alquilerDTO
            );

            // Assert
            var badRequestResult =
                Assert.IsType<BadRequestObjectResult>(result);

            var problemDetails =
                Assert.IsType<ValidationProblemDetails>(
                    badRequestResult.Value
                );

            var errores = problemDetails.Errors
                .SelectMany(e => e.Value)
                .Where(e => e != null);

            Assert.Contains(
                errores,
                error => error!.StartsWith(errorExpected)
            );
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task PostAlquilarMaterial_Correcto_test()
        {
            // Arrange
            var mock = new Mock<ILogger<AlquilerController>>();
            var controller = new AlquilerController(
                _context,
                mock.Object
            );

            var alquilerDTO = new AlquilerForCreateDTO
            {
                Email = _email,
                FechaAlquiler = DateTime.Today.AddDays(1),
                MetodoPago = _metodoPago,
                MaterialesAlquilados = new List<MaterialAlquiladoItemDTO>
                {
                    new MaterialAlquiladoItemDTO(
                        1, "Balon de futbol", "Balones",
                        "Futbol", 2, 15m)
                }
            };

            // Act
            var result = await controller.PostAlquilarMaterial(
                alquilerDTO
            );

            // Assert
            var createdResult =
                Assert.IsType<CreatedAtActionResult>(result);

            var alquilerCreado =
                Assert.IsType<AlquilerDetailDTO>(createdResult.Value);

            Assert.Equal(30m, alquilerCreado.PrecioTotal);
            Assert.Equal(_email, alquilerCreado.Email);
            Assert.Equal(_metodoPago, alquilerCreado.MetodoPago);
            Assert.Single(alquilerCreado.MaterialesAlquilados);
            Assert.Equal(2, alquilerCreado.MaterialesAlquilados.First().Cantidad);

            Assert.Single(_context.Alquileres);
        }
    }
}
