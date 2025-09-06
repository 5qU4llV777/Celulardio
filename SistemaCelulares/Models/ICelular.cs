namespace SistemaCelulares.Models
{
    public interface ICelular
    {
        string Marca { get; }
        string Modelo { get; }
        void Ligar();
        void FazerLigacao(string numero);
        void EnviarMensagem(string numero, string mensagem);
        void TirarFoto();
        string ObterEspecificacoes();
    }
}