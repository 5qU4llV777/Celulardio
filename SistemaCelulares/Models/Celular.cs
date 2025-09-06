using System;

namespace SistemaCelulares.Models
{
    public abstract class Celular : ICelular
    {
        public string Marca { get; protected set; }
        public string Modelo { get; protected set; }
        public bool Ligado { get; protected set; }

        protected Celular(string marca, string modelo)
        {
            Marca = marca;
            Modelo = modelo;
            Ligado = false;
        }

        public abstract string ObterEspecificacoes();

        public virtual void Ligar()
        {
            Ligado = true;
            Console.WriteLine($"{Marca} {Modelo} ligado!");
        }

        public virtual void FazerLigacao(string numero)
        {
            if (!Ligado)
            {
                Console.WriteLine("Celular desligado. Ligue primeiro.");
                return;
            }
            Console.WriteLine($"Ligando para {numero}...");
        }

        public virtual void EnviarMensagem(string numero, string mensagem)
        {
            if (!Ligado)
            {
                Console.WriteLine("Celular desligado. Ligue primeiro.");
                return;
            }
            Console.WriteLine($"Enviando mensagem para {numero}: {mensagem}");
        }

        public virtual void TirarFoto()
        {
            if (!Ligado)
            {
                Console.WriteLine("Celular desligado. Ligue primeiro.");
                return;
            }
            Console.WriteLine("Foto tirada!");
        }
    }
}