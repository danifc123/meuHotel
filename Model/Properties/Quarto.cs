using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Properties
{
    public class Quarto
    {
        #region Key
        public int Id { get; set; }
        public int Numero { get; set; }
        public string Tipo { get; set; }
        public int Capacidade { get; set; }
        public string Descricao { get; set; }
        public decimal ValorDiaria { get; set; }
        #endregion
    }
}
