namespace CSharp.Compiler.Sdk.Models;

public class CompilationResult
{
    public bool IsSuccess { get; set; }
    public List<string>? Errors { get; set; }
    public List<string>? Warnings { get; set; }    public TimeSpan Elapsed { get; set; }
}
