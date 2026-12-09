# Mapeo de campos de anexos

Este documento relaciona cada clase con el archivo Word que originó sus propiedades. Solo se mapearon campos capturables de las rejillas; se excluyeron valores de ejemplo en azul y filas usadas únicamente como encabezados de sección.

`DocumentosSeleccionados` es un campo adicional solicitado para todas las clases y no proviene de una rejilla.

## Anexos 3

La misma estructura de rejillas se conserva por separado en las siguientes clases:

| Clase | Documento de origen |
|---|---|
| `Anexo3` | `ANEXO 3.docx` |
| `Anexo3ConApoderado` | `ANEXO 3 CON APODERADO.docx` |
| `Anexo3ConTestigoARuegoYEncargo` | `ANEXO 3 CON TESTIGO A RUEGO Y ENCARGO.docx` |
| `Anexo3GestorDeNegocios` | `ANEXO 3 GESTOR DE NEGOCIOS.docx` |
| `Anexo3PatriaPotestad` | `ANEXO 3 PATRIA POTESTAD.docx` |

| Propiedad | Etiqueta de la rejilla de origen | PreCargar con el Campo Origen|
|---|---|
| `ApellidoPaterno` | PRIMER APELLIDO  | ApellidoPaterno |
| `ApellidoMaterno` | SEGUNDO APELLIDO | ApellidoMaterno |
| `Nombres` | NOMBRE (S) | Nombres |
| `FechaNacimiento` | FECHA DE NACIMIENTO | FechaNacimiento |
| `PaisNacimiento` | PAIS DE NACIMIENTO |
| `PaisNacionalidad` | PAIS DE NACIONALIDAD |
| `ActividadOcupacionProfesion` | ACTIVIDAD, OCUPACION O PROFESION | Ocupacion |
| `DomicilioCalleAvenidaVia` | DOMICILIO - CALLE, AVENIDA O VIA |
| `NumeroExterior` | NUMERO EXTERIOR |
| `NumeroInterior` | NUMERO INTERIOR |
| `Colonia` | COLONIA |
| `Ciudad` | CIUDAD |
| `Municipio` | MUNICIPIO |
| `Estado` | ESTADO |
| `CodigoPostal` | CODIGO POSTAL |
| `Pais` | PAIS |
| `NumeroTelefono` | NUMERO DE TELEFONO, INCLUIDA LA CLAVE DE LARGA DISTANCIA Y, EN SU CASO, LA EXTENSION |
| `CorreoElectronico` | CORREO ELECTRONICO (EN SU CASO) |
| `Curp` | CLAVE UNICA DE REGISTRO DE POBLACION |
| `Rfc` | CLAVE DE REGISTRO FEDERAL DE CONTRIBUYENTES |
| `NombreIdentificacion` | NOMBRE DE LA IDENTIFICACION |
| `AutoridadEmisoraIdentificacion` | AUTORIDAD QUE LA EMITE |
| `NumeroIdentificacion` | NUMERO DE IDENTIFICACION |
| `DomicilioNacionalCalleAvenidaVia` | Segunda rejilla: DOMICILIO - CALLE, AVENIDA O VIA |
| `DomicilioNacionalNumeroExterior` | Segunda rejilla: NUMERO EXTERIOR |
| `DomicilioNacionalNumeroInterior` | Segunda rejilla: NUMERO INTERIOR |
| `DomicilioNacionalColonia` | Segunda rejilla: COLONIA |
| `DomicilioNacionalCiudad` | Segunda rejilla: CIUDAD |
| `DomicilioNacionalMunicipio` | Segunda rejilla: MUNICIPIO |
| `DomicilioNacionalEstado` | Segunda rejilla: ESTADO |
| `DomicilioNacionalCodigoPostal` | Segunda rejilla: CODIGO POSTAL |
| `DomicilioNacionalPais` | Segunda rejilla: PAIS |

