using HelloDevOps4.Api;
using Xunit;

namespace HelloDevOps4.Tests;

public class GreeterTests
{
    [Fact]
    public void Greet_ReturnsGreetingWithName_WhenNameIsProvided()
    {
        // Arrange
        var name = "Alice";

        // Act
        var result = Greeter.Greet(name);

        // Assert
        Assert.Equal("Hello4, Alice!", result);
    }

    [Fact]
    public void Greet_ReturnsGreetingForStranger_WhenNameIsNullOrWhitespace()
    {
        // Arrange
        string name = "";

        // Act
        var result = Greeter.Greet(name);

        // Assert
        Assert.Equal("Hello4, stranger!", result);
    }
}