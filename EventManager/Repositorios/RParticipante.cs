using EventManager.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventManager.Repositorios
{
    public class RParticipante
    {
        public static List<CParticipante> participantes = new List<CParticipante>();

        public List<CParticipante> ListarTodosLosParticipantes()
        {
            return participantes;
        }

        public void RegistrarParticipante(CParticipante participante)
        {
            participantes.Add(participante);
        }
    }
}