Agrupar o mostrar por separado los campos de  : "Segunda rejilla"
llamar o titular a esta agrupacion como : "TRATANDOSE DE PERSONAS QUE TENGAN SU LUGAR DE RESIDENCIA EN EL EXTRANJERO Y A LA VEZ CUENTEN CON DOMICILIO EN TERRITORIO NACIONAL DONDE PUEDAN RECIBIR CORRESPONDENCIA SE DEBERA ASENTAR LOS DATOS RELATIVOS A DICHO DOMICILIO " 
Agregar un checkBox para habilitar o deshabilitar toda la agrupación "Segunda rejilla" con el rótulo **Mostrar campos de residencia en el extranjero (si esta opción está deshabilitada, no se incluirán en el reporte)**. Si se deshabilita, se permite dejar los campos vacíos.
Campo para controlar y guarda si "Segunda rejilla" esta habilitada  es : `MostrarSegundaRejilla`


## Anexo 4

Clase `Anexo4`; origen: `ANEXO 4.docx`.

| Propiedad | Etiqueta de la rejilla de origen |
|---|---|
| `DenominacionRazonSocial` | DENOMINACION O RAZON SOCIAL |
| `FechaConstitucion` | FECHA DE CONSTITUCION |
| `PaisNacionalidad` | PAIS DE NACIONALIDAD |
| `ActividadGiroMercantilObjetoSocial` | ACTIVIDAD, GIRO MERCANTIL, ACTIVIDAD U OBJETO SOCIAL |
| `DomicilioCalleAvenidaVia` | DOMICILIO - CALLE, AVENIDA O VIA |
| `NumeroExterior` | NUMERO EXTERIOR |
| `NumeroInterior` | NUMERO INTERIOR |
| `Colonia` | COLONIA |
| `Ciudad` | CIUDAD |
| `Municipio` | MUNICIPIO |
| `Estado` | ESTADO |
| `CodigoPostal` | CODIGO POSTAL |
| `Pais` | PAIS |
| `NumeroTelefono` | NUMERO(S) DE TELEFONO DE DICHO DOMICILIO Y, EN SU CASO, LA EXTENSION |
| `CorreoElectronico` | CORREO ELECTRONICO |
| `Rfc` | CLAVE DE REGISTRO FEDERAL DE CONTRIBUYENTES |
| `RepresentanteApellidoPaterno` | Representante: APELLIDO PATERNO |
| `RepresentanteApellidoMaterno` | Representante: APELLIDO MATERNO |
| `RepresentanteNombres` | Representante: NOMBRE (S) |
| `RepresentanteFechaNacimiento` | Representante: FECHA DE NACIMIENTO |
| `RepresentanteCurp` | Representante: CLAVE UNICA DE REGISTRO DE POBLACION |
| `RepresentanteRfc` | Representante: CLAVE DE REGISTRO FEDERAL DE CONTRIBUYENTES |
| `RepresentanteNombreIdentificacion` | Representante: NOMBRE DE LA IDENTIFICACION |
| `RepresentanteAutoridadEmisoraIdentificacion` | Representante: AUTORIDAD QUE LA EMITE |
| `RepresentanteNumeroIdentificacion` | Representante: NUMERO DE IDENTIFICACION |

Agrupar o mostrar por separado los campos de  : "Representante"
llamar o titular a esta agrupacion como : "DEL REPRESENTANTE, APODERADOS LEGALES O PERSONAS QUE REALIZAN EL ACTO U OPERACIÓN A NOMBRE DE LA PERSONA MORAL" 


## Anexo 4 Bis

Clase `Anexo4Bis`; origen: `ANEXO 4 BIS.docx`.

