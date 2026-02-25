using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Properties
{
    public class Hospede : Usuario
    {
        #region Key
        public int Id { get; set; }
        #endregion
        #region Properties
        public bool Desativado { get; set; }
        public string Telefone { get; set; }
        public string Codigo { get; set; }
        public DateOnly DataNascimento{ get; set; }
        #endregion
    }
}
