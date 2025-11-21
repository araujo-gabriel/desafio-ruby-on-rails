using ByCoders.Challenge.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using System.Text;

namespace ByCoders.Challenge.Tests.Services;

public class CnabParserServiceTests
{
    private readonly Mock<ILogger<CnabParserService>> _loggerMock;
    private readonly CnabParserService _service;

    public CnabParserServiceTests()
    {
        _loggerMock = new Mock<ILogger<CnabParserService>>();
        _service = new CnabParserService(_loggerMock.Object);
    }

    [Fact]
    public async Task ParseFileAsync_ValidFile_ShouldParseAllLines()
    {
        // Arrange
        var fileContent = @"3201903010000014200096206760174753****3153153453JOÃO MACEDO   BAR DO JOÃO       
5201903010000013200556418150633123****7687145607MARIA JOSEFINALOJA DO Ó - MATRIZ
3201903010000012200845152540736777****1313172712MARCOS PEREIRAMERCADO DA AVENIDA";
        var stream = CreateStreamFromString(fileContent);

        // Act
        var result = await _service.ParseFileAsync(stream);

        // Assert
        result.Should().HaveCount(3);
        result[0].Type.Should().Be(3);
        result[0].StoreName.Should().Be("BAR DO JOÃO");
        result[1].Type.Should().Be(5);
        result[1].StoreName.Should().Be("LOJA DO Ó - MATRIZ");
        result[2].Type.Should().Be(3);
        result[2].StoreName.Should().Be("MERCADO DA AVENIDA");
    }

