# Documentación API — Tecnipesa Connect (AppAPITecnipesaConnect)

> **Versión:** 1.0.11
> **Tecnología:** ASP.NET Web API · .NET Framework 4.7.2
> **Autenticación:** JWT Bearer Token (requerido en todos los endpoints excepto `/Autentificacion`)
> **Base URL:** `https://{host}/api`

---

## Tabla de Contenidos

1. [Arquitectura General](#1-arquitectura-general)
2. [Autenticación](#2-autenticación)
3. [Módulo: Usuario](#3-módulo-usuario)
4. [Módulo: Producto](#4-módulo-producto)
5. [Módulo: Proceso de Lectura](#5-módulo-proceso-de-lectura)
6. [Módulo: Lectura RFID](#6-módulo-lectura-rfid)
7. [Módulo: Esperados](#7-módulo-esperados)
8. [Módulo: Ubicación](#8-módulo-ubicación)
9. [Modelos de Datos](#9-modelos-de-datos)
10. [Flujo de Datos Principal](#10-flujo-de-datos-principal)
11. [Integraciones Externas](#11-integraciones-externas)
12. [Códigos de Respuesta Comunes](#12-códigos-de-respuesta-comunes)

---

## 1. Arquitectura General

El sistema implementa **Clean Architecture** con patrón **CQRS** (Command Query Responsibility Segregation) usando **MediatR**.

```
Cliente HTTP
    |
    v
[Controllers]          -- JWT protegido, enruta peticiones
    |
    v
[Application Layer]    -- Commands / Queries / Use Cases (MediatR)
    |
    v
[Domain Layer]         -- Modelos, DTOs, Interfaces, Validadores (FluentValidation)
    |
    v
[Infrastructure]       -- Repositorios EF6, Auth JWT, MQTT, HTTP Notifier
    |
    v
[SQL Server DB]        -- Tablas RFID_* y SEG_*
```

### Capas y responsabilidades

| Capa | Carpeta | Responsabilidad |
|---|---|---|
| Presentación | `Controllers/` | Recibir HTTP, validar entrada, delegar a MediatR |
| Aplicación | `Application/` | Orquestar comandos, consultas y casos de uso |
| Dominio | `Domain/` | Entidades, DTOs, interfaces, validadores de negocio |
| Infraestructura | `Infrastructure/` | Acceso a BD (EF6), JWT, MQTT, HTTP Reporter |

### Patrones clave

- **CQRS con MediatR**: Comandos modifican estado; Queries leen datos.
- **Repository Pattern**: Todo acceso a datos a través de interfaces `I*Repository`.
- **FluentValidation**: Validación de DTOs antes de ejecutar comandos.
- **Circuit Breaker + Connection Pool**: Resiliencia en comunicación MQTT.
- **Fire-and-forget**: Notificaciones HTTP post-persistencia no bloquean la respuesta.

---

## 2. Autenticación

Todos los endpoints (excepto `POST /api/usuario/Autentificacion`) requieren el header:

```
Authorization: Bearer {jwt_token}
```

El token se obtiene en el endpoint de autenticación y contiene el `USU_UsuarioID` del usuario.

### Flujo de autenticación

```
1. Cliente  -->  POST /api/usuario/Autentificacion  { usuario, contraseña }
2. API      -->  Valida credenciales contra SEG_USUARIOS (BD)
3. API      <--  { token: "eyJ...", usuario: { username, tipo, nombre } }
4. Cliente  -->  Cualquier endpoint con header "Authorization: Bearer eyJ..."
5. API      -->  JwtAuthorizationFilter valida el token
6. API      <--  Respuesta del endpoint solicitado
```

---

## 3. Módulo: Usuario

**Route prefix:** `api/usuario`

### 3.1 Autenticar usuario

| Atributo | Valor |
|---|---|
| **Método** | `POST` |
| **Ruta** | `/api/usuario/Autentificacion` |
| **Auth** | No requerida |

**Request Body:**
```json
{
  "Usuario": "string",
  "Contraseña": "string"
}
```

**Response 200:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "usuario": {
    "username": "USR001",
    "tipo": "Administrador",
    "nombre": "Juan Pérez"
  }
}
```

**Errores:**
- `400` — Usuario o contraseña vacíos.
- `401` — Credenciales inválidas.
- `500` — Error interno.

---

### 3.2 Listar usuarios

| Atributo | Valor |
|---|---|
| **Método** | `GET` |
| **Ruta** | `/api/usuario/Listar` |
| **Auth** | JWT requerido |

**Response 200:** Lista de objetos usuario registrados en el sistema.

---

## 4. Módulo: Producto

**Route prefix:** `api/producto`
**Auth:** JWT requerido en todos los endpoints.

### 4.1 Listar todos los productos

| Atributo | Valor |
|---|---|
| **Método** | `GET` |
| **Ruta** | `/api/producto/Listar` |

**Response 200:** Array de `ProductoDto`

```json
[
  {
    "ART_Clave": "PROD-001",
    "ART_Descripcion": "Producto ejemplo",
    "TOR_Clave": "EPC",
    "ART_Dato1": null,
    "ART_Dato2": null,
    "EPC_LOTE": "LOTE-01",
    "EPC_Fec_Caducidad": "2026-12-31",
    "EPC_EPC": "E2801160200050...",
    "EPC_Dato1": null,
    "EPC_Dato2": null,
    "TID_NumSerie": "E2001234...",
    "TID_Clave": null,
    "TID_Dato1": null,
    "TID_Dato2": null
  }
]
```

---

### 4.2 Crear producto

| Atributo | Valor |
|---|---|
| **Método** | `POST` |
| **Ruta** | `/api/producto/Crear` |

**Request Body:** `ProductoAddDto`
```json
{
  "Clave": "PROD-001",
  "Descripcion": "Descripción del producto",
  "Tipo_Ordenamiento": "EPC",
  "Dato1": null,
  "Dato2": null,
  "Ordenamientos": [
    {
      "Identificador": "E28011602000504000000001",
      "Lote": "LOTE-A",
      "Caducidad": "2026-12-31",
      "Numero_Serie": "SN001",
      "Dato1": null,
      "Dato2": null
    }
  ]
}
```

**Notas de negocio:**
- Se valida con `ProductoAddDtoValidator` (FluentValidation).
- El usuario creador se extrae automáticamente del JWT.

**Response 200:** `200 OK` (sin body).
**Errores:** `400` — Validación fallida o producto no creado.

---

### 4.3 Agregar ordenamiento a producto

| Atributo | Valor |
|---|---|
| **Método** | `POST` |
| **Ruta** | `/api/producto/Agregar` |

**Request Body:** `AgregarOrdenamientoDto`
```json
{
  "Clave": "PROD-001",
  "Identificador": "E28011602000504000000002",
  "Lote": "LOTE-B",
  "Caducidad": "2027-01-15",
  "Numero_Serie": "SN002",
  "Dato1": null,
  "Dato2": null
}
```

**Notas de negocio:**
- Agrega un nuevo identificador/ordenamiento (EPC o TID) a un artículo existente.
- El usuario se extrae del JWT.

**Response 200:** `200 OK`.

---

### 4.4 Crear productos en lote (Bulk)

| Atributo | Valor |
|---|---|
| **Método** | `POST` |
| **Ruta** | `/api/producto/CrearBulk` |

**Request Body:** Array de `ProductoAddDto`
```json
[
  { "Clave": "PROD-001", "Descripcion": "...", ... },
  { "Clave": "PROD-002", "Descripcion": "...", ... }
]
```

**Notas de negocio:**
- Valida cada producto individualmente.
- Si alguno falla validación, se rechaza el lote completo con lista de errores.

**Response 400 (validación):**
```json
{ "Errores": ["Error 1", "Error 2"] }
```

---

### 4.5 Actualizar producto

| Atributo | Valor |
|---|---|
| **Método** | `PUT` |
| **Ruta** | `/api/producto/Actualizar` |

**Request Body:** `ProductoUpdateDto`
```json
{
  "Clave": "PROD-001",
  "Descripcion": "Nueva descripción",
  ...
}
```

**Response 200:**
```json
{ "Message": "Producto actualizado exitosamente" }
```

**Errores:** `400` — Validación. `404` — Producto no encontrado.

---

### 4.6 Eliminar producto

| Atributo | Valor |
|---|---|
| **Método** | `DELETE` |
| **Ruta** | `/api/producto/Eliminar` |
| **Query Param** | `id` (string) |

**Ejemplo:** `DELETE /api/producto/Eliminar?id=PROD-001`

**Response 200:** `200 OK`.

---

## 5. Módulo: Proceso de Lectura

**Route prefix:** `api/ProcesoLectura`
**Auth:** JWT requerido en todos los endpoints.

Un **Proceso de Lectura** (Folio) es el contenedor que agrupa todas las lecturas RFID de una sesión de inventario en una ubicación. Tiene un ciclo de vida con tres estados:

| Estado | Valor | Descripción |
|---|---|---|
| `Activo` | `1` | Proceso en curso, acepta lecturas |
| `Pausado` | `2` | Proceso suspendido temporalmente |
| `Finalizado` | `3` | Proceso cerrado, no acepta más lecturas |

---

### 5.1 Obtener proceso por ID

| Atributo | Valor |
|---|---|
| **Método** | `GET` |
| **Ruta** | `/api/ProcesoLectura/ListarPorId` |
| **Query Param** | `id` (string) |

**Ejemplo:** `GET /api/ProcesoLectura/ListarPorId?id=FOL-2024-001`

**Response 200:** Objeto `ProcesoLecturaDto`
```json
{
  "ID_Lectura": "FOL-2024-001",
  "Campo_Libre": "Referencia externa",
  "Estatus": 1,
  "Tipo_Proceso": 1,
  "Sentido": true,
  "Catalogo": false,
  "Validador": true,
  "Control_Baliza": false,
  "Instalacion": "PLANTA-1",
  "Almacen": "ALM-A",
  "Zona": "ZONA-01"
}
```

**Errores:** `404` — No encontrado.

---

### 5.2 Listar procesos por ubicación

| Atributo | Valor |
|---|---|
| **Método** | `GET` |
| **Ruta** | `/api/ProcesoLectura/ListarPorUbicacion` |
| **Query Params** | `Instalacion`, `Almacen`, `Zona` |

**Ejemplo:** `GET /api/ProcesoLectura/ListarPorUbicacion?Instalacion=PLANTA-1&Almacen=ALM-A&Zona=ZONA-01`

**Response 200:** Lista de procesos en la ubicación indicada.

---

### 5.3 Listar por ID o ubicación (combinado)

| Atributo | Valor |
|---|---|
| **Método** | `GET` |
| **Ruta** | `/api/ProcesoLectura/ListarPorIdOUbicacion` |
| **Query Params** | `ID_Lectura` (opcional), `Instalacion` (opcional), `Almacen` (opcional), `Zona` (opcional) |

**Lógica de búsqueda:**
1. Si se proporciona `ID_Lectura`, busca directamente por folio.
2. Si no, busca por la combinación `Instalacion + Almacen + Zona`.

**Response 200:** Objeto `ProcesoLecturaPorIdUbicacionDto`
**Response 400:** `ResultDto` con mensaje de error.
**Response 404:** No se encontró resultado.

---

### 5.4 Listar faltantes de una lectura

| Atributo | Valor |
|---|---|
| **Método** | `GET` |
| **Ruta** | `/api/ProcesoLectura/ListarFaltantes` |
| **Query Param** | `idLectura` (string) |

**Descripción:** Devuelve los artículos esperados que **no** fueron leídos en el proceso indicado (diferencia entre esperados y lecturas reales).

**Response 200:** Lista de artículos faltantes.

---

### 5.5 Crear proceso de lectura

| Atributo | Valor |
|---|---|
| **Método** | `POST` |
| **Ruta** | `/api/ProcesoLectura/Crear` |

**Request Body:** `ProcesoLecturaCreateDto`
```json
{
  "ID_Lectura": "FOL-2024-001",
  "Campo_Libre": "Referencia opcional",
  "Instalacion": "PLANTA-1",
  "Almacen": "ALM-A",
  "Zona": "ZONA-01",
  "Tipo_Proceso": 1,
  "Sentido": true,
  "Catalogo": false,
  "Estatus": 1,
  "Validador": true,
  "Control_Baliza": false
}
```

**Campos del request:**

| Campo | Tipo | Requerido | Descripción |
|---|---|---|---|
| `ID_Lectura` | string | Si | Identificador único del folio/proceso |
| `Campo_Libre` | string | No | Campo de referencia libre (ej. número de orden) |
| `Instalacion` | string | Si | Clave de la instalación |
| `Almacen` | string | Si | Clave del almacén |
| `Zona` | string | Si | Clave de la zona |
| `Tipo_Proceso` | int | Si | Tipo de operación (1=Inventario, 2=Entrada, 3=Salida, etc.) |
| `Sentido` | bool | Si | Dirección del proceso (entrada/salida) |
| `Catalogo` | bool | Si | `true` si usa modo catálogo (lecturas agrupadas) |
| `Estatus` | int | Si | Estado inicial (1=Activo) |
| `Validador` | bool | Si | `true` si aplica validación contra esperados |
| `Control_Baliza` | bool | Si | `true` si controla balizas lumínicas/acústicas |

**Response 200:** `ResultDto`
```json
{
  "Success": true,
  "Message": "Proceso creado exitosamente",
  "Errors": [],
  "Warnings": []
}
```

**Errores:** `400` — Validación fallida o ID duplicado.

---

### 5.6 Actualizar estatus de proceso de lectura

| Atributo | Valor |
|---|---|
| **Método** | `PUT` |
| **Ruta** | `/api/ProcesoLectura/Actualizar` |

**Request Body:** `UpdateProcesoLecturaEstatusDto`
```json
{
  "ID_Lectura": "FOL-2024-001",
  "Instalacion": "PLANTA-1",
  "Almacen": "ALM-A",
  "Zona": "ZONA-01",
  "Estado_Lectura": 3,
  "Avisador_Acustico": 0,
  "Ambar": 0,
  "Rojo": 0,
  "Verde": 1,
  "Azul": 0
}
```

**Campos del request:**

| Campo | Tipo | Requerido | Descripción |
|---|---|---|---|
| `ID_Lectura` | string | No* | Folio del proceso. Si se omite, se busca por ubicación |
| `Instalacion` | string | No* | Clave de instalación (para búsqueda por ubicación) |
| `Almacen` | string | No* | Clave de almacén |
| `Zona` | string | No* | Clave de zona |
| `Estado_Lectura` | int? | No | Nuevo estatus (1=Activo, 2=Pausado, 3=Finalizado) |
| `Avisador_Acustico` | int? | No | Control del avisador acústico de la baliza |
| `Ambar` | int? | No | Control del LED ámbar de la baliza |
| `Rojo` | int? | No | Control del LED rojo de la baliza |
| `Verde` | int? | No | Control del LED verde de la baliza |
| `Azul` | int? | No | Control del LED azul de la baliza |

*Al menos `ID_Lectura` O la combinación `Instalacion + Almacen + Zona` deben proporcionarse.

**Reglas de negocio en la actualización:**
1. Se busca el proceso por `ID_Lectura`; si no existe, se busca por ubicación.
2. Si hay múltiples procesos en la ubicación, se usa el único no-finalizado. Si hay más de uno activo, se retorna error.
3. Al activar (estatus=1), se valida que no exista otro proceso activo en la misma ubicación.
4. Si el proceso tiene `Control_Baliza=true`, los valores de baliza se publican vía MQTT al lector.

**Response 200:** `ResultDto` con `Success: true`.
**Response 400:** `ResultDto` con `Success: false` y lista de errores/advertencias.

---

## 6. Módulo: Lectura RFID

**Route prefix:** `api/lectura`
**Auth:** JWT requerido.

### 6.1 Agregar lecturas RFID

| Atributo | Valor |
|---|---|
| **Método** | `POST` |
| **Ruta** | `/api/lectura/Agregar` |

**Descripción:** Endpoint principal de ingestión de datos RFID. Recibe una lista de lecturas completas (proceso + esperados + lecturas) y las persiste en una transacción atómica.

**Request Body:** Array de `Lecturas_mdl`
```json
[
  {
    "Proceso": {
      "FOL_Folio": "FOL-2024-001",
      "FOL_CampoLibre": "ORD-456",
      "FOL_TipoProceso": 1,
      "FOL_Sentido": true,
      "FOL_ControlBaliza": false,
      "FOL_Match": false,
      "FOL_Trazabilidad": false,
      "FOL_Validador": true,
      "FOL_FiltroPallet": false,
      "FOL_Estatus": 1,
      "INS_Clave": "PLANTA-1",
      "ALM_Clave": "ALM-A",
      "ZON_Clave": "ZONA-01",
      "USU_Clave_Inicio": "USR001",
      "USU_Clave_Fin": null,
      "FOL_FechaInicio": "2024-03-25T08:00:00",
      "FOL_FechaFin": null
    },
    "Esperados": [
      {
        "EXP_Folio": "FOL-2024-001",
        "EXP_ArtClave": "PROD-001",
        "EXP_Cantidad": 10
      }
    ],
    "LecturasCatalogo": [
      {
        "LAG_articuloclave": "PROD-001",
        "LAG_descripcion": "Producto ejemplo",
        "LAG_cantidad": 8,
        "LAG_fechar": "2024-03-25T09:00:00",
        "LAG_ns": "SN001",
        "LAG_lote": "LOTE-A",
        "LAG_fechacaducidad": "2026-12-31",
        "LAG_es": "1",
        "LAG_instalacion": "PLANTA-1",
        "LAG_almacen": "ALM-A",
        "LAG_zona": "ZONA-01",
        "LAG_identificador": "E28011602000504000000001",
        "LAG_MacAddress": "00:11:22:33:44:55",
        "LAG_Folio": "FOL-2024-001"
      }
    ],
    "LecturasTag": null
  }
]
```

**Estructura del modelo `Lecturas_mdl`:**

| Campo | Descripción |
|---|---|
| `Proceso` | Encabezado del folio (datos del proceso de lectura) |
| `Esperados` | Lista de artículos esperados en este proceso |
| `LecturasCatalogo` | Lecturas con información de producto (modo catálogo, tabla `RFID_LECTURAS_AG`) |
| `LecturasTag` | Lecturas de tags crudas TID/EPC (modo tag, tabla `RFID_LECTURAS`) |

**Flujo de ejecución (3 fases):**

```
FASE 1 — MAPEO
  Verificar si el proceso (folio) ya existe en BD.
  Si es nuevo: mapear RFID_FOLIO_LECTURAS + RFID_ESPERADO.
  Mapear lecturas (Tag o Catálogo) a entidades de BD.

FASE 2 — PERSISTENCIA ATÓMICA (transacción SQL)
  INSERT RFID_FOLIO_LECTURAS (si es nuevo folio)
  INSERT RFID_LECTURAS o RFID_LECTURAS_AG (batch)
  COMMIT -- si todo OK
  ROLLBACK -- si cualquier INSERT falla

FASE 3 — NOTIFICACIÓN POST-PERSISTENCIA (fire-and-forget)
  Obtener endpoint del lector por MAC Address desde BD.
  Si hay endpoint configurado:
    Mapear lecturas a DTO de reporte.
    POST HTTP al endpoint del lector (en background).
  El resultado NO afecta la respuesta al cliente.
```

**Response 200:** `"Lectura guardada correctamente"`
**Errores:** `400` — Error de modelo o excepción al persistir.

---

## 7. Módulo: Esperados

**Route prefix:** `api/esperados`
**Auth:** JWT requerido.

Los **Esperados** son la lista de artículos que se anticipan leer en un proceso de inventario, usados para calcular **faltantes** (diferencia entre lo esperado y lo realmente leído).

### 7.1 Crear esperados

| Atributo | Valor |
|---|---|
| **Método** | `POST` |
| **Ruta** | `/api/esperados/Crear` |

**Request Body:** Array de `EsperadoCreateDto`
```json
[
  {
    "ID_Lectura": "FOL-2024-001",
    "Cantidad": 10,
    "Producto": "PROD-001",
    "Identificador": "E28011602000504000000001",
    "Lote": "LOTE-A",
    "CAD": "2026-12-31",
    "NS": "SN001",
    "Dato1": null,
    "Dato2": null
  }
]
```

**Campos del request:**

| Campo | Tipo | Requerido | Descripción |
|---|---|---|---|
| `ID_Lectura` | string | Si | Folio del proceso al que pertenece |
| `Cantidad` | int | Si | Cantidad esperada de unidades |
| `Producto` | string | Si | Clave del artículo esperado |
| `Identificador` | string | No | EPC o TID esperado (identificador RFID específico) |
| `Lote` | string | No | Número de lote |
| `CAD` | string | No | Fecha de caducidad |
| `NS` | string | No | Número de serie |
| `Dato1` | string | No | Dato adicional 1 |
| `Dato2` | string | No | Dato adicional 2 |

**Reglas de negocio:**
- La lista no puede estar vacía.
- Cada `EsperadoCreateDto` es validado individualmente con FluentValidation.
- Se verifican duplicados internamente antes de persistir.
- Se verifica que los folios existan (o se crean si es necesario).

**Response 200:**
```json
{ "message": "Esperados creados exitosamente" }
```

**Response 400:**
```json
{ "errors": ["Error 1", "Error 2"] }
```

---

### 7.2 Listar esperados por ID de lectura

| Atributo | Valor |
|---|---|
| **Método** | `GET` |
| **Ruta** | `/api/esperados/ListarPorIdLectura` |
| **Query Param** | `IdLectura` (string) |

**Validaciones:** `IdLectura` no puede estar vacío y debe cumplir el patrón `^[A-Za-z0-9-]+$`.

**Response 200:** Lista de esperados del folio indicado.
**Response 404:** No se encontraron esperados para el folio.

---

### 7.3 Obtener esperado por ID

| Atributo | Valor |
|---|---|
| **Método** | `GET` |
| **Ruta** | `/api/esperados/ListarPorId` |
| **Query Param** | `id` (int) |

**Validaciones:** `id` debe ser mayor que cero.

**Response 200:** Objeto esperado individual.
**Response 404:** No encontrado.

---

## 8. Módulo: Ubicación

**Route prefix:** `api/ubicacion`
**Auth:** JWT requerido.

### 8.1 Listar todas las zonas/ubicaciones

| Atributo | Valor |
|---|---|
| **Método** | `GET` |
| **Ruta** | `/api/ubicacion/Listar` |

**Response 200:** Lista de zonas (instalación + almacén + zona) disponibles en el sistema.

---

## 9. Modelos de Datos

### 9.1 ProductoDto (respuesta de listado)

```
ART_Clave          — Clave única del artículo
ART_Descripcion    — Descripción del artículo
TOR_Clave          — Tipo de ordenamiento (EPC, TID, etc.)
ART_Dato1          — Dato auxiliar 1 del artículo
ART_Dato2          — Dato auxiliar 2 del artículo
EPC_LOTE           — Lote del EPC
EPC_Fec_Caducidad  — Fecha de caducidad del EPC
EPC_EPC            — Código EPC
EPC_Dato1          — Dato auxiliar 1 del EPC
EPC_Dato2          — Dato auxiliar 2 del EPC
TID_NumSerie       — Número de serie del TID
TID_Clave          — Clave del TID
TID_Dato1          — Dato auxiliar 1 del TID
TID_Dato2          — Dato auxiliar 2 del TID
```

### 9.2 ProcesoLecturaDto

```
ID_Lectura     — Identificador único del folio/proceso
Campo_Libre    — Campo de referencia libre
Estatus        — 1=Activo, 2=Pausado, 3=Finalizado
Tipo_Proceso   — Tipo de operación (inventario, entrada, salida...)
Sentido        — Dirección del proceso
Catalogo       — Modo catálogo activado
Validador      — Validación contra esperados activada
Control_Baliza — Control de balizas activado
Instalacion    — Clave de la instalación
Almacen        — Clave del almacén
Zona           — Clave de la zona
```

### 9.3 ResultDto (respuesta estándar de comandos)

```
Success   — true si la operación fue exitosa
Message   — Mensaje descriptivo del resultado
Errors    — Lista de errores encontrados
Warnings  — Lista de advertencias (operación exitosa con observaciones)
```

### 9.4 ControlBalizaDto

```
Avisador_Acustico  — Control del zumbador/avisador acústico
Ambar              — Control del LED ámbar
Rojo               — Control del LED rojo
Verde              — Control del LED verde
Azul               — Control del LED azul
```

### 9.5 Tablas de Base de Datos

**Tablas RFID (datos operativos):**

| Tabla | Descripción |
|---|---|
| `RFID_FOLIO_LECTURAS` | Registro maestro de procesos de lectura (folios) |
| `RFID_LECTURAS` | Lecturas crudas de tags (TID/EPC) |
| `RFID_LECTURAS_AG` | Lecturas agrupadas por catálogo de producto |
| `RFID_ESPERADO` | Artículos esperados por folio |
| `RFID_ARTICULO` | Catálogo maestro de artículos/productos |
| `RFID_ARTICULO_EPC` | EPCs asociados a artículos |
| `RFID_TID` | TIDs asociados a artículos |
| `RFID_TIPO_ORDENAMIENTO` | Tipos de ordenamiento (EPC, TID, etc.) |
| `RFID_LECTOR` | Registro de lectores RFID (MAC, hostname, endpoint) |
| `RFID_ZONA` | Zonas de lectura |
| `RFID_ALMACEN` | Almacenes |
| `RFID_INSTALACION` | Instalaciones |
| `RFID_MAPA` | Mapa de ubicaciones |
| `RFID_PALLET` | Pallets |
| `RFID_CAJA` | Cajas |
| `RFID_CUARENTENA` | Artículos en cuarentena |

**Tablas SEG (seguridad):**

| Tabla | Descripción |
|---|---|
| `SEG_USUARIOS` | Usuarios del sistema |
| `SEG_ROLES` | Roles de usuario |
| `SEG_PERMISOS` | Permisos por rol |
| `SEG_LICENCIAS` | Licencias del sistema |
| `SEG_LogInicioSesion` | Log de accesos |

---

## 10. Flujo de Datos Principal

### Flujo completo: Sesión de inventario RFID

```
[LECTOR RFID]
    |
    | POST /api/lectura/Agregar  (lecturas + proceso + esperados)
    v
[LecturaController]
    |
    | ModelState.IsValid?
    |-- NO --> 400 Bad Request
    |
    v
[ReadingAndProcess.Execute()]
    |
    +-- FASE 1: MAPEO --------------------------------------------------
    |   Buscar folio en BD: IProcesoLecturasRepository.ReadByidLectura()
    |   Si no existe: MapProcesoLectura.ProcesoLectura()
    |                 MapEsperado.Esperados()
    |   MapLecturas.Tag() o MapLecturas.Catalogo()
    |
    +-- FASE 2: TRANSACCIÓN SQL ----------------------------------------
    |   BEGIN TRANSACTION
    |   INSERT RFID_FOLIO_LECTURAS (si folio nuevo)
    |   INSERT RFID_LECTURAS o RFID_LECTURAS_AG (batch)
    |   COMMIT  --> 200 OK
    |   ROLLBACK (en error) --> excepción
    |
    +-- FASE 3: NOTIFICACIÓN (fire-and-forget) -------------------------
        ILectorRepository.GetByHostName(macAddress)
        Si tiene endpoint:
            MapDto (ReporteProductoDto o ReporteTagsDto)
            ILecturasHttpReporter.ReportarAsync(endpoint, dto)  [background]
```

---

### Flujo: Gestión del ciclo de vida de un proceso de lectura

```
[SISTEMA/APP]
    |
    | POST /api/ProcesoLectura/Crear
    | Body: ProcesoLecturaCreateDto
    v
[ProcesoLecturaController.Create()]
    |
    | FluentValidation (ProcesoLecturaCreateDtoValidator)
    |-- FAIL --> 400 + errores
    |
    | MediatR.Send(CreateProcesoLecturaCommand)
    v
[CreateProcesoLecturaCommandHandler]
    |
    | Verificar que el ID_Lectura no exista
    | Mapear a RFID_FOLIO_LECTURAS
    | IProcesoLecturasRepository.CreateProcesoLectura()
    v
    200 OK + ResultDto { Success: true }

    ... lecturas RFID durante el proceso ...

    | PUT /api/ProcesoLectura/Actualizar
    | Body: UpdateProcesoLecturaEstatusDto { Estado_Lectura: 3 }
    v
[UpdateProcesoLecturaEstatusCommandHandler]
    |
    | ProcesoLecturaSearchService.FindByCriteria()
    |   Buscar por ID_Lectura
    |   Si no: buscar por Instalacion+Almacen+Zona
    |   Si múltiples: seleccionar el no-finalizado único
    |
    | Si Estado_Lectura == Activo (1):
    |   ProcesoLecturaValidationService.ValidarNoHayActivoEnUbicacion()
    |
    | Actualizar RFID_FOLIO_LECTURAS en BD
    |
    | Si Control_Baliza == true:
    |   IMqttPublisherService.Publish(topic, ControlBalizaDto)
    v
    200 OK + ResultDto { Success: true }
```

---

### Flujo: Carga de esperados y consulta de faltantes

```
[SISTEMA/APP]
    |
    | POST /api/esperados/Crear
    | Body: [ EsperadoCreateDto, ... ]
    v
[EsperadosController.CreateEsperados()]
    |
    | Validar lista no vacía
    | FluentValidation por cada elemento
    | ICreateEsperadosCommand.Execute(esperados)
    |   VerificarDuplicados
    |   VerificarFoliosExistentes
    |   IEsperadosRepository.Create()
    v
    200 OK { "message": "Esperados creados exitosamente" }

    ... lecturas RFID procesadas ...

    | GET /api/ProcesoLectura/ListarFaltantes?idLectura=FOL-2024-001
    v
[ProcesoLecturaController.Faltantes()]
    |
    | ReadFaltantes.AllFaltantes(idLectura)
    |   Obtener esperados del folio
    |   Obtener lecturas reales del folio
    |   Calcular diferencia (esperados - leídos)
    v
    200 OK [ lista de artículos faltantes ]
```

---

## 11. Integraciones Externas

### 11.1 MQTT (Control de Balizas)

Cuando un proceso tiene `Control_Baliza = true` y se actualiza su estatus, el sistema publica un mensaje MQTT al lector correspondiente.

- **Topic:** `{readerMAC}/InfoProcess`
- **Payload:** `ControlBalizaDto` serializado en JSON
- **Resiliencia:** Circuit Breaker + Connection Pool (`MqttCircuitBreaker`, `MqttClientPool`)
- **Servicio:** `MqttPublisherService` (registrado como Singleton)

### 11.2 HTTP Notifier (Post-persistencia)

Después de persistir lecturas exitosamente, el sistema notifica al endpoint del lector RFID.

- **Trigger:** Fase 3 de `ReadingAndProcess.Execute()`
- **Condición:** El lector debe tener `LEC_EndPoint` configurado en `RFID_LECTOR`
- **Lookup:** `ILectorRepository.GetByHostName(macAddress)`
- **Modo:** Fire-and-forget (no bloquea respuesta al cliente)
- **Tipos de payload:**
  - `ReporteProductoDto` — Para lecturas modo catálogo (`LecturasCatalogo`)
  - `ReporteTagsDto` — Para lecturas modo tag (`LecturasTag`)

---

## 12. Códigos de Respuesta Comunes

| Código | Significado | Cuándo ocurre |
|---|---|---|
| `200 OK` | Operación exitosa | Todo correcto |
| `400 Bad Request` | Error en la solicitud | Validación fallida, datos inválidos, regla de negocio violada |
| `401 Unauthorized` | No autenticado | Token JWT ausente, expirado o inválido |
| `404 Not Found` | Recurso no encontrado | ID inexistente |
| `500 Internal Server Error` | Error del servidor | Excepción no controlada |

---

## Resumen de Endpoints

| Módulo | Método | Ruta | Descripción |
|---|---|---|---|
| Usuario | POST | `/api/usuario/Autentificacion` | Login → JWT token |
| Usuario | GET | `/api/usuario/Listar` | Listar usuarios |
| Producto | GET | `/api/producto/Listar` | Listar todos los productos |
| Producto | POST | `/api/producto/Crear` | Crear producto |
| Producto | POST | `/api/producto/Agregar` | Agregar ordenamiento a producto |
| Producto | POST | `/api/producto/CrearBulk` | Crear productos en lote |
| Producto | PUT | `/api/producto/Actualizar` | Actualizar producto |
| Producto | DELETE | `/api/producto/Eliminar` | Eliminar producto |
| Proceso | GET | `/api/ProcesoLectura/ListarPorId` | Obtener proceso por ID |
| Proceso | GET | `/api/ProcesoLectura/ListarPorUbicacion` | Listar procesos por ubicación |
| Proceso | GET | `/api/ProcesoLectura/ListarPorIdOUbicacion` | Búsqueda combinada |
| Proceso | GET | `/api/ProcesoLectura/ListarFaltantes` | Artículos faltantes en lectura |
| Proceso | POST | `/api/ProcesoLectura/Crear` | Crear proceso de lectura |
| Proceso | PUT | `/api/ProcesoLectura/Actualizar` | Actualizar estatus y balizas |
| Lectura | POST | `/api/lectura/Agregar` | Ingestar lecturas RFID |
| Esperados | POST | `/api/esperados/Crear` | Registrar artículos esperados |
| Esperados | GET | `/api/esperados/ListarPorIdLectura` | Esperados por folio |
| Esperados | GET | `/api/esperados/ListarPorId` | Esperado por ID |
| Ubicación | GET | `/api/ubicacion/Listar` | Listar zonas disponibles |