| Propiedad | Etiqueta de la rejilla de origen |
|---|---|
| `NombrePersonaMoralMexicanaDerechoPublico` | NOMBRE DE LA PERSONA MORAL MEXICANA DE DERECHO PUBLICO |
| `FechaCreacionConstitucion` | FECHA DE CREACION O CONSTITUCION |
| `DomicilioCalleAvenidaVia` | DOMICILIO - CALLE, AVENIDA O VIA |
| `NumeroExterior` | NUMERO EXTERIOR |
| `NumeroInterior` | NUMERO INTERIOR |
| `Colonia` | COLONIA |
| `Ciudad` | CIUDAD |
| `Municipio` | MUNICIPIO |
| `Estado` | ESTADO |
| `CodigoPostal` | CODIGO POSTAL |
| `Pais` | PAIS |
| `NumeroTelefono` | NUMERO DE TELEFONO DE DICHO DOMICILIO, INCLUIDA LA CLAVE DE LARGA DISTANCIA Y, EN SU CASO, LA EXTENSION |
| `CorreoElectronico` | CORREO ELECTRONICO |
| `Rfc` | CLAVE DE REGISTRO FEDERAL DE CONTRIBUYENTES |
| `ServidorPublicoApellidoPaterno` | Servidor publico: APELLIDO PATERNO |
| `ServidorPublicoApellidoMaterno` | Servidor publico: APELLIDO MATERNO |
| `ServidorPublicoNombres` | Servidor publico: NOMBRE (S) |
| `ServidorPublicoFechaNacimiento` | Servidor publico: FECHA DE NACIMIENTO |
| `ServidorPublicoCurp` | Servidor publico: CLAVE UNICA DE REGISTRO DE POBLACION |
| `ServidorPublicoRfc` | Servidor publico: CLAVE DE REGISTRO FEDERAL DE CONTRIBUYENTES |
| `ServidorPublicoNombreIdentificacion` | Servidor publico: NOMBRE DE LA IDENTIFICACION |
| `ServidorPublicoAutoridadEmisoraIdentificacion` | Servidor publico: AUTORIDAD QUE LA EMITE |
| `ServidorPublicoNumeroIdentificacion` | Servidor publico: NUMERO DE IDENTIFICACION |

Agrupar o mostrar por separado los campos de  : "Servidor publico"
llamar o titular a esta agrupacion como : "SERVIDOR PUBLICO QUE REALIZA EL ACTO U OPERACIÓN A NOMBRE DE LA PERSONA MORAL MEXICANA DE DERECHO PUBLICO DE QUE SE TRATE" 


## Anexo 5

Clase `Anexo5`; origen: `ANEXO 5.docx`.

| Propiedad | Etiqueta de la rejilla de origen |
|---|---|
| `ApellidoPaterno` | APELLIDO PATERNO |
| `ApellidoMaterno` | APELLIDO MATERNO |
| `Nombres` | NOMBRE (S) |
| `FechaNacimiento` | FECHA DE NACIMIENTO |
| `PaisNacimiento` | PAIS DE NACIMIENTO |
| `PaisNacionalidad` | PAIS DE NACIONALIDAD |
| `ActividadOcupacionProfesion` | ACTIVIDAD, OCUPACION O PROFESION |
| `DomicilioResidenciaCalleAvenidaVia` | DOMICILIO DE SU LUGAR DE RESIDENCIA, CALLE, AVENIDA O VIA |
| `NumeroExterior` | NUMERO EXTERIOR |
| `NumeroInterior` | NUMERO INTERIOR |
| `ColoniaUrbanizacion` | COLONIA O URBANIZACION |
| `DemarcacionTerritorial` | DEMARCACION TERRITORIAL |
| `CiudadPoblacion` | CIUDAD O POBLACION |
| `MunicipioDemarcacionPolitica` | MUNICIPIO O DEMARCACION POLITICA |
| `EstadoEntidadProvinciaDepartamentoDemarcacion` | ESTADO, ENTIDAD FEDERATIVA, PROVINCIA, DEPARTAMENTO O DEMARCACION POLITICA |
| `CodigoPostal` | CODIGO POSTAL |
| `Pais` | PAIS |
| `NombreAcreditacion` | NOMBRE DE LA ACREDITACION |
| `AutoridadEmisoraAcreditacion` | AUTORIDAD QUE LA EMITE |
| `NumeroAcreditacion` | NUMERO DE LA MISMA |
| `DomicilioNacionalCalleAvenidaVia` | Segunda rejilla: DOMICILIO DE SU LUGAR DE RESIDENCIA, CALLE, AVENIDA O VIA |
| `DomicilioNacionalNumeroExterior` | Segunda rejilla: NUMERO EXTERIOR |
| `DomicilioNacionalNumeroInterior` | Segunda rejilla: NUMERO INTERIOR |
| `DomicilioNacionalColoniaUrbanizacion` | Segunda rejilla: COLONIA O URBANIZACION |
| `DomicilioNacionalDemarcacionTerritorial` | Segunda rejilla: DEMARCACION TERRITORIAL |
| `DomicilioNacionalCiudadPoblacion` | Segunda rejilla: CIUDAD O POBLACION |
| `DomicilioNacionalMunicipioDemarcacionPolitica` | Segunda rejilla: MUNICIPIO O DEMARCACION POLITICA |
| `DomicilioNacionalEstadoEntidadProvinciaDepartamentoDemarcacion` | Segunda rejilla: ESTADO, ENTIDAD FEDERATIVA, PROVINCIA, DEPARTAMENTO O DEMARCACION POLITICA |
| `DomicilioNacionalCodigoPostal` | Segunda rejilla: CODIGO POSTAL |
| `DomicilioNacionalPais` | Segunda rejilla: PAIS |

