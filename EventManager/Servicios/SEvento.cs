using EventManager.Entidades;
using EventManager.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventManager.Servicios
{
    public class SEvento
    {
        REvento rEvento = new REvento();

        public List<CEvento> ListarTodosLosEventos()
        {
            return rEvento.ListarTodosLosEventos();
        }
        public bool EventoExiste(int nuevoIdEvento)
        {
            return rEvento.ListarTodosLosEventos().Exists(delegate (CEvento evento)
            {
                return evento.IdEvento == nuevoIdEvento;
            });
        }
        public void RegistrarEvento(CEvento evento)
        {
            rEvento.RegistrarEvento(evento);
        }
    }
}
