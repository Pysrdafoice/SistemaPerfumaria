namespace SistemaPerfumaria.Aplicacao.Interfaces;

public interface IHashSenhaServico
{
    string GerarHash(string senha);
    bool Verificar(string hash, string senha);
}