Agrupar o mostrar por separado los campos de  : "Segunda rejilla"
llamar o titular a esta agrupacion como : "TRATANDOSE DE PERSONAS QUE TENGAN SU LUGAR DE RESIDENCIA EN EL EXTRANJERO Y A LA VEZ CUENTEN CON DOMICILIO EN TERRITORIO NACIONAL DONDE PUEDAN RECIBIR CORRESPONDENCIA SE DEBERA ASENTAR LOS DATOS RELATIVOS A DICHO DOMICILIO " 
Agregar un checkBox para habilitar o deshabilitar toda la agrupación "Segunda rejilla" con el rótulo **Mostrar campos de residencia en el extranjero (si esta opción está deshabilitada, no se incluirán en el reporte)**. Si se deshabilita, se permite dejar los campos vacíos.
Campo para controlar y guarda si "Segunda rejilla" esta habilitada  es : `MostrarSegundaRejilla`

## Anexo 6

Clase `Anexo6`; origen: `ANEXO 6.docx`.

| Propiedad | Etiqueta de la rejilla de origen |
|---|---|
| `DenominacionRazonSocial` | DENOMINACION O RAZON SOCIAL |
| `FechaConstitucion` | FECHA DE CONSTITUCION |
| `PaisNacionalidad` | PAIS DE NACIONALIDAD |
| `ActividadGiroMercantilObjetoSocial` | ACTIVIDAD, GIRO MERCANTIL, ACTIVIDAD U OBJETO SOCIAL |
| `RfcONumeroIdentificacionFiscal` | RFC O NUMERO DE IDENTIFICACION FISCAL DEL PAIS DE NACIONALIDAD |
| `DomicilioCalleAvenidaVia` | DOMICILIO - CALLE, AVENIDA O VIA |
| `NumeroExterior` | NUMERO EXTERIOR |
| `NumeroInterior` | NUMERO INTERIOR |
| `ColoniaUrbanizacion` | COLONIA O URBANIZACION |
| `DemarcacionTerritorial` | DEMARCACION TERRITORIAL |
| `CiudadPoblacion` | CIUDAD O POBLACION |
| `MunicipioDemarcacionPolitica` | MUNICIPIO O DEMARCACION POLITICA SIMILAR |
| `EstadoEntidadProvinciaDepartamentoDemarcacion` | ESTADO, ENTIDAD FEDERATIVA, PROVINCIA, DEPARTAMENTO O DEMARCACION POLITICA SIMILAR |
| `CodigoPostal` | CODIGO POSTAL |
| `Pais` | PAIS |
| `NumeroTelefono` | NUMERO(S) DE TELEFONO DE DICHO DOMICILIO, INCLUIDA LA CLAVE DE LARGA DISTANCIA Y, EN SU CASO, EXTENSION |
| `CorreoElectronico` | CORREO ELECTRONICO |
| `RepresentanteApellidoPaterno` | Representante: PRIMER APELLIDO |
| `RepresentanteApellidoMaterno` | Representante: SEGUNDO APELLIDO |
| `RepresentanteNombres` | Representante: NOMBRE (S) |
| `RepresentanteFechaNacimiento` | Representante: FECHA DE NACIMIENTO |
| `RepresentanteCurp` | Representante: CLAVE UNICA DE REGISTRO DE POBLACION |
| `RepresentanteRfc` | Representante: CLAVE DE REGISTRO FEDERAL DE CONTRIBUYENTES |
| `RepresentanteNombreIdentificacion` | Representante: NOMBRE DE LA IDENTIFICACION |
| `RepresentanteAutoridadEmisoraIdentificacion` | Representante: AUTORIDAD QUE LA EMITE |
| `RepresentanteNumeroIdentificacion` | Representante: NUMERO DE IDENTIFICACION |

