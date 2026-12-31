namespace HelloDevOps4.Api;

public static class Greeter
{
    public static string Greet(string name) =>
        string.IsNullOrWhiteSpace(name) ? "Hello4, stranger!" : $"Hello4, {name}!";
}