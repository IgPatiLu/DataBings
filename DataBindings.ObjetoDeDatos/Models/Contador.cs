namespace DataBindings.ObjetoDeDatos.Models
{
    public class Contador
    {
        private int _conteo;

        public int Conteo
        {
            get => _conteo;
            set
            {
                if (value != _conteo)
                {
                    _conteo = value;
                }
            }
        }

        public Contador(int conteoInicial = 0)
        {
            Conteo = conteoInicial;
        }

        public void Contar()
        {
            Conteo++;
        }
        public void Reiniciar()
        {
            Conteo = 0;
        }
    }
}
