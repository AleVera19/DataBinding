using System.ComponentModel;

namespace DataBinding.ObjetoDeDatos.Models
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
        public void contador()
        {
            Conteo++;
        }
        public void reinicia()
        {
            Conteo = 0;
        }
        private void OnPropertyChanged(string propertyName)
        {
            //if (PropertyChanged != null)
            //{
            //    OnPropertyChanged(this, new PropertyChangingEventArgs(propertyName));
            //}
            PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(propertyName));
        }
    }
}
