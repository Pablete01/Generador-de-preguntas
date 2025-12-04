using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public  class ArchivoCargado
    {
        public string Nombre { get; set; }
        public string Ruta { get; set; }
        public byte[] Contenido { get; set; }
    }
}
