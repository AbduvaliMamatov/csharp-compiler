namespace CSharp.Compiler.Api.Dtos;

public class ExecuteRequest
{
    public string Code { get; set; } = string.Empty;
    public string? Input { get; set; }
}
