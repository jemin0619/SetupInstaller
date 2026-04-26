using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SetupInstaller.Application.IOMap;
using SetupInstaller.Application.UseCases;
using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using Xunit;

namespace SetupInstaller.Tests.IOMap;

public class LoadIOMapUseCaseTests
{
    private static SheetReadingSchema MakeSchema(string sheetName = "Sheet1")
        => new SheetReadingSchema(sheetName, new[]
        {
            new ColumnDefinition(1, "Type"),
            new ColumnDefinition(2, "Value")
        });

    private static RawRow MakeRow(string type = "IO", string value = "1")
        => new RawRow(new Dictionary<string, string> { ["Type"] = type, ["Value"] = value });

    [Fact]
    public async Task ExecuteAsync_TypeA_ReturnsIOMapA()
    {
        var schema = MakeSchema();
        var row = MakeRow();
        var expectedMap = new IOMapA(Array.Empty<AnalogDataA>(), Array.Empty<IODataA>());

        var schemaRepo = new Mock<ISheetSchemaRepository>();
        schemaRepo
            .Setup(r => r.GetSchemasAsync(IOMapType.A, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { schema });

        var excelReader = new Mock<IExcelReader>();
        excelReader
            .Setup(r => r.Read(It.IsAny<string>(), schema))
            .Returns(new[] { row });

        var transformerA = new Mock<IRawDataTransformer<IOMapA>>();
        transformerA
            .Setup(t => t.Transform(It.IsAny<IReadOnlyList<RawRow>>()))
            .Returns(expectedMap);

        var factory = new IOMapFactory(
            transformerA.Object,
            new Mock<IRawDataTransformer<IOMapB>>().Object,
            new Mock<IRawDataTransformer<IOMapC>>().Object);

        var useCase = new LoadIOMapUseCase(
            schemaRepo.Object,
            excelReader.Object,
            factory,
            NullLogger<LoadIOMapUseCase>.Instance);

        var spec = new Specification { ModelType = "TypeA" };
        var result = await useCase.ExecuteAsync("test.xlsx", spec);

        result.Should().BeSameAs(expectedMap);
        excelReader.Verify(r => r.Read("test.xlsx", schema), Times.Once);
        transformerA.Verify(t => t.Transform(It.Is<IReadOnlyList<RawRow>>(rows => rows.Count == 1)), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_MultipleSchemas_ConcatenatesRows()
    {
        var schema1 = MakeSchema("Sheet1");
        var schema2 = MakeSchema("Sheet2");
        var row1 = MakeRow("IO", "1");
        var row2 = MakeRow("Analog", "2");

        var schemaRepo = new Mock<ISheetSchemaRepository>();
        schemaRepo
            .Setup(r => r.GetSchemasAsync(IOMapType.A, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { schema1, schema2 });

        var excelReader = new Mock<IExcelReader>();
        excelReader.Setup(r => r.Read(It.IsAny<string>(), schema1)).Returns(new[] { row1 });
        excelReader.Setup(r => r.Read(It.IsAny<string>(), schema2)).Returns(new[] { row2 });

        var capturedRows = (IReadOnlyList<RawRow>?)null;
        var transformerA = new Mock<IRawDataTransformer<IOMapA>>();
        transformerA
            .Setup(t => t.Transform(It.IsAny<IReadOnlyList<RawRow>>()))
            .Callback<IReadOnlyList<RawRow>>(rows => capturedRows = rows)
            .Returns(new IOMapA(Array.Empty<AnalogDataA>(), Array.Empty<IODataA>()));

        var factory = new IOMapFactory(
            transformerA.Object,
            new Mock<IRawDataTransformer<IOMapB>>().Object,
            new Mock<IRawDataTransformer<IOMapC>>().Object);

        var useCase = new LoadIOMapUseCase(
            schemaRepo.Object,
            excelReader.Object,
            factory,
            NullLogger<LoadIOMapUseCase>.Instance);

        await useCase.ExecuteAsync("test.xlsx", new Specification { ModelType = "TypeA" });

        capturedRows.Should().NotBeNull();
        capturedRows!.Count.Should().Be(2);
    }
}
