namespace DataBinding.ObjetoDeDatos.Models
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
        public void contador()
        {
            Conteo++;
        }
        public void reinicia()
        {
            Conteo = 0;
        }
    }
}
