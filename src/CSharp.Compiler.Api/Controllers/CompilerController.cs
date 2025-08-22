using Microsoft.AspNetCore.Mvc;
using CSharp.Compiler.Sdk;
using CSharp.Compiler.Api.Dtos;

namespace CSharp.Compiler.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompilerController : Controller
    {
        private readonly ICSharpCompiler _compiler;

        public CompilerController(ICSharpCompiler compiler)
        {
            _compiler = compiler;
        }

        [HttpPost("can-compile")]
        public async Task<IActionResult> CanCompile([FromBody] CodeRequest request)
        {
            if (request is null || string.IsNullOrWhiteSpace(request.Code))
                return BadRequest("Code cannot be empty.");

            var result = await _compiler.CanCompileAsync(request.Code, HttpContext.RequestAborted);
            return Ok(result);
        }

        [HttpPost("execute")]
        public async Task<IActionResult> Execute([FromBody] ExecuteRequest request)
        {
            if (request is null || string.IsNullOrWhiteSpace(request.Code))
                return BadRequest("Code cannot be empty.");

            var (compilation, output) =
                await _compiler.ExecuteAsync(request.Code, request.Input ?? string.Empty, HttpContext.RequestAborted);

            return Ok(new ExecuteResponse
            {
                IsSuccess = compilation.IsSuccess,
                Errors = compilation.Errors ?? new List<string>(),
                Warnings = compilation.Warnings ?? new List<string>(),
                Output = output
            });
        }

        [HttpPost("execute-batch")]
        public async Task<IActionResult> ExecuteBatch([FromBody] ExecuteBatchRequest request)
        {
            if (request is null || string.IsNullOrWhiteSpace(request.Code))
                return BadRequest("Code cannot be empty.");

            if (request.Inputs is null || request.Inputs.Count == 0)
                return BadRequest("Inputs cannot be empty.");

            var (compilation, outputs) =
                await _compiler.ExecuteAsync(request.Code, request.Inputs, HttpContext.RequestAborted);

            return Ok(new ExecuteBatchResponse
            {
                IsSuccess = compilation.IsSuccess,
                Errors = compilation.Errors ?? new List<string>(),
                Warnings = compilation.Warnings ?? new List<string>(),
                Outputs = outputs
            });
        }
    }
}