Agrupar o mostrar por separado los campos de  : "Representante"
llamar o titular a esta agrupacion como : "DEL REPRESENTANTE, APODERADOS LEGALES O PERSONAS QUE REALIZAN EL ACTO U OPERACIÓN A NOMBRE DE LA PERSONA MORAL" 


## Anexo 6 Bis

Clase `Anexo6Bis`; origen: `ANEXO 6 BIS.docx`.

| Propiedad | Etiqueta de la rejilla de origen |
|---|---|
| `DenominacionNombre` | DENOMINACION O NOMBRE |
| `FechaEstablecimientoORfc` | FECHA DE ESTABLECIMIENTO EN TERRITORIO NACIONAL O RFC |
| `DomicilioCalleAvenidaVia` | DOMICILIO, CALLE, AVENIDA O VIA |
| `NumeroExterior` | NUMERO EXTERIOR |
| `NumeroInterior` | NUMERO INTERIOR |
| `Colonia` | COLONIA |
| `Ciudad` | CIUDAD |
| `Municipio` | MUNICIPIO |
| `Estado` | ESTADO |
| `CodigoPostal` | CODIGO POSTAL |
| `Pais` | PAIS |
| `NumeroTelefono` | NUMERO DE TELEFONO DE DICHO DOMICILIO, INCLUIDA LA CLAVE DE LARGA DISTANCIA Y, EN SU CASO, LA EXTENSION |
| `CorreoElectronico` | CORREO ELECTRONICO |
| `RepresentanteApellidoPaterno` | Representante: PRIMER APELLIDO |
| `RepresentanteApellidoMaterno` | Representante: SEGUNDO APELLIDO |
| `RepresentanteNombres` | Representante: NOMBRE (S) |
| `RepresentanteFechaNacimiento` | Representante: FECHA DE NACIMIENTO |
| `RepresentanteCurp` | Representante: CLAVE UNICA DE REGISTRO DE POBLACION |
| `RepresentanteRfc` | Representante: CLAVE DE REGISTRO FEDERAL DE CONTRIBUYENTES |
| `RepresentanteNombreIdentificacion` | Representante: NOMBRE DE LA IDENTIFICACION |
| `RepresentanteAutoridadEmisoraIdentificacion` | Representante: AUTORIDAD QUE LA EMITE |
| `RepresentanteNumeroIdentificacion` | Representante: NUMERO DE IDENTIFICACION |

Agrupar o mostrar por separado los campos de  : "Representante"
llamar o titular a esta agrupacion como : "REPRESENTANTE, APODERADO LEGAL O PERSONA QUE REALIZA EL ACTO U OPERACIÓN A NOMBRE DE LA PERSONA MORAL DE QUE SE TRATE" 


## Anexo 7

Clase `Anexo7`; origen: `ANEXO 7.docx`.

| Propiedad | Etiqueta de la rejilla de origen |
|---|---|
| `DenominacionRazonSocial` | DENOMINACION O RAZON SOCIAL |
| `ActividadObjetoSocial` | ACTIVIDAD U OBJETO SOCIAL |
| `FechaConstitucion` | FECHA DE CONSTITUCION |
| `Rfc` | CLAVE DE REGISTRO FEDERAL DE CONTRIBUYENTES |
| `DomicilioCalleAvenidaVia` | DOMICILIO, CALLE, AVENIDA O VIA |
| `NumeroExterior` | NUMERO EXTERIOR |
| `NumeroInterior` | NUMERO INTERIOR |
| `Colonia` | COLONIA |
| `Ciudad` | CIUDAD |
| `Municipio` | MUNICIPIO |
| `Estado` | ESTADO |
| `CodigoPostal` | CODIGO POSTAL |
| `Pais` | PAIS |
| `NumeroTelefono` | NUMERO DE TELEFONO DE DICHO DOMICILIO, INCLUIDA LA CLAVE DE LARGA DISTANCIA Y, EN SU CASO, LA EXTENSION |
| `CorreoElectronico` | CORREO ELECTRONICO |
| `RepresentanteApellidoPaterno` | Representante: PRIMER APELLIDO |
| `RepresentanteApellidoMaterno` | Representante: SEGUNDO APELLIDO |
| `RepresentanteNombres` | Representante: NOMBRE (S) |
| `RepresentanteFechaNacimiento` | Representante: FECHA DE NACIMIENTO |
| `RepresentanteCurp` | Representante: CLAVE UNICA DE REGISTRO DE POBLACION |
| `RepresentanteRfc` | Representante: CLAVE DE REGISTRO FEDERAL DE CONTRIBUYENTES |
| `RepresentanteNombreIdentificacion` | Representante: NOMBRE DE LA IDENTIFICACION |
| `RepresentanteAutoridadEmisoraIdentificacion` | Representante: AUTORIDAD QUE LA EMITE |
| `RepresentanteNumeroIdentificacion` | Representante: NUMERO DE IDENTIFICACION |

