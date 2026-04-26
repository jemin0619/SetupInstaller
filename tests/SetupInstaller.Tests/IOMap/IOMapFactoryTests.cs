using FluentAssertions;
using Moq;
using SetupInstaller.Application.IOMap;
using SetupInstaller.Application.IOMap.Transformers;
using SetupInstaller.Domain.Entities;
using Xunit;

namespace SetupInstaller.Tests.IOMap;

public class IOMapFactoryTests
{
    private static RawRow MakeRow(string type = "IO")
        => new RawRow(new Dictionary<string, string> { ["Type"] = type });

    [Fact]
    public void Create_TypeA_CallsTransformerA()
    {
        var mockA = new Mock<IRawDataTransformer<IOMapA>>();
        var mockB = new Mock<IRawDataTransformer<IOMapB>>();
        var mockC = new Mock<IRawDataTransformer<IOMapC>>();

        var expectedMap = new IOMapA(
            Array.Empty<AnalogDataA>(),
            Array.Empty<IODataA>());

        mockA.Setup(t => t.Transform(It.IsAny<IReadOnlyList<RawRow>>())).Returns(expectedMap);

        var factory = new IOMapFactory(mockA.Object, mockB.Object, mockC.Object);
        var rows = new[] { MakeRow() };

        var result = factory.Create(IOMapType.A, rows);

        result.Should().BeSameAs(expectedMap);
        mockA.Verify(t => t.Transform(rows), Times.Once);
        mockB.Verify(t => t.Transform(It.IsAny<IReadOnlyList<RawRow>>()), Times.Never);
        mockC.Verify(t => t.Transform(It.IsAny<IReadOnlyList<RawRow>>()), Times.Never);
    }

    [Fact]
    public void Create_TypeB_CallsTransformerB()
    {
        var mockA = new Mock<IRawDataTransformer<IOMapA>>();
        var mockB = new Mock<IRawDataTransformer<IOMapB>>();
        var mockC = new Mock<IRawDataTransformer<IOMapC>>();

        var expectedMap = new IOMapB(Array.Empty<AnalogDataB>(), Array.Empty<IODataB>());
        mockB.Setup(t => t.Transform(It.IsAny<IReadOnlyList<RawRow>>())).Returns(expectedMap);

        var factory = new IOMapFactory(mockA.Object, mockB.Object, mockC.Object);

        var result = factory.Create(IOMapType.B, Array.Empty<RawRow>());

        result.Should().BeSameAs(expectedMap);
        mockA.Verify(t => t.Transform(It.IsAny<IReadOnlyList<RawRow>>()), Times.Never);
    }

    [Fact]
    public void Create_TypeC_CallsTransformerC()
    {
        var mockA = new Mock<IRawDataTransformer<IOMapA>>();
        var mockB = new Mock<IRawDataTransformer<IOMapB>>();
        var mockC = new Mock<IRawDataTransformer<IOMapC>>();

        var expectedMap = new IOMapC(Array.Empty<AnalogDataC>(), Array.Empty<IODataC>());
        mockC.Setup(t => t.Transform(It.IsAny<IReadOnlyList<RawRow>>())).Returns(expectedMap);

        var factory = new IOMapFactory(mockA.Object, mockB.Object, mockC.Object);

        var result = factory.Create(IOMapType.C, Array.Empty<RawRow>());

        result.Should().BeSameAs(expectedMap);
        mockC.Verify(t => t.Transform(It.IsAny<IReadOnlyList<RawRow>>()), Times.Once);
    }
}
