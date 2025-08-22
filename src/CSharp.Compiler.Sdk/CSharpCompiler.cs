using System.Reflection;
using CSharp.Compiler.Sdk.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace CSharp.Compiler.Sdk;

public class CSharpCompiler : ICSharpCompiler
{
    public async ValueTask<CompilationResult> CanCompileAsync(
        string code,
        CancellationToken cancellationToken = default)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(code, cancellationToken: cancellationToken);

        var compilation = CSharpCompilation.Create("InMemoryAssembly")
            .WithOptions(new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
            .AddReferences(
                MetadataReference.CreateFromFile(typeof(object).Assembly.Location))
            .AddSyntaxTrees(syntaxTree);

        using var ms = new MemoryStream();
        var result = compilation.Emit(ms, cancellationToken: cancellationToken);

        var compilationResult = new CompilationResult
        {
            IsSuccess = result.Success,
            Errors = result.Diagnostics
                .Where(d => d.Severity == DiagnosticSeverity.Error)
                .Select(d => d.ToString())
                .ToList(),
            Warnings = result.Diagnostics
                .Where(d => d.Severity == DiagnosticSeverity.Warning)
                .Select(d => d.ToString())
                .ToList(),
            Elapsed = TimeSpan.Zero
        };

        return await ValueTask.FromResult(compilationResult);
    }

    public async ValueTask<CompilationResultWithAssembly> CompileAsync(
        string code,
        CancellationToken cancellationToken = default)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(code, cancellationToken: cancellationToken);

        var compilation = CSharpCompilation.Create("InMemoryAssembly")
            .WithOptions(new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
            .AddReferences(MetadataReference.CreateFromFile(typeof(object).Assembly.Location))
            .AddSyntaxTrees(syntaxTree);

        using var ms = new MemoryStream();
        var result = compilation.Emit(ms, cancellationToken: cancellationToken);

        if (result.Success is false)
            return await ValueTask.FromResult(new CompilationResultWithAssembly
            {
                IsSuccess = false,
                Errors = result.Diagnostics
                    .Where(d => d.Severity == DiagnosticSeverity.Error)
                    .Select(d => d.ToString())
                    .ToList()
            });

        ms.Seek(0, SeekOrigin.Begin);
        var assembly = Assembly.Load(ms.ToArray());

        return await ValueTask.FromResult(new CompilationResultWithAssembly
        {
            IsSuccess = true,
            Assembly = assembly
        });
    }

    public async ValueTask<(CompilationResult Compilation, string Output)> ExecuteAsync(
        string code,
        string input,
        CancellationToken cancellationToken = default)
    {
        var compiled = await CompileAsync(code, cancellationToken);

        if (compiled.IsSuccess is false || compiled.Assembly is null)
            return (new CompilationResult
            {
                IsSuccess = false,
                Errors = compiled.Errors
            },
            string.Empty);

        var entry = compiled.Assembly.EntryPoint;
        if (entry is null)
            return (new CompilationResult
            {
                IsSuccess = false,
                Errors = new() { "No entry point found" }
            },
            string.Empty);

        using var sw = new StringWriter();
        Console.SetOut(sw);

        entry.Invoke(null, entry.GetParameters().Length == 0 ? null : new object[] { new string[] { input } });

        return (new CompilationResult { IsSuccess = true }, sw.ToString());
    }

    public async ValueTask<(CompilationResult Compilation, List<string> Outputs)> ExecuteAsync(
        string code,
        List<string> inputs,
        CancellationToken cancellationToken = default)
    {
        var outputs = new List<string>();

        foreach (var input in inputs)
        {
            var result = await ExecuteAsync(code, input, cancellationToken);
            outputs.Add(result.Output);

            if (result.Compilation.IsSuccess is false)
                return (result.Compilation, outputs);
        }

        return (new CompilationResult { IsSuccess = true }, outputs);
    }
}