namespace CSharp.Compiler.Api.Dtos;

public class ExecuteResponse
{
    public bool IsSuccess { get; set; }
    public List<string> Errors { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
    public string Output { get; set; } = string.Empty;
}