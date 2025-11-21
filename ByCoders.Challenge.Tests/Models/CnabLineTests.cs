using ByCoders.Challenge.Models;
using FluentAssertions;

namespace ByCoders.Challenge.Tests.Models;

public class CnabLineTests
{
    private const string ValidCnabLine = "3201903010000014200096206760174753****3153153453JOÃO MACEDO   BAR DO JOÃO       ";
    
    [Fact]
    public void Parse_ValidLine_ShouldParseSuccessfully()
    {
        // Act
        var result = CnabLine.Parse(ValidCnabLine);

        // Assert
        result.Should().NotBeNull();
        result.Type.Should().Be(3);
        result.Date.Should().Be("20190301");
        result.Value.Should().Be("0000014200");
        result.Cpf.Should().Be("09620676017");
        result.Card.Should().Be("4753****3153");
        result.Time.Should().Be("153453");
        result.StoreOwner.Should().Be("JOÃO MACEDO");
        result.StoreName.Should().Be("BAR DO JOÃO");
    }

    [Fact]
    public void Parse_LineWith80Characters_ShouldPadAndParse()
    {
        // Arrange
        var line80Chars = "2201903010000010700845152540738723****9987123333MARCOS PEREIRAMERCADO DA AVENIDA";

        // Act
        var result = CnabLine.Parse(line80Chars);

        // Assert
        result.Should().NotBeNull();
        result.Type.Should().Be(2);
        result.StoreName.Should().Be("MERCADO DA AVENIDA");
    }

    [Fact]
    public void Parse_NullLine_ShouldThrowArgumentException()
    {
        // Act
        Action act = () => CnabLine.Parse(null!);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*null or empty*");
    }

    [Fact]
    public void Parse_EmptyLine_ShouldThrowArgumentException()
    {
        // Act
        Action act = () => CnabLine.Parse("");

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*null or empty*");
    }

    [Fact]
    public void Parse_LineTooShort_ShouldThrowArgumentException()
    {
        // Arrange
        var shortLine = "3201903010000014200";

        // Act
        Action act = () => CnabLine.Parse(shortLine);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*at least 80 characters*");
    }

    [Fact]
    public void Parse_LineWithNewlineCharacters_ShouldTrimAndParse()
    {
        // Arrange
        var lineWithNewline = ValidCnabLine + "\r\n";

        // Act
        var result = CnabLine.Parse(lineWithNewline);

        // Assert
        result.Should().NotBeNull();
        result.Type.Should().Be(3);
        result.StoreName.Should().Be("BAR DO JOÃO");
    }

    [Fact]
    public void GetNormalizedValue_ValidValue_ShouldDivideBy100()
    {
        // Arrange
        var cnabLine = CnabLine.Parse(ValidCnabLine);

        // Act
        var result = cnabLine.GetNormalizedValue();

        // Assert
        result.Should().Be(142.00m);
    }

    [Fact]
    public void GetNormalizedValue_ZeroValue_ShouldReturnZero()
    {
        // Arrange
        var lineWithZero = "3201903010000000000096206760174753****3153153453JOÃO MACEDO   BAR DO JOÃO       ";
        var cnabLine = CnabLine.Parse(lineWithZero);

        // Act
        var result = cnabLine.GetNormalizedValue();

        // Assert
        result.Should().Be(0m);
    }

    [Fact]
    public void GetDate_ValidDate_ShouldParseCorrectly()
    {
        // Arrange
        var cnabLine = CnabLine.Parse(ValidCnabLine);

        // Act
        var result = cnabLine.GetDate();

        // Assert
        result.Should().Be(new DateTime(2019, 3, 1));
    }

    [Fact]
    public void GetDate_InvalidDateFormat_ShouldThrowFormatException()
    {
        // Arrange
        var invalidLine = "3ABCD03010000014200096206760174753****3153153453JOÃO MACEDO   BAR DO JOÃO       ";
        var cnabLine = CnabLine.Parse(invalidLine);

        // Act
        Action act = () => cnabLine.GetDate();

        // Assert
        act.Should().Throw<FormatException>()
            .WithMessage("*Invalid date format*");
    }

