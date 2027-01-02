using Microsoft.Extensions.Logging;

namespace SistemaPerfumaria.Tests;

/// <summary>Guarda tudo o que a API escreve no log, para procurar o que não deveria estar lá.</summary>
public class RegistroDeLog : ILoggerProvider, ILogger
{
    private readonly List<string> _linhas = new();
    public string Texto { get { lock (_linhas) return string.Join('\n', _linhas); } }
    public ILogger CreateLogger(string categoria) => this;
    public IDisposable? BeginScope<T>(T estado) where T : notnull => null;
    public bool IsEnabled(LogLevel nivel) => true;
    public void Log<T>(LogLevel nivel, EventId id, T estado, Exception? erro, Func<T, Exception?, string> formatar)
    {
        lock (_linhas) _linhas.Add($"{formatar(estado, erro)} {erro}");
    }
    public void Dispose() { }
}
