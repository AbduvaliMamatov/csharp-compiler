namespace CSharp.Compiler.Api.Dtos;

public class ExecuteCodeRequestDto
{
    public string Code { get; set; } = string.Empty;
    public string Language { get; set; } = "csharp";
}
