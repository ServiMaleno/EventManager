using EventManager.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace EventManager.Repositorios
{
    public class REvento
    {
        public static List<CEvento> eventos = new List<CEvento>();

        public List<CEvento> ListarTodosLosEventos()
        {
            return eventos;
        }

        public void RegistrarEvento(CEvento evento)
        {
            eventos.Add(evento);
        }
    }
}
