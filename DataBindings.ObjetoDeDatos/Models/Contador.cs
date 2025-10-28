using System.ComponentModel;

namespace DataBindings.ObjetoDeDatos.Models
{
    public class Contador : INotifyPropertyChanged
    {
        private int _conteo;

        public event PropertyChangedEventHandler? PropertyChanged;

        public int Conteo
        {
            get => _conteo;
            set
            {
                if (value != _conteo)
                {
                    _conteo = value;
                    OnPropertyChanged(nameof(Conteo));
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
        private void OnPropertyChanged(String propertyName)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName)
                );
        }
            
    }
    
}