    [Fact]
    public async Task ParseFileAsync_EmptyFile_ShouldReturnEmptyList()
    {
        // Arrange
        var stream = CreateStreamFromString("");

        // Act
        var result = await _service.ParseFileAsync(stream);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task ParseFileAsync_FileWithEmptyLines_ShouldSkipEmptyLines()
    {
        // Arrange
        var fileContent = @"3201903010000014200096206760174753****3153153453JOÃO MACEDO   BAR DO JOÃO       

5201903010000013200556418150633123****7687145607MARIA JOSEFINALOJA DO Ó - MATRIZ";
        var stream = CreateStreamFromString(fileContent);

        // Act
        var result = await _service.ParseFileAsync(stream);

        // Assert
        result.Should().HaveCount(2);
        result[0].Type.Should().Be(3);
        result[1].Type.Should().Be(5);
    }

    [Fact]
    public async Task ParseFileAsync_FileWithInvalidLine_ShouldSkipInvalidLine()
    {
        // Arrange
        var fileContent = @"3201903010000014200096206760174753****3153153453JOÃO MACEDO   BAR DO JOÃO       
INVALID LINE TOO SHORT
5201903010000013200556418150633123****7687145607MARIA JOSEFINALOJA DO Ó - MATRIZ";
        var stream = CreateStreamFromString(fileContent);

        // Act
        var result = await _service.ParseFileAsync(stream);

        // Assert
        result.Should().HaveCount(2);
        result[0].Type.Should().Be(3);
        result[1].Type.Should().Be(5);
    }

    [Fact]
    public async Task ParseFileAsync_FileWithWindowsLineEndings_ShouldParseCorrectly()
    {
        // Arrange
        var fileContent = "3201903010000014200096206760174753****3153153453JOÃO MACEDO   BAR DO JOÃO       \r\n5201903010000013200556418150633123****7687145607MARIA JOSEFINALOJA DO Ó - MATRIZ\r\n";
        var stream = CreateStreamFromString(fileContent);

        // Act
        var result = await _service.ParseFileAsync(stream);

        // Assert
        result.Should().HaveCount(2);
        result[0].Type.Should().Be(3);
        result[1].Type.Should().Be(5);
    }

    [Fact]
    public async Task ParseFileAsync_FileWithUnixLineEndings_ShouldParseCorrectly()
    {
        // Arrange
        var fileContent = "3201903010000014200096206760174753****3153153453JOÃO MACEDO   BAR DO JOÃO       \n5201903010000013200556418150633123****7687145607MARIA JOSEFINALOJA DO Ó - MATRIZ\n";
        var stream = CreateStreamFromString(fileContent);

        // Act
        var result = await _service.ParseFileAsync(stream);

        // Assert
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task ParseFileAsync_RealCnabFile_ShouldParseAllTransactionTypes()
    {
        // Arrange
        var fileContent = @"3201903010000014200096206760174753****3153153453JOÃO MACEDO   BAR DO JOÃO       
5201903010000013200556418150633123****7687145607MARIA JOSEFINALOJA DO Ó - MATRIZ
3201903010000012200845152540736777****1313172712MARCOS PEREIRAMERCADO DA AVENIDA
2201903010000011200096206760173648****0099234234JOÃO MACEDO   BAR DO JOÃO       
1201903010000015200096206760171234****7890233000JOÃO MACEDO   BAR DO JOÃO       
2201903010000010700845152540738723****9987123333MARCOS PEREIRAMERCADO DA AVENIDA
2201903010000050200845152540738473****1231231233MARCOS PEREIRAMERCADO DA AVENIDA
3201903010000060200232702980566777****1313172712JOSÉ COSTA    MERCEARIA 3 IRMÃOS
1201903010000020000556418150631234****3324090002MARIA JOSEFINALOJA DO Ó - MATRIZ
5201903010000080200845152540733123****7687145607MARCOS PEREIRAMERCADO DA AVENIDA
2201903010000010200232702980568473****1231231233JOSÉ COSTA    MERCEARIA 3 IRMÃOS
3201903010000610200232702980566777****1313172712JOSÉ COSTA    MERCEARIA 3 IRMÃOS
4201903010000015232556418150631234****6678100000MARIA JOSEFINALOJA DO Ó - FILIAL
8201903010000010203845152540732344****1222123222MARCOS PEREIRAMERCADO DA AVENIDA
3201903010000010300232702980566777****1313172712JOSÉ COSTA    MERCEARIA 3 IRMÃOS
9201903010000010200556418150636228****9090000000MARIA JOSEFINALOJA DO Ó - MATRIZ
4201906010000050617845152540731234****2231100000MARCOS PEREIRAMERCADO DA AVENIDA
2201903010000010900232702980568723****9987123333JOSÉ COSTA    MERCEARIA 3 IRMÃOS
8201903010000000200845152540732344****1222123222MARCOS PEREIRAMERCADO DA AVENIDA
2201903010000000500232702980567677****8778141808JOSÉ COSTA    MERCEARIA 3 IRMÃOS
3201903010000019200845152540736777****1313172712MARCOS PEREIRAMERCADO DA AVENIDA";
        var stream = CreateStreamFromString(fileContent);

        // Act
        var result = await _service.ParseFileAsync(stream);

        // Assert
        result.Should().HaveCount(21);
        result.Should().Contain(line => line.Type == 1);
        result.Should().Contain(line => line.Type == 2);
        result.Should().Contain(line => line.Type == 3);
        result.Should().Contain(line => line.Type == 4);
        result.Should().Contain(line => line.Type == 5);
        result.Should().Contain(line => line.Type == 8);
        result.Should().Contain(line => line.Type == 9);
    }

    [Theory]
    [InlineData("1201903010000015200096206760171234****7890233000JOÃO MACEDO   BAR DO JOÃO       ")]
    [InlineData("2201903010000011200096206760173648****0099234234JOÃO MACEDO   BAR DO JOÃO       ")]
    [InlineData("3201903010000014200096206760174753****3153153453JOÃO MACEDO   BAR DO JOÃO       ")]
    [InlineData("4201903010000015232556418150631234****6678100000MARIA JOSEFINALOJA DO Ó - FILIAL")]
    [InlineData("5201903010000013200556418150633123****7687145607MARIA JOSEFINALOJA DO Ó - MATRIZ")]
    [InlineData("6201903010000010700845152540738723****9987123333MARCOS PEREIRAMERCADO DA AVENIDA")]
    [InlineData("7201903010000050200845152540738473****1231231233MARCOS PEREIRAMERCADO DA AVENIDA")]
    [InlineData("8201903010000010203845152540732344****1222123222MARCOS PEREIRAMERCADO DA AVENIDA")]
    [InlineData("9201903010000010200556418150636228****9090000000MARIA JOSEFINALOJA DO Ó - MATRIZ")]
    public async Task ParseFileAsync_AllTransactionTypes_ShouldBeValid(string line)
    {
        // Arrange
        var stream = CreateStreamFromString(line);

        // Act
        var result = await _service.ParseFileAsync(stream);

        // Assert
        result.Should().HaveCount(1);
        result[0].Type.Should().BeInRange(1, 9);
    }

    [Fact]
    public async Task ParseFileAsync_LineWithInvalidTransactionType_ShouldNotParse()
    {
        // Arrange
        var fileContent = "0201903010000014200096206760174753****3153153453JOÃO MACEDO   BAR DO JOÃO       ";
        var stream = CreateStreamFromString(fileContent);

        // Act
        var result = await _service.ParseFileAsync(stream);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task ParseFileAsync_LineWithNonDigitTransactionType_ShouldNotParse()
    {
        // Arrange
        var fileContent = "A201903010000014200096206760174753****3153153453JOÃO MACEDO   BAR DO JOÃO       ";
        var stream = CreateStreamFromString(fileContent);

        // Act
        var result = await _service.ParseFileAsync(stream);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task ParseFileAsync_LineWithInvalidDate_ShouldNotParse()
    {
        // Arrange
        var fileContent = "32019AB010000014200096206760174753****3153153453JOÃO MACEDO   BAR DO JOÃO       ";
        var stream = CreateStreamFromString(fileContent);

        // Act
        var result = await _service.ParseFileAsync(stream);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task ParseFileAsync_LineWithInvalidValue_ShouldNotParse()
    {
        // Arrange
        var fileContent = "3201903010000AB420096206760174753****3153153453JOÃO MACEDO   BAR DO JOÃO       ";
        var stream = CreateStreamFromString(fileContent);

        // Act
        var result = await _service.ParseFileAsync(stream);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task ParseFileAsync_MixedValidAndInvalidLines_ShouldSkipInvalidAndLogWarning()
    {
        // Arrange
        var fileContent = @"3201903010000014200096206760174753****3153153453JOÃO MACEDO   BAR DO JOÃO       
TOO SHORT
5201903010000013200556418150633123****7687145607MARIA JOSEFINALOJA DO Ó - MATRIZ";
        var stream = CreateStreamFromString(fileContent);

        // Act
        var result = await _service.ParseFileAsync(stream);

        // Assert
        result.Should().HaveCount(2);
        result[0].Type.Should().Be(3);
        result[1].Type.Should().Be(5);
        
        // Verify that warning was logged for invalid line
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((o, t) => o.ToString()!.Contains("Invalid format")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task ParseFileAsync_ValidFile_ShouldLogSuccess()
    {
        // Arrange
        var fileContent = "3201903010000014200096206760174753****3153153453JOÃO MACEDO   BAR DO JOÃO       ";
        var stream = CreateStreamFromString(fileContent);

        // Act
        await _service.ParseFileAsync(stream);

        // Assert
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((o, t) => o.ToString()!.Contains("Successfully parsed 1 lines")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task ParseFileAsync_LargeFile_ShouldHandleEfficiently()
    {
        // Arrange
        var line = "3201903010000014200096206760174753****3153153453JOÃO MACEDO   BAR DO JOÃO       ";
        var lines = Enumerable.Repeat(line, 1000);
        var fileContent = string.Join(Environment.NewLine, lines);
        var stream = CreateStreamFromString(fileContent);

        // Act
        var result = await _service.ParseFileAsync(stream);

        // Assert
        result.Should().HaveCount(1000);
        result.Should().OnlyContain(cnabLine => cnabLine.Type == 3);
    }

    private static Stream CreateStreamFromString(string content)
    {
        var bytes = Encoding.UTF8.GetBytes(content);
        return new MemoryStream(bytes);
    }
}

