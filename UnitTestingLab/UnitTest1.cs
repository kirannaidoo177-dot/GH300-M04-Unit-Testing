namespace UnitTestingLab;

public class UnitTest1
{
    /// <summary>Verifies that adding two positive numbers returns their sum.</summary>
    [Theory]
    [InlineData(2, 3, 5)]
    [InlineData(10, 7, 17)]
    public void Add_WithPositiveNumbers_ReturnsSum(int a, int b, int expected)
    {
        // Arrange
        var calculator = new Calculator();

        // Act
        var result = calculator.Add(a, b);

        // Assert
        Assert.Equal(expected, result);
    }

    /// <summary>Verifies that adding two negative numbers returns their negative sum.</summary>
    [Fact]
    public void Add_WithNegativeNumbers_ReturnsSum()
    {
        // Arrange
        var calculator = new Calculator();

        // Act
        var result = calculator.Add(-2, -3);

        // Assert
        Assert.Equal(-5, result);
    }

    /// <summary>Verifies that adding numbers with opposite signs returns their arithmetic sum.</summary>
    [Fact]
    public void Add_WithPositiveAndNegativeNumbers_ReturnsDifference()
    {
        // Arrange
        var calculator = new Calculator();

        // Act
        var result = calculator.Add(7, -3);

        // Assert
        Assert.Equal(4, result);
    }

    /// <summary>Verifies that zero does not change the other addend.</summary>
    [Theory]
    [InlineData(0, 5, 5)]
    [InlineData(5, 0, 5)]
    [InlineData(0, 0, 0)]
    public void Add_WithZero_ReturnsOtherAddend(int a, int b, int expected)
    {
        // Arrange
        var calculator = new Calculator();

        // Act
        var result = calculator.Add(a, b);

        // Assert
        Assert.Equal(expected, result);
    }

    /// <summary>Verifies that subtracting a smaller positive number returns a positive difference.</summary>
    [Fact]
    public void Subtract_WithPositiveNumbers_ReturnsDifference()
    {
        // Arrange
        var calculator = new Calculator();

        // Act
        var result = calculator.Subtract(8, 3);

        // Assert
        Assert.Equal(5, result);
    }

    /// <summary>Verifies that subtracting negative numbers follows integer subtraction rules.</summary>
    [Fact]
    public void Subtract_WithNegativeNumbers_ReturnsDifference()
    {
        // Arrange
        var calculator = new Calculator();

        // Act
        var result = calculator.Subtract(-3, -8);

        // Assert
        Assert.Equal(5, result);
    }

    /// <summary>Verifies that subtracting a negative number from a positive number adds its magnitude.</summary>
    [Fact]
    public void Subtract_WithNegativeSubtrahend_ReturnsIncreasedValue()
    {
        // Arrange
        var calculator = new Calculator();

        // Act
        var result = calculator.Subtract(4, -2);

        // Assert
        Assert.Equal(6, result);
    }

    /// <summary>Verifies that multiplying two positive numbers returns their product.</summary>
    [Fact]
    public void Multiply_WithPositiveNumbers_ReturnsProduct()
    {
        // Arrange
        var calculator = new Calculator();

        // Act
        var result = calculator.Multiply(4, 3);

        // Assert
        Assert.Equal(12, result);
    }

    /// <summary>Verifies that multiplying numbers with opposite signs returns a negative product.</summary>
    [Fact]
    public void Multiply_WithNegativeAndPositiveNumbers_ReturnsNegativeProduct()
    {
        // Arrange
        var calculator = new Calculator();

        // Act
        var result = calculator.Multiply(-4, 3);

        // Assert
        Assert.Equal(-12, result);
    }

    /// <summary>Verifies that multiplying two negative numbers returns a positive product.</summary>
    [Fact]
    public void Multiply_WithTwoNegativeNumbers_ReturnsPositiveProduct()
    {
        // Arrange
        var calculator = new Calculator();

        // Act
        var result = calculator.Multiply(-4, -3);

        // Assert
        Assert.Equal(12, result);
    }

    /// <summary>Verifies that multiplying by zero returns zero regardless of zero's position.</summary>
    [Theory]
    [InlineData(0, 5)]
    [InlineData(5, 0)]
    [InlineData(0, 0)]
    public void Multiply_WithZero_ReturnsZero(int a, int b)
    {
        // Arrange
        var calculator = new Calculator();

        // Act
        var result = calculator.Multiply(a, b);

        // Assert
        Assert.Equal(0, result);
    }
}
