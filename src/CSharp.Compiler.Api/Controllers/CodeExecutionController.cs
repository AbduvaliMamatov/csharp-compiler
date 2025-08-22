using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;
using System.IO;
using CSharp.Compiler.Api.Dtos;

namespace CSharp.Compiler.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CodeExecutionController : ControllerBase
{
    [HttpPost("run")]
    public async Task<IActionResult> RunCode([FromBody] string code)
    {
        try
        {
            var options = ScriptOptions.Default
                .WithImports(
                    "System",
                    "System.IO",
                    "System.Linq",
                    "System.Collections.Generic"
                )
                .WithReferences(
                    typeof(object).Assembly,
                    typeof(Enumerable).Assembly,
                    typeof(Console).Assembly
                );

            var result = await CSharpScript.EvaluateAsync<object>(code, options);

            return Ok(new
            {
                output = result?.ToString(),
                success = true
            });
        }
        catch (CompilationErrorException e)
        {
            return Ok(new
            {
                output = "",
                errors = e.Diagnostics,
                success = false
            });
        }
    }
}
