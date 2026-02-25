using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Properties
{
    public class Agendar
    {
        #region Key
        public int Id { get; set; }
        #endregion
        #region Properties
        public string Status { get; set; } 
        public decimal ValorTotal { get; set; }
        public Hospede Hospede { get; set; }
        public List<Quarto> Quartos { get; set; } = new();
        public DateTime DataEntrada { get; set; }
        public DateTime DataSaida { get; set; }

        #endregion
    }
}
