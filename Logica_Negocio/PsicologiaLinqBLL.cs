using System;
using System.Collections.Generic;
using Acceso_Datos;
using Entidades;

namespace Logica_Negocio
{
    /// <summary>
    /// SESIONES 08 y 09: Lógica de Negocio para Bienestar y Psicología empleando LINQ to SQL.
    /// </summary>
    public class PsicologiaLinqBLL
    {
        private readonly PsicologiaLinqDAL _psicologiaDal = new PsicologiaLinqDAL();

        public List<AtencionPsicologiaVista> ListarAtenciones(string filtroDni = null, string filtroEstado = null)
        {
            return _psicologiaDal.ListarAtencionesPsicologia(filtroDni, filtroEstado);
        }

        public RespuestaTransaccion RegistrarAtencion(string dniPaciente, string nombres, string apellidos, string motivoConsulta, string observacionNotas, string estadoAtencion)
        {
            if (string.IsNullOrWhiteSpace(dniPaciente) || dniPaciente.Trim().Length != 8)
            {
                return new RespuestaTransaccion(false, "El DNI del estudiante debe tener exactamente 8 dígitos.");
            }
            if (string.IsNullOrWhiteSpace(nombres) || string.IsNullOrWhiteSpace(apellidos))
            {
                return new RespuestaTransaccion(false, "Los nombres y apellidos del estudiante son obligatorios.");
            }
            if (string.IsNullOrWhiteSpace(motivoConsulta))
            {
                return new RespuestaTransaccion(false, "El motivo de la consulta psicológica es obligatorio.");
            }

            return _psicologiaDal.RegistrarAtencionPsicologia(dniPaciente, nombres, apellidos, motivoConsulta, observacionNotas, estadoAtencion);
        }

        public RespuestaTransaccion ActualizarEstado(int idAtencionPsico, string nuevoEstado, string nuevasNotas)
        {
            if (idAtencionPsico <= 0)
            {
                return new RespuestaTransaccion(false, "Identificador de atención psicológica no válido.");
            }
            return _psicologiaDal.ActualizarEstadoAtencion(idAtencionPsico, nuevoEstado, nuevasNotas);
        }
    }
}
