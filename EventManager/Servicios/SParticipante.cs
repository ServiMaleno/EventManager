using EventManager.Repositorios;
using EventManager.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventManager.Servicios
{
    public class SParticipante
    {
        RParticipante rParticipante = new RParticipante();

        public List<CParticipante> ListarTodosLosParticipantes()
        {
            return rParticipante.ListarTodosLosParticipantes();
        }

        public bool ParticipanteExiste(int nuevoIdParticipante)
        {
            return rParticipante.ListarTodosLosParticipantes().Exists(delegate (CParticipante participante)
            {
                return participante.IdParticipante == nuevoIdParticipante;
            });
        }

        public void RegistrarParticipanteEnEvento(int IdEvento, CParticipante nuevoParticipante)
        {
            CEvento eventoEncontrado = REvento.eventos.Find(e => e.IdEvento == IdEvento);
            if (eventoEncontrado != null)
            {
                CParticipante participanteExistente = rParticipante.ListarTodosLosParticipantes().Find(p => p.IdParticipante == nuevoParticipante.IdParticipante);
                if (participanteExistente == null)
                {
                    rParticipante.ListarTodosLosParticipantes().Add(nuevoParticipante);
                    participanteExistente = nuevoParticipante;
                }
            }
            else
            {
                throw new Exception("Evento no encontrado");
            }
        }

        public List<CParticipante> ListarParticipantesConEventoEspecifico(string TipoEvento)
        {
            CEvento tipoEventoEncontrado = REvento.eventos.Find(e => e.TipoEvento == TipoEvento);
            if (tipoEventoEncontrado != null)
            {
                List<CParticipante> participantesEncontrados = rParticipante.ListarTodosLosParticipantes().FindAll(p => p.Eventos.Exists(ev => ev.TipoEvento == TipoEvento));
                return participantesEncontrados;
            }
            else
            {
                throw new Exception("Evento no encontrado.");
            }
        }
    }
}
