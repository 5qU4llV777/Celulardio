namespace SistemaCelulares.Models
{
    public class Iphone : Celular
    {
        public string VersaoIOS { get; private set; }
        public bool FaceID { get; private set; }

        public Iphone(string modelo, string versaoIOS, bool faceID) 
            : base("Apple", modelo)
        {
            VersaoIOS = versaoIOS;
            FaceID = faceID;
        }

        public override string ObterEspecificacoes()
        {
            return $"iPhone {Modelo} - iOS {VersaoIOS}, FaceID: {FaceID}, Memória: 128GB";
        }

        public override void Ligar()
        {
            base.Ligar();
            Console.WriteLine("Bem-vindo ao iOS!");
        }

        public void UsarSiri()
        {
            if (!Ligado)
            {
                Console.WriteLine("Celular desligado.");
                return;
            }
            Console.WriteLine("Olá, eu sou a Siri. Como posso ajudar?");
        }
    }
}