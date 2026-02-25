using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Properties
{
    public class Pagamento
    {
        #region Key
        public int Id { get; set; }
        #endregion
        #region Properties
        public decimal ValorFinal { get; set; }
        public string Status { get; set; }
        public string FormaPagamento { get; set; }
        public Agendar Agendar { get; set; }
        #endregion
    }
}
