using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventManager.Entidades
{
    public class CParticipante
    {
        public int IdParticipante { get; set; }
        public string NombreParticipante { get; set; }
        public List<CEvento> Eventos { get; set; } = new List<CEvento>();
    }
}
