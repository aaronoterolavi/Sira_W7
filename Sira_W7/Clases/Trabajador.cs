using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sira_W7.Clases
{
    public class Trabajador
    {
        public string Nombre { get; set; }
        public string cod_Area { get; set; }
        public string vNombre { get; set; }
        public string numerodocumento { get; set; }
        public int cantidad { get; set; }
        public Byte[] huella { get; set; }
        public string vMensaje { get; set; }
        public string tipo { get; set; }
        public string Papeleta { get; set; }
        public string Motivo { get; set; }
    }
}