Agrupar o mostrar por separado los campos de  : "Representante"
llamar o titular a esta agrupacion como : "DEL REPRESENTANTE, APODERADOS LEGALES O PERSONAS QUE REALIZAN EL ACTO U OPERACIÓN A NOMBRE DE LA PERSONA MORAL" 


## Anexo 7 Bis

Clase `Anexo7Bis`; origen: `ANEXO 7 BIS.docx`.

| Propiedad | Etiqueta de la rejilla de origen |
|---|---|
| `NombrePersonaMoralDerechoPublico` | NOMBRE DE LA PERSONA MORAL DE DERECHO PUBLICO |
| `FechaCreacionORfc` | FECHA DE CREACION O RFC |
| `DomicilioCalleAvenidaVia` | DOMICILIO, CALLE, AVENIDA O VIA |
| `NumeroExterior` | NUMERO EXTERIOR |
| `NumeroInterior` | NUMERO INTERIOR |
| `Colonia` | COLONIA |
| `Ciudad` | CIUDAD |
| `Municipio` | MUNICIPIO |
| `Estado` | ESTADO |
| `CodigoPostal` | CODIGO POSTAL |
| `Pais` | PAIS |
| `FuncionarioApellidoPaterno` | Funcionario o servidor publico: PRIMER APELLIDO |
| `FuncionarioApellidoMaterno` | Funcionario o servidor publico: SEGUNDO APELLIDO |
| `FuncionarioNombres` | Funcionario o servidor publico: NOMBRE (S) |
| `FuncionarioFechaNacimiento` | Funcionario o servidor publico: FECHA DE NACIMIENTO |
| `FuncionarioNombreIdentificacion` | Funcionario o servidor publico: NOMBRE DE LA IDENTIFICACION |
| `FuncionarioAutoridadEmisoraIdentificacion` | Funcionario o servidor publico: AUTORIDAD QUE LA EMITE |
| `FuncionarioNumeroIdentificacion` | Funcionario o servidor publico: NUMERO DE IDENTIFICACION |

Agrupar o mostrar por separado los campos de  : "Funcionario o servidor publico"
llamar o titular a esta agrupacion como : "DEL FUNCIONARIO O SERVIDOR PUBLICO QUE REALIZAN EL ACTO U OPERACIÓN A NOMBRE DE LA PERSONA MORAL" 


## Anexo 8

Clase `Anexo8`; origen: `ANEXO 8.docx`.

| Propiedad | Etiqueta de la rejilla de origen |
|---|---|
| `DenominacionRazonSocialFiduciario` | DENOMINACION O RAZON SOCIAL DEL FIDUCIARIO |
| `NumeroReferenciaIdentificadorFideicomiso` | NUMERO, REFERENCIA O IDENTIFICADOR DEL FIDEICOMISO |
| `RfcFideicomiso` | CLAVE DE REGISTRO FEDERAL DE CONTRIBUYENTES DEL FIDEICOMISO |
| `ApoderadoDelegadoApellidoPaterno` | Apoderado legal o delegado fiduciario: PRIMER APELLIDO |
| `ApoderadoDelegadoApellidoMaterno` | Apoderado legal o delegado fiduciario: SEGUNDO APELLIDO |
| `ApoderadoDelegadoNombres` | Apoderado legal o delegado fiduciario: NOMBRE (S) |
| `ApoderadoDelegadoFechaNacimiento` | Apoderado legal o delegado fiduciario: FECHA DE NACIMIENTO |
| `ApoderadoDelegadoCurp` | Apoderado legal o delegado fiduciario: CLAVE UNICA DE REGISTRO DE POBLACION |
| `ApoderadoDelegadoRfc` | Apoderado legal o delegado fiduciario: CLAVE DE REGISTRO FEDERAL DE CONTRIBUYENTES |
| `ApoderadoDelegadoNombreIdentificacion` | Apoderado legal o delegado fiduciario: NOMBRE DE LA IDENTIFICACION |
| `ApoderadoDelegadoAutoridadEmisoraIdentificacion` | Apoderado legal o delegado fiduciario: AUTORIDAD QUE LA EMITE |
| `ApoderadoDelegadoNumeroIdentificacion` | Apoderado legal o delegado fiduciario: NUMERO DE IDENTIFICACION |

