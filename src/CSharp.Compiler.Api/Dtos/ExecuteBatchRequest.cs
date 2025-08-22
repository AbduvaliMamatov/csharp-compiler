namespace CSharp.Compiler.Api.Dtos;

public class ExecuteBatchRequest
{
    public string Code { get; set; } = string.Empty;
    public List<string> Inputs { get; set; } = new();
} 