    [Fact]
    public void GetTime_ValidTime_ShouldParseCorrectly()
    {
        // Arrange
        var cnabLine = CnabLine.Parse(ValidCnabLine);

        // Act
        var result = cnabLine.GetTime();

        // Assert
        result.Should().Be(new TimeSpan(15, 34, 53));
    }

    [Theory]
    [InlineData("1201903010000015200096206760171234****7890233000JOÃO MACEDO   BAR DO JOÃO       ", 1)]
    [InlineData("2201903010000011200096206760173648****0099234234JOÃO MACEDO   BAR DO JOÃO       ", 2)]
    [InlineData("3201903010000014200096206760174753****3153153453JOÃO MACEDO   BAR DO JOÃO       ", 3)]
    [InlineData("4201903010000015232556418150631234****6678100000MARIA JOSEFINALOJA DO Ó - FILIAL", 4)]
    [InlineData("5201903010000013200556418150633123****7687145607MARIA JOSEFINALOJA DO Ó - MATRIZ", 5)]
    [InlineData("6201903010000010700845152540738723****9987123333MARCOS PEREIRAMERCADO DA AVENIDA", 6)]
    [InlineData("7201903010000050200845152540738473****1231231233MARCOS PEREIRAMERCADO DA AVENIDA", 7)]
    [InlineData("8201903010000010203845152540732344****1222123222MARCOS PEREIRAMERCADO DA AVENIDA", 8)]
    [InlineData("9201903010000010200556418150636228****9090000000MARIA JOSEFINALOJA DO Ó - MATRIZ", 9)]
    public void Parse_AllTransactionTypes_ShouldParseCorrectly(string line, int expectedType)
    {
        // Act
        var result = CnabLine.Parse(line);

        // Assert
        result.Type.Should().Be(expectedType);
    }

    [Fact]
    public void Parse_StoreNamesWithSpaces_ShouldTrimCorrectly()
    {
        // Arrange
        var line = "5201903010000013200556418150633123****7687145607MARIA JOSEFINALOJA DO Ó - MATRIZ";

        // Act
        var result = CnabLine.Parse(line);

        // Assert
        result.StoreOwner.Should().Be("MARIA JOSEFINA");
        result.StoreName.Should().Be("LOJA DO Ó - MATRIZ");
        result.StoreOwner.Should().NotStartWith(" ");
        result.StoreOwner.Should().NotEndWith(" ");
        result.StoreName.Should().NotStartWith(" ");
        result.StoreName.Should().NotEndWith(" ");
    }

    [Fact]
    public void Parse_MultipleLines_ShouldMaintainIndependence()
    {
        // Arrange
        var line1 = "3201903010000014200096206760174753****3153153453JOÃO MACEDO   BAR DO JOÃO       ";
        var line2 = "5201903010000013200556418150633123****7687145607MARIA JOSEFINALOJA DO Ó - MATRIZ";

        // Act
        var result1 = CnabLine.Parse(line1);
        var result2 = CnabLine.Parse(line2);

        // Assert
        result1.Type.Should().Be(3);
        result1.StoreOwner.Should().Be("JOÃO MACEDO");
        result2.Type.Should().Be(5);
        result2.StoreOwner.Should().Be("MARIA JOSEFINA");
    }

    [Fact]
    public void GetNormalizedValue_LargeValue_ShouldCalculateCorrectly()
    {
        // Arrange
        var lineWithLargeValue = "3201903010009999999096206760174753****3153153453JOÃO MACEDO   BAR DO JOÃO       ";
        var cnabLine = CnabLine.Parse(lineWithLargeValue);

        // Act
        var result = cnabLine.GetNormalizedValue();

        // Assert
        result.Should().Be(99999.99m);
    }
}

