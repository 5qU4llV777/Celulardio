namespace SistemaCelulares.Models
{
    public class Xiaomi : Celular
    {
        public string VersaoMIUI { get; private set; }
        public bool Infravermelho { get; private set; }

        public Xiaomi(string modelo, string versaoMIUI, bool infravermelho)
            : base("Xiaomi", modelo)
        {
            VersaoMIUI = versaoMIUI;
            Infravermelho = infravermelho;
        }

        public override string ObterEspecificacoes()
        {
            return $"Xiaomi {Modelo} - MIUI {VersaoMIUI}, Infravermelho: {Infravermelho}, Memória: 64GB";
        }

        public void ControlarTV()
        {
            if (!Infravermelho)
            {
                Console.WriteLine("Este modelo não suporta controle por infravermelho.");
                return;
            }
            Console.WriteLine("Controlando TV...");
        }
    }
}