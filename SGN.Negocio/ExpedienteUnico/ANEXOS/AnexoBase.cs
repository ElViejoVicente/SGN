using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGN.Negocio.ExpedienteUnico.ANEXOS
{
    public  class AnexoBase
    {


        public Dictionary<string, string> DocumentosSeleccionados { get; set; } = new Dictionary<string, string>();

        public bool FirmaNotario = false;

        public bool ExistenBeneficiarios = false;

        public bool MostrarSegundaRejilla = false;

        public DateTime FechaImpresion = DateTime.Now;



    }
}
