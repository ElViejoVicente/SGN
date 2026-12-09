using DevExpress.Web;
using DevExpress.Web.Internal.XmlProcessor;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using DevExpress.XtraEditors.Filtering.Templates;
using SGN.Negocio.CRUD;
using SGN.Negocio.Expediente;
using SGN.Negocio.ExpedienteUnico;
using SGN.Negocio.ExpedienteUnico.ANEXOS;
using SGN.Negocio.Operativa;
using SGN.Negocio.ORM;
using SGN.Web.Catalogos;
using SGN.Web.Controles.Servidor;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SGN.Web.ExpedienteUnico
{
    public partial class PanelExpedienteUnicoV2 : PageBase
    {
        #region Propiedades
        DatosCrud datosCrud = new DatosCrud();
        DatosExpedienteUnico datosExpUnico = new DatosExpedienteUnico();

        public List<ListaExpedienteUnicoV2> lsExpedienteUnico
        {
            get

            {
                List<ListaExpedienteUnicoV2> sseListaExpediente = new List<ListaExpedienteUnicoV2>();
                if (this.Session["ListaExpedienteUnicoV2"] != null)
                {
                    sseListaExpediente = (List<ListaExpedienteUnicoV2>)this.Session["ListaExpedienteUnicoV2"];
                }

                return sseListaExpediente;
            }
            set
            {
                this.Session["ListaExpedienteUnicoV2"] = value;
            }

        }

        public List<Cat_Paises> catPaises
        {
            get

            {
                List<Cat_Paises> sseCatPaises = new List<Cat_Paises>();
                if (this.Session["sseCatPaises"] != null)
                {
                    sseCatPaises = (List<Cat_Paises>)this.Session["sseCatPaises"];
                }

                return sseCatPaises;
            }
            set
            {
                this.Session["sseCatPaises"] = value;
            }

        }

        public List<Cat_Anexos> CatAnexos
        {
            get

            {
                List<Cat_Anexos> sseCatAnexos = new List<Cat_Anexos>();
                if (this.Session["sseCatAnexos"] != null)
                {
                    sseCatAnexos = (List<Cat_Anexos>)this.Session["sseCatAnexos"];
                }

                return sseCatAnexos;
            }
            set
            {
                this.Session["sseCatAnexos"] = value;
            }

        }



        public List<Cat_DocumentosPorAnexo> CatDocumentosPorAnexo
        {
            get

            {
                List<Cat_DocumentosPorAnexo> sseCatDocumentosPorAnexo = new List<Cat_DocumentosPorAnexo>();
                if (this.Session["sseCatDocumentosPorAnexo"] != null)
                {
                    sseCatDocumentosPorAnexo = (List<Cat_DocumentosPorAnexo>)this.Session["sseCatDocumentosPorAnexo"];
                }

                return sseCatDocumentosPorAnexo;
            }
            set
            {
                this.Session["sseCatDocumentosPorAnexo"] = value;
            }

        }



        public ExpedienteUnicoControl ExpedienteControlSeleccionado
        {
            get

            {
                ExpedienteUnicoControl ssExpedienteUnicoControl = null;
                if (this.Session["ssExpedienteUnicoControl"] != null)
                {
                    ssExpedienteUnicoControl = (ExpedienteUnicoControl)Session["ssExpedienteUnicoControl"];
                }

                return ssExpedienteUnicoControl;
            }
            set
            {
                this.Session["ssExpedienteUnicoControl"] = value;
            }

        }


        public AnexoBase AnexoSeleccionado
        {
            get

            {
                AnexoBase ssAnexoSeleccionado = null;
                if (this.Session["ssAnexoSeleccionado"] != null)
                {
                    ssAnexoSeleccionado = (AnexoBase)Session["ssAnexoSeleccionado"];
                }

                return ssAnexoSeleccionado;
            }
            set
            {
                this.Session["ssAnexoSeleccionado"] = value;
            }

        }


        private int IdRegistroSeleccionado
        {
            get { return Session["IdRegistroExpedienteUnicoV2"] == null ? 0 : Convert.ToInt32(Session["IdRegistroExpedienteUnicoV2"]); }
            set { Session["IdRegistroExpedienteUnicoV2"] = value; }
        }

        #endregion

        #region Funciones
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            if (AnexoSeleccionado != null) CrearFormularioAnexo(AnexoSeleccionado);
        }
        private void DameCatalogos()

        {
            try
            {

                catPaises = datosCrud.ConsultaCatPaises();

                CatAnexos = datosCrud.ConsultaCatAnexos().Where(x => x.Activo).ToList();

                CatDocumentosPorAnexo = datosCrud.ConsultaCatDocumentosPorAnexo().Where(x => x.Activo).ToList();

                //  cbPaisNacimiento.



            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        private void CargarDatos()
        {


            //limpieza de la variable que se puede quedar en sessionstate 
            ExpedienteControlSeleccionado = null;
            AnexoSeleccionado = null;
            IdRegistroSeleccionado = 0;


            lsExpedienteUnico = datosExpUnico.DameListaExpedienteUnicoV2(fechaInicial: dtFechaInicio.Date, fechaFinal: dtFechaFin.Date,
                   todasLasFechas: false).OrderByDescending(x => x.FechaIngreso).ToList();// cargamos todos los registros

            ActualizarKpi();
            gvExpedienteUnico.DataBind();
            return;

        }

        protected string GetNombreCompleto(object nombres, object apellidoPaterno, object apellidoMaterno)
        {
            return string.Join(" ", new[] { Convert.ToString(nombres), Convert.ToString(apellidoPaterno), Convert.ToString(apellidoMaterno) }.Where(x => !string.IsNullOrWhiteSpace(x))).Trim();
        }

        protected string GetDescripcionParticipante(object rol, object sexo, object ocupacion)
        {
            string textoSexo = Convert.ToString(sexo).Equals("F", StringComparison.OrdinalIgnoreCase) ? "F" : "M";
            return string.Format("{0} · {1} · {2}", Convert.ToString(rol), textoSexo, Convert.ToString(ocupacion));
        }

        protected bool TieneExpediente(object idExpedienteUnico) { return !string.IsNullOrWhiteSpace(Convert.ToString(idExpedienteUnico)); }
        protected bool TieneActividadVulnerable(object actividadVulnerable) { return !string.IsNullOrWhiteSpace(Convert.ToString(actividadVulnerable)); }

        protected string GetAnexo(object nombreAnexo, object idExpedienteUnico)
        {
            string anexo = Convert.ToString(nombreAnexo);
            return string.IsNullOrWhiteSpace(anexo) ? Convert.ToString(idExpedienteUnico) : anexo;
        }

        protected string FormatFecha(object valor)
        {
            DateTime fecha;
            return DateTime.TryParse(Convert.ToString(valor), out fecha) && fecha.Year > 1900 ? fecha.ToString("dd/MM/yyyy HH:mm") : "Sin fecha";
        }

        protected string GetTextoEncabezado(string groupText)
        {
            int separador = groupText.IndexOf(':');
            string encabezado = separador >= 0 ? groupText.Substring(separador + 1).Trim() : groupText;
            return HttpUtility.HtmlDecode(encabezado);
        }

        private void ActualizarKpi()
        {
            int expedientes = lsExpedienteUnico
                .Select(x => x.IdExpediente)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count();
            int conAnexo = lsExpedienteUnico.Count(x => !string.IsNullOrWhiteSpace(x.IdExpedienteUnico));
            int sinAnexo = lsExpedienteUnico.Count - conAnexo;
            decimal cumplimiento = lsExpedienteUnico.Count == 0 ? 0 : (decimal)conAnexo / lsExpedienteUnico.Count * 100;

            lblKpiExpedientes.Text = expedientes.ToString("N0");
            lblKpiSinAnexo.Text = sinAnexo.ToString("N0");
            lblKpiConAnexo.Text = conAnexo.ToString("N0");
            lblKpiCumplimiento.Text = cumplimiento.ToString("0.#") + "%";

            gvExpedienteUnico.JSProperties["cp_KpiExpedientes"] = lblKpiExpedientes.Text;
            gvExpedienteUnico.JSProperties["cp_KpiSinAnexo"] = lblKpiSinAnexo.Text;
            gvExpedienteUnico.JSProperties["cp_KpiConAnexo"] = lblKpiConAnexo.Text;
            gvExpedienteUnico.JSProperties["cp_KpiCumplimiento"] = lblKpiCumplimiento.Text;
        }

        private ListaExpedienteUnicoV2 RegistroSeleccionado
        {
            get { return lsExpedienteUnico.FirstOrDefault(x => x.IdRegistro == IdRegistroSeleccionado); }
        }

        private Type ObtenerTipoAnexo(Cat_Anexos catalogo)
        {
            if (catalogo == null || string.IsNullOrWhiteSpace(catalogo.ClassInterna)) return null;

            Assembly assemblyAnexos = typeof(AnexoBase).Assembly;
            string nombreConfigurado = HttpUtility.HtmlDecode(catalogo.ClassInterna).Trim();
            nombreConfigurado = nombreConfigurado.Replace("global::", string.Empty);

            // Primero intenta resolver ClassInterna como nombre completo.
            Type tipo = assemblyAnexos.GetType(nombreConfigurado, false, true);
            if (tipo != null && typeof(AnexoBase).IsAssignableFrom(tipo)) return tipo;

            // El catálogo también puede contener una ruta, extensión .cs o solamente el nombre de clase.
            string nombreSimple = nombreConfigurado.Split(',')[0].Replace('\\', '/');
            nombreSimple = nombreSimple.Substring(nombreSimple.LastIndexOf('/') + 1);
            if (nombreSimple.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
                nombreSimple = nombreSimple.Substring(0, nombreSimple.Length - 3);
            if (nombreSimple.Contains("."))
                nombreSimple = nombreSimple.Substring(nombreSimple.LastIndexOf('.') + 1);

            string nombreNormalizado = Regex.Replace(nombreSimple, "[^a-zA-Z0-9]", string.Empty);
            tipo = assemblyAnexos.GetTypes().FirstOrDefault(x =>
                x.IsClass && !x.IsAbstract && typeof(AnexoBase).IsAssignableFrom(x) &&
                string.Equals(Regex.Replace(x.Name, "[^a-zA-Z0-9]", string.Empty), nombreNormalizado, StringComparison.OrdinalIgnoreCase));

            return tipo;
        }

        private void AbrirModal(int idRegistro)
        {
            IdRegistroSeleccionado = idRegistro;
            ListaExpedienteUnicoV2 registro = RegistroSeleccionado;
            if (registro == null) throw new InvalidOperationException("No fue posible localizar el participante seleccionado.");

            CargarDatosPersona(registro);
            ExpedienteControlSeleccionado = null;
            AnexoSeleccionado = null;
            phCamposAnexo.Controls.Clear();
            cblDocumentosAnexo.Items.Clear();
            hidDocumentosAnexo["Seleccionados"] = new object[0];
            cbAnexo.DataBind();
            cbAnexo.SelectedIndex = -1;
            txtInstrumento.Text = string.Empty;
            txtVolumen.Text = string.Empty;
            dtFechaImpresion.Date = DateTime.Today;
            chkFirmaNotario.Checked = false;
            txtActividadVulnerable.Text = registro.ActividadVulnerable;
            pcExpediente.ActiveTabIndex = 0;

            if (!string.IsNullOrWhiteSpace(registro.IdExpedienteUnico))
            {
                ExpedienteControlSeleccionado = datosCrud.ConsultaExpedienteUnicoControl(registro.IdExpedienteUnico, 0);
                if (ExpedienteControlSeleccionado == null) throw new InvalidOperationException("No se encontró la versión vigente del expediente.");

                Cat_Anexos catalogo = CatAnexos.FirstOrDefault(x => string.Equals(x.NombreAnexo, ExpedienteControlSeleccionado.NombreDelAnexo, StringComparison.OrdinalIgnoreCase));
                Type tipo = ObtenerTipoAnexo(catalogo);
                if (catalogo == null || tipo == null)
                    throw new InvalidOperationException("El anexo guardado no tiene una clase interna válida. ClassInterna: " + (catalogo == null ? "sin catálogo" : catalogo.ClassInterna));

                AnexoSeleccionado = string.IsNullOrWhiteSpace(ExpedienteControlSeleccionado.AnexoSnapshot)
                    ? (AnexoBase)Activator.CreateInstance(tipo)
                    : DeserializarAnexo(ExpedienteControlSeleccionado.AnexoSnapshot, tipo, catalogo.IdAnexo);
                cbAnexo.Value = catalogo.IdAnexo;
                txtInstrumento.Text = ExpedienteControlSeleccionado.Instrumento;
                txtVolumen.Text = ExpedienteControlSeleccionado.Volumen;
                dtFechaImpresion.Date = AnexoSeleccionado.FechaImpresion.Date;
                chkFirmaNotario.Checked = AnexoSeleccionado.FirmaNotario;
                txtActividadVulnerable.Text = ExpedienteControlSeleccionado.ActividadVulnerable;
                CrearFormularioAnexo(AnexoSeleccionado);
                CargarDocumentosAnexo(catalogo.IdAnexo, AnexoSeleccionado.DocumentosSeleccionados);
            }
        }

        private void CargarDatosPersona(ListaExpedienteUnicoV2 registro)
        {
            lblPersonaNombre.Text = GetNombreCompleto(registro.Nombres, registro.ApellidoPaterno, registro.ApellidoMaterno);
            txtPersonaRol.Text = registro.RolOperacion;
            txtPersonaSexo.Text = registro.Sexo == "F" ? "Femenino" : registro.Sexo == "M" ? "Masculino" : registro.Sexo;
            txtPersonaFechaNacimiento.Text = registro.FechaNacimiento.Year > 1900 ? registro.FechaNacimiento.ToString("dd/MM/yyyy") : string.Empty;
            txtPersonaEdad.Text = registro.FechaNacimiento.Year > 1900 ? CalcularEdad(registro.FechaNacimiento) + " años" : string.Empty;
            txtPersonaOcupacion.Text = registro.Ocupacion;
            txtOperacion.Text = string.Join(" - ", new[] { registro.TextoActo, registro.TextoVariante }.Where(x => !string.IsNullOrWhiteSpace(x)));
            txtNumeroExpediente.Text = registro.IdExpediente;
            txtEstado.Text = string.IsNullOrWhiteSpace(registro.IdExpedienteUnico) ? "Pendiente de generación" : registro.TextoEstatus;
            txtUsuarioResponsable.Text = string.IsNullOrWhiteSpace(registro.UsuarioAutor) ? UsuarioPagina.Nombre : registro.UsuarioAutor;
        }

        private int CalcularEdad(DateTime fechaNacimiento)
        {
            int edad = DateTime.Today.Year - fechaNacimiento.Year;
            if (fechaNacimiento.Date > DateTime.Today.AddYears(-edad)) edad--;
            return edad;
        }

        private void SeleccionarAnexo(string idAnexo)
        {
            Cat_Anexos catalogo = CatAnexos.FirstOrDefault(x => x.IdAnexo == idAnexo);
            Type tipo = ObtenerTipoAnexo(catalogo);
            if (tipo == null)
                throw new InvalidOperationException("No se encontró la clase del anexo. ClassInterna: " + (catalogo == null ? "sin catálogo" : catalogo.ClassInterna));

            AnexoSeleccionado = (AnexoBase)Activator.CreateInstance(tipo);
            PrecargarCamposAnexo(AnexoSeleccionado);
            phCamposAnexo.Controls.Clear();
            cbAnexo.DataBind();
            cbAnexo.Value = idAnexo;
            CrearFormularioAnexo(AnexoSeleccionado);
            CargarDocumentosAnexo(idAnexo, AnexoSeleccionado.DocumentosSeleccionados);
            pcExpediente.ActiveTabIndex = 1;
        }

        private void CargarDocumentosAnexo(string idAnexo, IDictionary<string, string> seleccionados)
        {
            List<Cat_DocumentosPorAnexo> documentos = CatDocumentosPorAnexo
                .Where(x => x.Activo && string.Equals(x.IdAnexo, idAnexo, StringComparison.OrdinalIgnoreCase))
                .OrderBy(x => x.TextoDocuemento)
                .ToList();

            cblDocumentosAnexo.DataSource = documentos;
            cblDocumentosAnexo.DataBind();
            string[] valoresSeleccionados = seleccionados == null ? new string[0] : seleccionados.Keys.ToArray();
            hidDocumentosAnexo["Seleccionados"] = valoresSeleccionados.Cast<object>().ToArray();
            if (seleccionados == null) return;

            foreach (ListEditItem item in cblDocumentosAnexo.Items)
                item.Selected = seleccionados.ContainsKey(Convert.ToString(item.Value));
        }

        private AnexoBase DeserializarAnexo(string snapshot, Type tipo, string idAnexo)
        {
            try
            {
                AnexoBase anexo = (AnexoBase)JsonConvert.DeserializeObject(snapshot, tipo);
                if (anexo.DocumentosSeleccionados == null) anexo.DocumentosSeleccionados = new Dictionary<string, string>();
                return anexo;
            }
            catch (JsonSerializationException)
            {
                // Compatibilidad con snapshots anteriores, donde DocumentosSeleccionados era List<string>.
                JObject json = JObject.Parse(snapshot);
                JToken documentosLegacy = json["DocumentosSeleccionados"];
                json.Remove("DocumentosSeleccionados");
                AnexoBase anexo = (AnexoBase)json.ToObject(tipo);
                anexo.DocumentosSeleccionados = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                JArray lista = documentosLegacy as JArray;
                if (lista != null)
                {
                    foreach (JToken token in lista)
                    {
                        string valor = Convert.ToString(token);
                        Cat_DocumentosPorAnexo catalogo = CatDocumentosPorAnexo.FirstOrDefault(x =>
                            string.Equals(x.IdAnexo, idAnexo, StringComparison.OrdinalIgnoreCase) &&
                            (string.Equals(x.IdDocumento, valor, StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(x.TextoDocuemento, valor, StringComparison.OrdinalIgnoreCase)));
                        anexo.DocumentosSeleccionados[catalogo == null ? valor : catalogo.IdDocumento] = catalogo == null ? valor : catalogo.TextoDocuemento;
                    }
                }
                return anexo;
            }
        }

        private void PrecargarCamposAnexo(AnexoBase anexo)
        {
            AnexoMapeo metadata = ObtenerMapeoAnexo(anexo.GetType().Name);
            if (metadata.CamposOrigen.Count == 0) return;

            DatosParticipantes participante = datosCrud.ConsultaDatosParticipantes(IdRegistroSeleccionado);
            if (participante == null)
                throw new InvalidOperationException("No fue posible consultar los datos del participante para precargar el anexo.");

            foreach (KeyValuePair<string, string> mapeo in metadata.CamposOrigen)
            {
                PropertyInfo propiedadDestino = anexo.GetType().GetProperty(mapeo.Key, BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase);
                PropertyInfo propiedadOrigen = typeof(DatosParticipantes).GetProperty(mapeo.Value, BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase);
                if (propiedadDestino == null) continue;
                if (propiedadOrigen == null)
                    throw new InvalidOperationException("El campo origen '" + mapeo.Value + "' configurado para '" + mapeo.Key + "' no existe en DatosParticipantes.");

                object valorOrigen = propiedadOrigen.GetValue(participante, null);
                if (valorOrigen == null) continue;
                Type tipoDestino = Nullable.GetUnderlyingType(propiedadDestino.PropertyType) ?? propiedadDestino.PropertyType;
                object valorDestino;
                if (tipoDestino == typeof(string) && valorOrigen is DateTime)
                {
                    DateTime fecha = (DateTime)valorOrigen;
                    valorDestino = fecha.Year > 1900 ? fecha.ToString("dd/MM/yyyy") : string.Empty;
                }
                else
                {
                    valorDestino = tipoDestino == typeof(string) ? Convert.ToString(valorOrigen) : Convert.ChangeType(valorOrigen, tipoDestino);
                }
                propiedadDestino.SetValue(anexo, valorDestino, null);
            }
        }

        private void CrearFormularioAnexo(AnexoBase anexo)
        {
            phCamposAnexo.Controls.Clear();
            if (anexo == null) return;

            AnexoMapeo metadata = ObtenerMapeoAnexo(anexo.GetType().Name);
            Panel contenedor = new Panel { ID = "dynamicFields", CssClass = "dynamic-form-grid" };
            Panel contenedorGrupo = new Panel { ID = "dynamicGroupedFields", CssClass = "dynamic-form-grid" };
            foreach (PropertyInfo propiedad in anexo.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public).Where(x => x.CanRead && x.CanWrite && x.DeclaringType != typeof(AnexoBase) && (x.PropertyType == typeof(string) || !typeof(IEnumerable).IsAssignableFrom(x.PropertyType))))
            {
                string etiquetaCampo = ObtenerEtiquetaCampo(propiedad.Name, metadata);
                bool perteneceGrupo = metadata.PerteneceAlGrupo(etiquetaCampo);
                if (perteneceGrupo) etiquetaCampo = etiquetaCampo.Substring(etiquetaCampo.IndexOf(':') + 1).Trim();

                Panel campo = new Panel { ID = "field_" + propiedad.Name, CssClass = "modal-field dynamic-field" };
                ASPxLabel etiqueta = new ASPxLabel { ID = "label_" + propiedad.Name, Text = etiquetaCampo, CssClass = "dynamic-label" };
                ASPxEdit editor = CrearEditor(propiedad, propiedad.GetValue(anexo, null));
                if (perteneceGrupo && metadata.GrupoOpcional)
                    editor.ValidationSettings.ValidationGroup = "SegundaRejilla";
                campo.Controls.Add(etiqueta);
                campo.Controls.Add(editor);
                (perteneceGrupo ? contenedorGrupo : contenedor).Controls.Add(campo);
            }
            phCamposAnexo.Controls.Add(contenedor);
            if (contenedorGrupo.Controls.Count > 0)
            {
                Panel seccion = new Panel { ID = "dynamicGroupSection", CssClass = "dynamic-group-section" };
                seccion.Controls.Add(new ASPxLabel { ID = "dynamicGroupTitle", Text = metadata.TituloGrupo, CssClass = "dynamic-group-title" });
                if (metadata.GrupoOpcional)
                {
                    ASPxCheckBox casilla = new ASPxCheckBox
                    {
                        ID = "chkSegundaRejilla",
                        ClientInstanceName = "chkSegundaRejilla",
                        Text = "Mostrar campos de residencia en el extranjero (si esta opción está deshabilitada, no se incluirán en el reporte)",
                        Checked = anexo.MostrarSegundaRejilla
                    };
                    casilla.ClientSideEvents.Init = "actualizarSegundaRejilla";
                    casilla.ClientSideEvents.CheckedChanged = "actualizarSegundaRejilla";
                    seccion.Controls.Add(casilla);
                }
                seccion.Controls.Add(contenedorGrupo);
                phCamposAnexo.Controls.Add(seccion);
            }

            if (anexo is Anexo10 anexo10)
                CrearSeccionDependientes(anexo10);
        }

        private void CrearSeccionDependientes(Anexo10 anexo)
        {
            Panel seccion = new Panel { ID = "dependentsSection", CssClass = "dynamic-group-section" };
            seccion.Controls.Add(new ASPxLabel { ID = "dependentsTitle", Text = "II. DEPENDIENTES ECONOMICOS", CssClass = "dynamic-group-title" });
            List<ListaDependientesEconomicos> dependientes = anexo.ListaDependientesEconomicos ?? new List<ListaDependientesEconomicos>();
            string[] propiedades = { "Nombres", "ApellidoPaterno", "ApellidoMaterno", "Curp", "Rfc", "Parentesco" };
            string[] etiquetas = { "NOMBRE", "PRIMER APELLIDO", "SEGUNDO APELLIDO", "CLAVE UNICA DE REGISTRO DE POBLACION DEL DEPENDIENTE ECONOMICO", "CLAVE DE REGISTRO FEDERAL DE CONTRIBUYENTES", "PARENTESCO" };
            for (int i = 0; i < dependientes.Count; i++)
            {
                Panel bloque = new Panel { ID = "dependentBlock_" + i, CssClass = "dependent-block" };
                bloque.Controls.Add(new ASPxLabel { ID = "dependentTitle_" + i, Text = "Dependiente económico " + (i + 1), CssClass = "dynamic-label" });
                Panel campos = new Panel { ID = "dependentFields_" + i, CssClass = "dynamic-form-grid" };
                for (int j = 0; j < propiedades.Length; j++)
                {
                    PropertyInfo propiedad = typeof(ListaDependientesEconomicos).GetProperty(propiedades[j]);
                    Panel campo = new Panel { ID = "dependentField_" + i + "_" + propiedades[j], CssClass = "modal-field dynamic-field" };
                    campo.Controls.Add(new ASPxLabel { ID = "dependentLabel_" + i + "_" + propiedades[j], Text = etiquetas[j], CssClass = "dynamic-label" });
                    ASPxEdit editor = CrearEditor(propiedad, propiedad.GetValue(dependientes[i], null));
                    editor.ID = "dep_" + i + "_" + propiedades[j];
                    editor.ValidationSettings.ValidationGroup = "Dependientes";
                    campo.Controls.Add(editor);
                    campos.Controls.Add(campo);
                }
                bloque.Controls.Add(campos);
                ASPxButton quitar = new ASPxButton { ID = "removeDependent_" + i, Text = "Quitar dependiente", AutoPostBack = false };
                quitar.ClientSideEvents.Click = "function(s,e){ejecutarCallbackExpediente('DependienteQuitar|" + i + "');}";
                bloque.Controls.Add(quitar);
                seccion.Controls.Add(bloque);
            }
            ASPxButton agregar = new ASPxButton { ID = "addDependent", Text = "Agregar beneficiario", AutoPostBack = false };
            agregar.ClientSideEvents.Click = "function(s,e){ejecutarCallbackExpediente('DependienteAgregar');}";
            seccion.Controls.Add(agregar);
            phCamposAnexo.Controls.Add(seccion);
        }

        private void LeerDependientesDelFormulario(Anexo10 anexo)
        {
            List<ListaDependientesEconomicos> dependientes = new List<ListaDependientesEconomicos>();
            string[] propiedades = { "Nombres", "ApellidoPaterno", "ApellidoMaterno", "Curp", "Rfc", "Parentesco" };
            for (int i = 0; ; i++)
            {
                if (BuscarControl(phCamposAnexo, "dep_" + i + "_Nombres") == null) break;
                ListaDependientesEconomicos dependiente = new ListaDependientesEconomicos();
                foreach (string nombre in propiedades)
                {
                    PropertyInfo propiedad = typeof(ListaDependientesEconomicos).GetProperty(nombre);
                    ASPxEdit editor = BuscarControl(phCamposAnexo, "dep_" + i + "_" + nombre) as ASPxEdit;
                    propiedad.SetValue(dependiente, editor == null ? string.Empty : Convert.ToString(ObtenerValorEditor(editor, propiedad)) ?? string.Empty, null);
                }
                dependientes.Add(dependiente);
            }
            anexo.ListaDependientesEconomicos = dependientes;
        }

        private ASPxEdit CrearEditor(PropertyInfo propiedad, object valor)
        {
            ASPxEdit editor;
            Type tipo = Nullable.GetUnderlyingType(propiedad.PropertyType) ?? propiedad.PropertyType;
            if (EsCampoFecha(propiedad))
            {
                ASPxDateEdit fecha = new ASPxDateEdit { DisplayFormatString = "dd/MM/yyyy", EditFormatString = "dd/MM/yyyy" };
                DateTime fechaValor;
                if (valor != null && DateTime.TryParse(Convert.ToString(valor), out fechaValor)) fecha.Date = fechaValor;
                editor = fecha;
            }
            else if (EsEntero(tipo))
            {
                ASPxSpinEdit entero = new ASPxSpinEdit { NumberType = SpinEditNumberType.Integer, MinValue = decimal.MinValue, MaxValue = decimal.MaxValue };
                if (valor != null && !string.IsNullOrWhiteSpace(Convert.ToString(valor))) entero.Value = valor;
                editor = entero;
            }
            else if (EsDecimal(tipo))
            {
                ASPxSpinEdit numero = new ASPxSpinEdit { NumberType = SpinEditNumberType.Float, DecimalPlaces = 2, MinValue = decimal.MinValue, MaxValue = decimal.MaxValue };
                if (valor != null && !string.IsNullOrWhiteSpace(Convert.ToString(valor))) numero.Value = valor;
                editor = numero;
            }
            else
            {
                ASPxTextBox texto = new ASPxTextBox { Text = Convert.ToString(valor) };
                if (propiedad.Name.IndexOf("correo", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    texto.ValidationSettings.RegularExpression.ValidationExpression = @"^[^\s@]+@[^\s@]+\.[^\s@]+$";
                    texto.ValidationSettings.RegularExpression.ErrorText = "Capture un correo electrónico válido.";
                }
                editor = texto;
            }

            editor.ID = "fld_" + propiedad.Name;
            editor.Width = Unit.Percentage(100);
            editor.ValidationSettings.ValidationGroup = "Anexo";
            editor.ValidationSettings.Display = Display.Dynamic;
            editor.ValidationSettings.RequiredField.IsRequired = true;
            editor.ValidationSettings.RequiredField.ErrorText = "Campo obligatorio.";
            return editor;
        }

        private bool EsCampoFecha(PropertyInfo propiedad)
        {
            Type tipo = Nullable.GetUnderlyingType(propiedad.PropertyType) ?? propiedad.PropertyType;
            return tipo == typeof(DateTime) || (tipo == typeof(string) && propiedad.Name.IndexOf("Fecha", StringComparison.OrdinalIgnoreCase) >= 0 && propiedad.Name.IndexOf("ORfc", StringComparison.OrdinalIgnoreCase) < 0);
        }

        private bool EsEntero(Type tipo)
        {
            return tipo == typeof(byte) || tipo == typeof(short) || tipo == typeof(int) || tipo == typeof(long);
        }

        private bool EsDecimal(Type tipo)
        {
            return tipo == typeof(decimal) || tipo == typeof(double) || tipo == typeof(float);
        }

        private string ObtenerEtiquetaCampo(string propiedad, AnexoMapeo metadata)
        {
            string etiqueta;
            return metadata.Etiquetas.TryGetValue(propiedad, out etiqueta) ? etiqueta : Regex.Replace(propiedad, "([a-z0-9])([A-Z])", "$1 $2");
        }

        private AnexoMapeo ObtenerMapeoAnexo(string nombreClase)
        {
            Dictionary<string, AnexoMapeo> mapeos = CargarMapeosAnexos();
            AnexoMapeo metadata;
            return mapeos.TryGetValue(nombreClase, out metadata) ? metadata : new AnexoMapeo();
        }

        private Dictionary<string, AnexoMapeo> CargarMapeosAnexos()
        {
            const string cacheKey = "MapeosCamposAnexosV5";
            Dictionary<string, AnexoMapeo> cache = Application[cacheKey] as Dictionary<string, AnexoMapeo>;
            if (cache != null) return cache;
            cache = new Dictionary<string, AnexoMapeo>(StringComparer.OrdinalIgnoreCase);
            Assembly assembly = typeof(AnexoBase).Assembly;
            string recurso = assembly.GetManifestResourceNames().FirstOrDefault(x => x.EndsWith("MAPEO_CAMPOS_ANEXOS.md", StringComparison.OrdinalIgnoreCase));
            if (recurso != null)
            {
                using (Stream stream = assembly.GetManifestResourceStream(recurso))
                using (StreamReader reader = new StreamReader(stream))
                {
                    string linea;
                    List<string> clasesActuales = new List<string>();
                    while ((linea = reader.ReadLine()) != null)
                    {
                        Match encabezado = Regex.Match(linea, @"^##\s+Anexo(?<plural>s)?\s+(?<numero>.+)$", RegexOptions.IgnoreCase);
                        if (encabezado.Success)
                        {
                            string sufijo = Regex.Replace(encabezado.Groups["numero"].Value, @"\s+", string.Empty);
                            clasesActuales = encabezado.Groups["plural"].Success
                                ? new List<string>()
                                : new List<string> { "Anexo" + sufijo };
                            foreach (string clase in clasesActuales) if (!cache.ContainsKey(clase)) cache[clase] = new AnexoMapeo();
                            continue;
                        }

                        Match claseOrigen = Regex.Match(linea, @"^\|\s*\x60(?<clase>Anexo\w+)\x60\s*\|\s*\x60[^|\x60]+\.docx\x60\s*\|$", RegexOptions.IgnoreCase);
                        if (claseOrigen.Success)
                        {
                            string clase = claseOrigen.Groups["clase"].Value;
                            clasesActuales.Add(clase);
                            if (!cache.ContainsKey(clase)) cache[clase] = new AnexoMapeo();
                            continue;
                        }

                        Match campo = Regex.Match(linea, @"^\|\s*`(?<prop>[^`]+)`\s*\|\s*(?<label>[^|]+?)\s*\|(?:\s*(?<origen>[^|]*?)\s*\|)?$");
                        if (campo.Success && clasesActuales.Count > 0)
                        {
                            foreach (string clase in clasesActuales)
                            {
                                string propiedad = campo.Groups["prop"].Value.Trim();
                                cache[clase].Etiquetas[propiedad] = campo.Groups["label"].Value.Trim();
                                string origen = campo.Groups["origen"].Value.Trim();
                                if (!string.IsNullOrWhiteSpace(origen)) cache[clase].CamposOrigen[propiedad] = origen;
                            }
                            continue;
                        }

                        Match grupo = Regex.Match(linea, "^Agrupar.*?:\\s*\"(?<prefijo>[^\"]+)\"", RegexOptions.IgnoreCase);
                        Match titulo = Regex.Match(linea, "^llamar o titular.*?:\\s*\"(?<titulo>[^\"]+)\"", RegexOptions.IgnoreCase);
                        Match casilla = Regex.Match(linea, "^Agregar un checkBox.*?\"(?<grupo>[^\"]+)\"", RegexOptions.IgnoreCase);
                        foreach (string clase in clasesActuales)
                        {
                            AnexoMapeo metadata = cache[clase];
                            if (grupo.Success) metadata.PrefijoGrupo = grupo.Groups["prefijo"].Value.Trim();
                            if (titulo.Success) metadata.TituloGrupo = titulo.Groups["titulo"].Value.Trim();
                            if (casilla.Success && string.Equals(casilla.Groups["grupo"].Value, metadata.PrefijoGrupo, StringComparison.OrdinalIgnoreCase))
                                metadata.GrupoOpcional = true;
                        }
                    }
                }
            }
            Application[cacheKey] = cache;
            return cache;
        }

        private class AnexoMapeo
        {
            public Dictionary<string, string> Etiquetas { get; private set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            public Dictionary<string, string> CamposOrigen { get; private set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            public string PrefijoGrupo { get; set; }
            public string TituloGrupo { get; set; }
            public bool GrupoOpcional { get; set; }

            public bool PerteneceAlGrupo(string etiqueta)
            {
                return !string.IsNullOrWhiteSpace(PrefijoGrupo) &&
                    etiqueta.StartsWith(PrefijoGrupo + ":", StringComparison.OrdinalIgnoreCase);
            }
        }

        private void GuardarExpediente()
        {
            ListaExpedienteUnicoV2 registro = RegistroSeleccionado;
            if (registro == null || AnexoSeleccionado == null || cbAnexo.Value == null) throw new InvalidOperationException("Seleccione un anexo y capture sus campos obligatorios.");

            AnexoMapeo metadata = ObtenerMapeoAnexo(AnexoSeleccionado.GetType().Name);
            ASPxCheckBox casillaSegundaRejilla = BuscarControl(phCamposAnexo, "chkSegundaRejilla") as ASPxCheckBox;
            bool mostrarSegundaRejilla = metadata.GrupoOpcional && casillaSegundaRejilla != null && casillaSegundaRejilla.Checked;

            foreach (PropertyInfo propiedad in AnexoSeleccionado.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public).Where(x => x.CanWrite && x.DeclaringType != typeof(AnexoBase)))
            {
                if (propiedad.PropertyType != typeof(string) && typeof(IEnumerable).IsAssignableFrom(propiedad.PropertyType)) continue;
                string etiquetaCampo = ObtenerEtiquetaCampo(propiedad.Name, metadata);
                if (metadata.GrupoOpcional && !mostrarSegundaRejilla && metadata.PerteneceAlGrupo(etiquetaCampo))
                    continue;

                ASPxEdit editor = BuscarControl(phCamposAnexo, "fld_" + propiedad.Name) as ASPxEdit;
                object valor = ObtenerValorEditor(editor, propiedad);
                if (valor == null || string.IsNullOrWhiteSpace(Convert.ToString(valor)))
                    throw new InvalidOperationException("Todos los campos del anexo son obligatorios. Verifique: " + etiquetaCampo);
                propiedad.SetValue(AnexoSeleccionado, valor, null);
            }

            if (AnexoSeleccionado is Anexo10 anexo10)
            {
                LeerDependientesDelFormulario(anexo10);
                for (int i = 0; i < anexo10.ListaDependientesEconomicos.Count; i++)
                    if (anexo10.ListaDependientesEconomicos[i].GetType().GetProperties().Any(p => string.IsNullOrWhiteSpace(Convert.ToString(p.GetValue(anexo10.ListaDependientesEconomicos[i], null)))))
                        throw new InvalidOperationException("Complete todos los campos del dependiente económico " + (i + 1) + ".");
            }

            string actividadVulnerable = ValidarActividadVulnerable(txtActividadVulnerable.Text);
            Cat_Anexos catalogo = CatAnexos.First(x => x.IdAnexo == Convert.ToString(cbAnexo.Value));
            AnexoSeleccionado.DocumentosSeleccionados = ObtenerDocumentosSeleccionados();
            AnexoSeleccionado.FirmaNotario = chkFirmaNotario.Checked;
            AnexoSeleccionado.MostrarSegundaRejilla = mostrarSegundaRejilla;
            AnexoSeleccionado.FechaImpresion = dtFechaImpresion.Value is DateTime fechaImpresion ? fechaImpresion.Date : DateTime.Today;
            bool esNuevo = ExpedienteControlSeleccionado == null || string.IsNullOrWhiteSpace(ExpedienteControlSeleccionado.IdExpedienteUnico);
            if (esNuevo) ExpedienteControlSeleccionado = new ExpedienteUnicoControl { FechaCreacionVersion = DateTime.Now };

            ExpedienteControlSeleccionado.NumExpediente = registro.IdExpediente;
            ExpedienteControlSeleccionado.UsuarioAutor = UsuarioPagina.Nombre;
            ExpedienteControlSeleccionado.FechaUltimaModificacion = DateTime.Now;
            ExpedienteControlSeleccionado.NombreDelAnexo = catalogo.NombreAnexo;
            ExpedienteControlSeleccionado.Instrumento = txtInstrumento.Text;
            ExpedienteControlSeleccionado.Volumen = txtVolumen.Text;
            ExpedienteControlSeleccionado.ActividadVulnerable = actividadVulnerable;
            ExpedienteControlSeleccionado.AnexoSnapshot = JsonConvert.SerializeObject(AnexoSeleccionado);

            ExpedienteUnicoControl expedienteGuardado = ExpedienteControlSeleccionado;
            datosCrud.AltaExpedienteUnicoControl(ref expedienteGuardado);
            ExpedienteControlSeleccionado = expedienteGuardado;

            if (string.IsNullOrWhiteSpace(ExpedienteControlSeleccionado.IdExpedienteUnico))
                throw new InvalidOperationException("El expediente fue insertado, pero el procedimiento no devolvió el IdExpedienteUnico generado.");

            DatosParticipantes datosCliente = datosCrud.ConsultaDatosParticipantes(registro.IdRegistro);
            if (datosCliente == null)
                throw new InvalidOperationException("El expediente fue generado, pero no se encontró el participante con IdRegistro " + registro.IdRegistro + ".");

            datosCliente.IdExpedienteUnico = ExpedienteControlSeleccionado.IdExpedienteUnico;
            datosCrud.ActualizaDatosParticipantes(datosCliente);

            cpExpediente.JSProperties["cp_Guardado"] = string.Format("Anexo {0} correctamente. Id Expediente: {1}. Tipo de Anexo: {2}.", esNuevo ? "generado" : "actualizado", ExpedienteControlSeleccionado.IdExpedienteUnico, catalogo.NombreAnexo);
        }

        private static string ValidarActividadVulnerable(string valor)
        {
            string actividad = (valor ?? string.Empty).Trim();
            int caracteresSignificativos = actividad.Count(char.IsLetterOrDigit);
            if (actividad.Length < 10 || caracteresSignificativos < 3)
                throw new InvalidOperationException("La actividad vulnerable es obligatoria. Capture una descripción válida de al menos 10 caracteres.");
            return actividad;
        }

        private Dictionary<string, string> ObtenerDocumentosSeleccionados()
        {
            Dictionary<string, string> seleccionados = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            object valorHidden = hidDocumentosAnexo["Seleccionados"];
            IEnumerable valores = valorHidden as IEnumerable;
            if (valores == null || valorHidden is string) return seleccionados;

            string idAnexo = Convert.ToString(cbAnexo.Value);
            foreach (object valor in valores)
            {
                string idDocumento = Convert.ToString(valor);
                Cat_DocumentosPorAnexo documento = CatDocumentosPorAnexo.FirstOrDefault(x =>
                    string.Equals(x.IdAnexo, idAnexo, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(x.IdDocumento, idDocumento, StringComparison.OrdinalIgnoreCase));
                if (documento != null) seleccionados[documento.IdDocumento] = documento.TextoDocuemento;
            }
            return seleccionados;
        }

        private object ObtenerValorEditor(ASPxEdit editor, PropertyInfo propiedad)
        {
            if (editor == null) return null;
            Type tipo = Nullable.GetUnderlyingType(propiedad.PropertyType) ?? propiedad.PropertyType;

            ASPxDateEdit fecha = editor as ASPxDateEdit;
            if (fecha != null)
            {
                if (fecha.Value == null) return null;
                DateTime valorFecha = Convert.ToDateTime(fecha.Value);
                return tipo == typeof(string) ? (object)valorFecha.ToString("dd/MM/yyyy") : valorFecha;
            }

            ASPxSpinEdit numero = editor as ASPxSpinEdit;
            if (numero != null)
            {
                if (numero.Value == null) return null;
                return Convert.ChangeType(numero.Value, tipo);
            }

            ASPxTextBox texto = editor as ASPxTextBox;
            string valor = texto == null ? Convert.ToString(editor.Value).Trim() : texto.Text.Trim();
            if (propiedad.Name.IndexOf("correo", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                try { new MailAddress(valor); }
                catch { throw new InvalidOperationException("Capture un correo electrónico válido en " + ObtenerEtiquetaCampo(propiedad.Name, ObtenerMapeoAnexo(AnexoSeleccionado.GetType().Name))); }
            }
            return tipo == typeof(string) ? (object)valor : Convert.ChangeType(valor, tipo);
        }

        private Control BuscarControl(Control raiz, string id)
        {
            foreach (Control control in raiz.Controls)
            {
                if (control.ID == id) return control;
                Control encontrado = BuscarControl(control, id);
                if (encontrado != null) return encontrado;
            }
            return null;
        }

        #endregion

        #region Eventos

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Session["UsuarioConsultaLN"] = UsuarioPagina.Nombre;
                dtFechaInicio.Date = DateTime.Now.Date.AddDays(-15);
                dtFechaFin.Date = DateTime.Now.Date;
                DameCatalogos();
            }
        }

        protected void gvExpedienteUnico_DataBinding(object sender, EventArgs e)
        {
            ASPxGridView control = (ASPxGridView)sender;
            control.DataSource = lsExpedienteUnico;

        }

        protected void gvExpedienteUnico_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {

            if (e.Parameters == "CargarRegistros")
            {

                CargarDatos();
            }

        }

        protected void gvExpedienteUnico_ToolbarItemClick(object source, DevExpress.Web.Data.ASPxGridViewToolbarItemClickEventArgs e)
        {

        }

        protected void gvExpedienteUnico_HtmlDataCellPrepared(object sender, DevExpress.Web.ASPxGridViewTableDataCellEventArgs e)
        {

        }

        protected void cbAnexo_DataBinding(object sender, EventArgs e)
        {
            cbAnexo.DataSource = CatAnexos;
        }

        protected void cpExpediente_Callback(object sender, CallbackEventArgsBase e)
        {
            try
            {
                string[] partes = (e.Parameter ?? string.Empty).Split(new[] { '|' }, 2);
                switch (partes[0])
                {
                    case "Abrir":
                        AbrirModal(Convert.ToInt32(partes[1]));
                        break;
                    case "Anexo":
                        SeleccionarAnexo(partes[1]);
                        break;
                    case "Guardar":
                        GuardarExpediente();
                        break;
                    case "DependienteAgregar":
                    case "DependienteQuitar":
                        if (AnexoSeleccionado is Anexo10 anexo10)
                        {
                            anexo10.DocumentosSeleccionados = ObtenerDocumentosSeleccionados();
                            LeerDependientesDelFormulario(anexo10);
                            if (partes[0] == "DependienteAgregar") anexo10.ListaDependientesEconomicos.Add(new ListaDependientesEconomicos());
                            else if (partes.Length > 1 && int.TryParse(partes[1], out int indice) && indice >= 0 && indice < anexo10.ListaDependientesEconomicos.Count) anexo10.ListaDependientesEconomicos.RemoveAt(indice);
                            CrearFormularioAnexo(anexo10);
                            CargarDocumentosAnexo(Convert.ToString(cbAnexo.Value), anexo10.DocumentosSeleccionados);
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                cpExpediente.JSProperties["cp_Error"] = ex.Message;
            }
            finally
            {
                // El callback vuelve a renderizar ambas pestañas. Se hidrata nuevamente
                // la información de Persona aunque la pestaña activa sea Anexo.
                ListaExpedienteUnicoV2 participante = RegistroSeleccionado;
                if (participante != null)
                    CargarDatosPersona(participante);
            }
        }




        #endregion





    }
}
