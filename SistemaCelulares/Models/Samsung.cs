namespace SistemaCelulares.Models
{
    public class Samsung : Celular
    {
        public string VersaoAndroid { get; private set; }
        public bool SPen { get; private set; }

        public Samsung(string modelo, string versaoAndroid, bool sPen)
            : base("Samsung", modelo)
        {
            VersaoAndroid = versaoAndroid;
            SPen = sPen;
        }

        public override string ObterEspecificacoes()
        {
            return $"Samsung {Modelo} - Android {VersaoAndroid}, S-Pen: {SPen}, Memória: 256GB";
        }

        public override void Ligar()
        {
            base.Ligar();
            Console.WriteLine("Bem-vindo ao Android!");
        }

        public void UsarBixby()
        {
            if (!Ligado)
            {
                Console.WriteLine("Celular desligado.");
                return;
            }
            Console.WriteLine("Olá, eu sou o Bixby. Como posso ajudar?");
        }
    }
}