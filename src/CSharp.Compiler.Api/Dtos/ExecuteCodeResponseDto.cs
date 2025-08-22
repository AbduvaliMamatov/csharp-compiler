namespace CSharp.Compiler.Api.Dtos;

public class ExecuteCodeResponseDto
{
    public string Output { get; set; } = string.Empty;
        public List<string> Errors { get; set; } = new();
        public bool Success { get; set; }
}