Agrupar o mostrar por separado los campos de  : "Apoderado legal o delegado fiduciario"
llamar o titular a esta agrupacion como : "DEL APODERADO LEGAL O DELEGADO  FIDUCIARIO QUE REALIZAN EL ACTO U OPERACIÓN A NOMBRE DE LA PERSONA MORAL" 



## Anexo 10

Clase `Anexo10`; origen: `ANEXO 10.docx`.

| Propiedad | Etiqueta de la rejilla de origen | PreCargar con el Campo Origen|
|---|---|---|
| `Nombres` | NOMBRE | Nombres |
| `ApellidoPaterno` | PRIMER APELLIDO | ApellidoPaterno |
| `ApellidoMaterno` | SEGUNDO APELLIDO | ApellidoMaterno |
| `Rfc` | CLAVE DE REGISTRO FEDERAL DE CONTRIBUYENTES |
| `Curp` | CLAVE UNICA DE REGISTRO DE POBLACION |
| `FechaNacimiento` | FECHA DE NACIMIENTO | FechaNacimiento |
| `Cargo` | CARGO |
| `AmbitoAdscripcion` | Area de adscripcion: AMBITO |
| `EstadoAdscripcion` | Area de adscripcion: ESTADO |
| `MunicipioAdscripcion` | Area de adscripcion: MUNICIPIO |
| `InstitucionEnQueLabora` | Area de adscripcion: INSTITUCION EN QUE LABORA |
| `DomicilioCalleAvenidaVia` | DOMICILIO- CALLE, AVENIDA O VIA |
| `NumeroExterior` | NUMERO EXTERIOR |
| `NumeroInterior` | NUMERO INTERIOR |
| `Colonia` | COLONIA |
| `Ciudad` | CIUDAD |
| `Municipio` | MUNICIPIO |
| `Estado` | ESTADO |
| `CodigoPostal` | CODIGO POSTAL |
| `Pais` | PAIS |
| `FechaAltaPuesto` | FECHA DE ALTA DEL PUESTO |
| `FechaBajaPuesto` | FECHA DE BAJA DEL PUESTO |
| `NombreIdentificacion` | NOMBRE DE LA IDENTIFICACION |
| `AutoridadEmisoraIdentificacion` | AUTORIDAD QUE LA EMITE |
| `NumeroIdentificacion` | NUMERO DE IDENTIFICACION |
| `ListaDependientesEconomicos[].Nombres` | Dependiente economico: NOMBRE |
| `ListaDependientesEconomicos[].ApellidoPaterno` | Dependiente economico: PRIMER APELLIDO |
| `ListaDependientesEconomicos[].ApellidoMaterno` | Dependiente economico: SEGUNDO APELLIDO |
| `ListaDependientesEconomicos[].Curp` | Dependiente economico: CLAVE UNICA DE REGISTRO DE POBLACION DEL DEPENDIENTE ECONOMICO |
| `ListaDependientesEconomicos[].Rfc` | Dependiente economico: CLAVE DE REGISTRO FEDERAL DE CONTRIBUYENTES |
| `ListaDependientesEconomicos[].Parentesco` | Dependiente economico: PARENTESCO |

Agrupar o mostrar por separado los campos de  : "Dependientes economicos"
llamar o titular a esta agrupacion como : "II. DEPENDIENTES ECONOMICOS"

Solo para el Anexo 10, la seccion incluira la opcion **[Agregar beneficiario]**. Cada vez que se use, se podra capturar un nuevo dependiente economico en `ListaDependientesEconomicos`. La lista admite de 0 a N beneficiarios y la seccion muestra un bloque de campos por cada elemento registrado.

