# Changelog — Tecnipesa Connect API

Todos los cambios notables de este proyecto están documentados aquí.

---

## [Sin publicar] — 2026-02-26

### Nuevas funcionalidades

- **Notificación post-persistencia de lecturas**: Al guardar una lectura, el sistema notifica automáticamente al lector RFID vía HTTP con el detalle de los tags o productos leídos. El envío ocurre en segundo plano sin afectar el tiempo de respuesta de la API.
- **Reporte de faltantes por HTTP**: Se integró un servicio HTTP dedicado (`LecturasHttpReporter`) que reporta los resultados de cada proceso de lectura al endpoint configurado en el lector.
- **Repositorio de lectores por HostName**: La búsqueda del lector en base de datos ahora se realiza por `LEC_HostName` (hostname que envía el dispositivo), corrigiendo la identificación del lector cuando el campo `macaddress` transporta el hostname en lugar de la dirección MAC física.

### Mejoras

- **Persistencia atómica con transacción**: El proceso de lectura ahora ejecuta el mapeo completo antes de tocar la base de datos, y envuelve todos los inserts en una transacción. Si alguna operación falla, se hace rollback completo sin dejar registros parciales.
- **Separación de fases en el caso de uso `ReadingAndProcess`**: El flujo se divide en tres fases explícitas — Mapeo → Persistencia → Notificación — mejorando la trazabilidad y el manejo de errores.

---

## [V1.0.10] — 2026-01-20

### Mejoras

- Depuración de logs de información: se revisaron y ajustaron los niveles de log en todo el sistema.
- Eliminación de todos los logs de tipo Debug para reducir el ruido en producción.

---

## [V1.0.9] — 2026-01-16

### Correcciones

- Atención de incidencia en la validación de ordenamientos con caducidad: se corrigió el criterio de ordenamiento cuando los productos tienen fecha de caducidad definida.

### Mejoras

- Se agrega el versionamiento en la documentación de Swagger para identificar la versión de la API en el explorador.

---

## [V1.0.8] — 2025-11-10

### General

- Versión cerrada y estabilizada para entrega.

---

## [V1.0.7] — 2025-10-13

### Correcciones

- Corrección de cálculo de faltantes en el proceso de lectura.
- Atención de incidencia en el listado de productos.
- Atención de incidencia en el método bulk de productos.

### Mejoras

- Optimización en la conexión al broker MQTT: se mejoró la gestión del pool de conexiones para mayor estabilidad.

---

## [V1.0.6] — 2025-08-22

### Correcciones

- Atención de incidencia en el método de actualizar producto: se corrigió el comportamiento al editar registros existentes.

---

## [V1.0.5] — 2025-07-11

### Correcciones

- Corrección de claves duplicadas al agregar ordenamientos: se evita la creación de registros duplicados en el proceso de alta de ordenamientos.

---

## [V1.0.4] — 2025-06-11

### Nuevas funcionalidades

- Se integró el módulo de **Agregar ordenamiento** en la sección de productos, permitiendo registrar y gestionar ordenamientos directamente desde la API.

---

## [V1.0.3] — 2025-06-09

### Nuevas funcionalidades

- Nuevo método de búsqueda de proceso de lectura por **Id o por ubicación** (instalación / almacén / zona).

### Mejoras

- Modificación del proceso de actualización de proceso de lectura para mayor consistencia.

---

## [V1.0.2] — 2025-05-28

### Correcciones

- Corrección de incidencias en autenticación JWT.
- Complementación de elementos de autenticación, configuración MQTT y procesos de lectura.

---

## [V1.0.1] — 2025-05-23

### Correcciones

- Modificación en el control de la baliza: se ajustaron las validaciones en las listas de esperados para evitar comportamientos incorrectos en la verificación de items esperados.

---

## [V1.0] — 2025-05-15

### Nuevas funcionalidades

- Versión inicial de la API Tecnipesa Connect.
- Endpoints de productos (CRUD + operaciones bulk).
- Gestión de procesos de lectura RFID.
- Módulo de items esperados (esperados por folio).
- Autenticación JWT con gestión de usuarios y roles.
- Integración MQTT con circuit breaker y pool de conexiones.
- Documentación automática vía Swagger.
- Logging estructurado con Serilog.
