namespace CSharp.Compiler.Api.Dtos;

public class ExecuteBatchResponse
{
    public bool IsSuccess { get; set; }
    public List<string> Errors { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
    public List<string> Outputs { get; set; } = new();
}