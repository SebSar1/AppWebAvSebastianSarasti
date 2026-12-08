# Taller: Aplicación Web con Arquitectura N-Layer (Capas) para Colección de Juegos

**Estudiante:** Sebastián Sarasti
**Asignatura:** Aplicaciones Web Avanzadas
**Proyecto:** `Sarasti.Sebastian.Ex1`
**Base de datos:** `ColeccionJuegosDB` (SQL Server)
**Fecha:** ____________________

---

## 1. En qué consiste

El taller consiste en construir una aplicación web monolítica pero **separada lógicamente en capas (N-Layer)**, cuyo propósito es administrar una colección personal de videojuegos mediante las cuatro operaciones básicas de persistencia (CRUD: *Create, Read, Update, Delete*).

La aplicación se divide en cuatro proyectos independientes dentro de una misma solución de Visual Studio:

| Capa | Proyecto | Responsabilidad |
|------|----------|-----------------|
| **Entidad (Entity)** | `EntityLayer.Ex1` | Define la clase `Videojuego`, un objeto de transporte de datos (DTO) con una propiedad por cada columna de la tabla. No conoce SQL ni la interfaz. |
| **Acceso a Datos (DAL)** | `DAL.Ex1` | Contiene `VideojuegoDAL`, la única clase que conoce la cadena de conexión, las sentencias SQL y ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`). Devuelve `DataTable` en las lecturas. |
| **Lógica de Negocio (BLL)** | `BLL.Ex1` | Contiene `VideojuegoBLL`. Valida las reglas del negocio y actúa como intermediario: recibe los datos de la interfaz, los valida y los entrega a la DAL. |
| **Presentación (WebApp)** | `WebApp.Ex1` | Página `Default.aspx` (Web Forms). Contiene el formulario de captura, el `GridView` de listado y el *code-behind* con los eventos. **Nunca** llama directamente a la DAL. |

El beneficio de esta separación es la **independencia de responsabilidades**: si mañana se cambia SQL Server por otro motor, solo se modifica la DAL; si se cambia la página web por una aplicación de escritorio, se reutilizan Entity, DAL y BLL sin cambios. Además, el código queda más ordenado, es más fácil de mantener y de probar por partes.

**Diagrama de dependencias (una flecha significa "referencia a"):**

```text
        ┌───────────────────────────────────────────────┐
        │  WebApp.Ex1  (Default.aspx + Code-Behind)      │
        │  Presentación: captura datos y muestra el grid │
        └───────────────────┬───────────────────────────┘
                            │  referencia a BLL y Entity
                            ▼
        ┌───────────────────────────────────────────────┐
        │  BLL.Ex1  (VideojuegoBLL)                      │
        │  Reglas de negocio y validaciones              │
        └───────────────────┬───────────────────────────┘
                            │  referencia a DAL y Entity
                            ▼
        ┌───────────────────────────────────────────────┐
        │  DAL.Ex1  (VideojuegoDAL)                      │
        │  ADO.NET: SqlConnection / SqlCommand / Adapter │
        └───────────────────┬───────────────────────────┘
                            │  TDS (red)
                            ▼
        ┌───────────────────────────────────────────────┐
        │  SQL Server  →  ColeccionJuegosDB              │
        │  Tabla TBL_VIDEOJUEGOS                         │
        └───────────────────────────────────────────────┘

        EntityLayer.Ex1 (Videojuego) es referenciada por DAL, BLL y WebApp.
```

> **Regla de oro respetada:** la WebApp **no** referencia a la DAL. Toda petición pasa obligatoriamente por la BLL.

---

## 2. Tecnologías / Frameworks

| Elemento | Versión / Detalle |
|----------|-------------------|
| Framework | **ASP.NET Framework 2.0** (`.NET Framework v2.0`, `TargetFrameworkVersion`) |
| Modelo web | **ASP.NET Web Forms** (página `.aspx` con *code-behind*) |
| Lenguaje | **C#** (sintaxis compatible con C# 2.0: propiedades con campos de respaldo, sin LINQ ni `var`) |
| Bibliotecas de Clases | Proyectos `Class Library` para EntityLayer, DAL y BLL |
| Acceso a datos | **ADO.NET** clásico: `System.Data.SqlClient` (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`, `SqlParameter`) |
| Motor de base de datos | **Microsoft SQL Server** (base `ColeccionJuegosDB`) |
| Controles ASP.NET | `TextBox`, `DropDownList`, `Button`, `Label`, `HiddenField`, `GridView`, `LinkButton`, `BoundField`, `TemplateField` |
| Estilos | **CSS puro** en etiqueta `<style>` interna (sin Bootstrap ni librerías externas) |
| IDE | Microsoft Visual Studio (solución `Sarasti.Sebastian.Ex1.slnx`) |

---

## 3. Pasos principales realizados

1. **Creación de la base de datos en SQL Server.**
   Se creó la base `ColeccionJuegosDB` y dentro de ella la tabla `TBL_VIDEOJUEGOS` con las columnas `ID` (int, *identity*), `TITULO` (varchar 100), `PLATAFORMA` (varchar 50), `ANO_LANZAMIENTO` (int), `HORAS_JUGADAS` (int) y `TERMINADO` (varchar 2, admite `'SI'` o `'NO'`). También se creó el *login* de SQL Server `Sarasti.Sebastian.Ex1` con su contraseña y se le asignó el rol `db_owner`.

   > **[INSERTAR CAPTURA DE PANTALLA DE: la base de datos ColeccionJuegosDB y la tabla TBL_VIDEOJUEGOS creadas en SQL Server Management Studio]**

2. **Creación de la solución y de los cuatro proyectos en Visual Studio.**
   Se creó una solución en blanco y se agregaron tres proyectos de tipo *Class Library* (`EntityLayer.Ex1`, `DAL.Ex1`, `BLL.Ex1`) y un proyecto de tipo *ASP.NET Web Application (.NET Framework)* llamado `WebApp.Ex1`. Todos con **.NET Framework 2.0** como framework de destino.

   > **[INSERTAR CAPTURA DE PANTALLA DEL: Explorador de soluciones mostrando los cuatro proyectos de la solución]**

3. **Referenciación correcta entre capas.**
   Se establecieron las referencias *solo* en el sentido permitido por la arquitectura:
   - `DAL.Ex1` → referencia a `EntityLayer.Ex1`.
   - `BLL.Ex1` → referencia a `DAL.Ex1` y a `EntityLayer.Ex1`.
   - `WebApp.Ex1` → referencia a `BLL.Ex1` y a `EntityLayer.Ex1` (**no** a la DAL).

   > **[INSERTAR CAPTURA DE PANTALLA DE: la ventana "Agregar referencia" o el nodo "Referencias" de cada proyecto mostrando las dependencias entre capas]**

4. **Codificación de la capa Entidad.**
   Se creó `Videojuego.cs` con la clase pública `Videojuego`, un campo privado y su propiedad pública por cada columna de la tabla (`Id`, `Titulo`, `Plataforma`, `AnoLanzamiento`, `HorasJugadas`, `Terminado`).

   > **[INSERTAR CAPTURA DE PANTALLA DE: el archivo Videojuego.cs con la clase y sus propiedades]**

5. **Codificación de la capa de Acceso a Datos (DAL).**
   Se creó `VideojuegoDAL.cs` con la cadena de conexión declarada como constante estática y los cuatro métodos del CRUD: `SelectAll()` (devuelve un `DataTable` llenado con `SqlDataAdapter`), `Insert()`, `Update()` y `Delete()`, todos con parámetros (`@TITULO`, `@PLATAFORMA`, `@ANO`, `@HORAS`, `@TERMINADO`, `@ID`) para evitar inyección SQL. El cierre de conexiones se garantiza con bloques `using`.

   > **[INSERTAR CAPTURA DE PANTALLA DE: el archivo VideojuegoDAL.cs, especialmente la cadena de conexión y el método SelectAll]**

6. **Codificación de la capa de Lógica de Negocio (BLL).**
   Se creó `VideojuegoBLL.cs`, que instancia internamente la DAL y expone los métodos `Listar()`, `Insertar()`, `Actualizar()` y `Eliminar()`, además de `Validar()`, donde se aplican las reglas del negocio (campos obligatorios, longitudes máximas, rango del año, horas no negativas y valores permitidos en `TERMINADO`).

   > **[INSERTAR CAPTURA DE PANTALLA DE: el archivo VideojuegoBLL.cs con la instancia de la DAL y las validaciones]**

7. **Diseño de la interfaz en una sola página (`Default.aspx`).**
   Se construyó una única página que realiza todo el CRUD: en la parte superior un panel con los `TextBox` (`Título`, `Plataforma`, `Año`, `Horas`), un `DropDownList` para `TERMINADO` (`SI`/`NO`) y los botones **Guardar** y **Limpiar**; en la parte inferior un `GridView` con las columnas de la tabla y dos `LinkButton` por fila (**Editar** y **Eliminar**). Un `HiddenField` (`hfId`) guarda el ID del registro en edición para distinguir entre insertar y actualizar.

   > **[INSERTAR CAPTURA DE PANTALLA DE: el diseñador de Default.aspx en Visual Studio con el formulario y el GridView]**

8. **Aplicación de la temática visual (CSS puro).**
   Se agregó una hoja de estilos interna en la etiqueta `<style>` con la paleta solicitada: fondo morado oscuro `#2b194d`, paneles casi negros `#12101F`, botones dorados `#F3AF19` con texto negro, bordes y acentos azul brillante `#29C5F6`, y textos en cyan claro `#9bf0fa` y blanco. No se utilizó Bootstrap ni ninguna librería externa.

   > **[INSERTAR CAPTURA DE PANTALLA DE: el código CSS dentro de la etiqueta <style> del archivo Default.aspx]**

9. **Programación del code-behind (`Default.aspx.cs`).**
   Se implementaron los eventos: `Page_Load` (carga inicial del grid), `btnGuardar_Click` (inserta o actualiza según `hfId`), `btnCancelar_Click` (limpia el formulario), `gvVideojuegos_RowCommand` (evento **Editar**, carga la fila en el formulario) y `gvVideojuegos_RowDeleting` (evento **Eliminar**). Todos los eventos se comunican exclusivamente con `VideojuegoBLL`.

   > **[INSERTAR CAPTURA DE PANTALLA DE: el archivo Default.aspx.cs con los eventos btnGuardar_Click y gvVideojuegos_RowDeleting]**

10. **Pruebas de funcionalidad.**
    Se ejecutó la aplicación con IIS Express y se verificaron las cuatro operaciones del CRUD contra la base de datos, comprobando el resultado tanto en la página como en la tabla con `SELECT * FROM TBL_VIDEOJUEGOS`.

    > **[INSERTAR CAPTURA DE PANTALLA DE: la aplicación en ejecución mostrando el formulario y el GridView con registros]**

---

## 4. Estructura final de la solución

```text
Sarasti.Sebastian.Ex1.slnx
│
├── EntityLayer.Ex1/            (Class Library – .NET 2.0)
│   └── Videojuego.cs           → clase de entidad
│
├── DAL.Ex1/                    (Class Library – .NET 2.0)
│   └── VideojuegoDAL.cs        → CRUD con ADO.NET
│
├── BLL.Ex1/                    (Class Library – .NET 2.0)
│   └── VideojuegoBLL.cs        → lógica y validaciones
│
├── WebApp.Ex1/                 (ASP.NET Web Application – .NET 2.0)
│   ├── Default.aspx            → interfaz + CSS interno
│   ├── Default.aspx.cs         → eventos (code-behind)
│   ├── Default.aspx.designer.cs→ declaración de controles
│   └── Web.config
│
└── BaseDatos/
    └── ColeccionJuegosDB.sql   → script de creación de la BD
```

**Cadena de conexión utilizada** (declarada como constante estática dentro de `VideojuegoDAL`):

```text
Data Source=localhost;Initial Catalog=ColeccionJuegosDB;User ID=Sarasti.Sebastian.Ex1;Password=Password123!
```

---

## 5. Script de base de datos

```sql
IF DB_ID('ColeccionJuegosDB') IS NULL
BEGIN
    EXEC('CREATE DATABASE ColeccionJuegosDB');
END
GO

USE ColeccionJuegosDB;
GO

IF OBJECT_ID('dbo.TBL_VIDEOJUEGOS', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TBL_VIDEOJUEGOS
    (
        ID               INT IDENTITY(1,1) NOT NULL,
        TITULO           VARCHAR(100)      NOT NULL,
        PLATAFORMA       VARCHAR(50)       NOT NULL,
        ANO_LANZAMIENTO  INT               NOT NULL,
        HORAS_JUGADAS    INT               NOT NULL,
        TERMINADO        VARCHAR(2)        NOT NULL,
        CONSTRAINT PK_TBL_VIDEOJUEGOS PRIMARY KEY (ID),
        CONSTRAINT CK_TBL_VIDEOJUEGOS_TERMINADO CHECK (TERMINADO IN ('SI','NO'))
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = 'Sarasti.Sebastian.Ex1')
BEGIN
    CREATE LOGIN [Sarasti.Sebastian.Ex1]
        WITH PASSWORD = 'Password123!', CHECK_POLICY = OFF, CHECK_EXPIRATION = OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'Sarasti.Sebastian.Ex1')
BEGIN
    CREATE USER [Sarasti.Sebastian.Ex1] FOR LOGIN [Sarasti.Sebastian.Ex1];
END
GO

EXEC sp_addrolemember 'db_owner', 'Sarasti.Sebastian.Ex1';
GO
```

> **[INSERTAR CAPTURA DE PANTALLA DE: la ejecución exitosa del script en SQL Server Management Studio]**

---

## 6. Paso a paso para ejecutar y probar la aplicación

### 6.1. Preparar la base de datos

1. Abrir **SQL Server Management Studio** y conectarse a la instancia `localhost` con autenticación de Windows.
2. Abrir el archivo `BaseDatos/ColeccionJuegosDB.sql` del proyecto (**Archivo → Abrir → Archivo…**).
3. Ejecutar el script completo con **F5** o el botón *Ejecutar*.
4. Verificar en el *Explorador de objetos* que existan la base `ColeccionJuegosDB` y la tabla `dbo.TBL_VIDEOJUEGOS`.
5. **Importante:** el servidor debe tener habilitado el **modo de autenticación mixta** (SQL Server y Windows), porque la cadena de conexión usa un usuario de SQL (`Sarasti.Sebastian.Ex1`). Si no está habilitado: clic derecho en el servidor → **Propiedades → Seguridad → "SQL Server and Windows Authentication mode"** → Aceptar → **reiniciar el servicio** de SQL Server.

### 6.2. Abrir y compilar la solución

6. Abrir el archivo `Sarasti.Sebastian.Ex1.slnx` con Visual Studio (doble clic). Deben aparecer los cuatro proyectos.
   *Si algún proyecto no aparece:* clic derecho sobre la solución → **Agregar → Proyecto existente…** y seleccionar el `.csproj` correspondiente.
7. Revisar las referencias de cada proyecto (**Referencias → clic derecho → Agregar referencia → Proyecto**):
   - `DAL.Ex1` → `EntityLayer.Ex1`
   - `BLL.Ex1` → `DAL.Ex1` y `EntityLayer.Ex1`
   - `WebApp.Ex1` → `BLL.Ex1` y `EntityLayer.Ex1`
8. Compilar la solución: **Compilar → Compilar solución** (`Ctrl + Shift + B`). Debe terminar con **"0 errores"**.

   > **[INSERTAR CAPTURA DE PANTALLA DE: la ventana de resultados de compilación mostrando "Compilación correcta" y 0 errores]**

### 6.3. Ejecutar la aplicación

9. En el **Explorador de soluciones**, clic derecho sobre `WebApp.Ex1` → **Establecer como proyecto de inicio**.
10. Presionar **F5** (o `Ctrl + F5` para no depurar). IIS Express levantará el sitio y abrirá el navegador en:
    `http://localhost:62436/Default.aspx`
11. La página debe mostrarse con el fondo morado oscuro, el panel del formulario y el `GridView` con los registros de prueba (si se insertaron en el script).

### 6.4. Probar el CRUD

12. **Crear:** llenar *Título*, *Plataforma*, *Año* y *Horas*, elegir `TERMINADO = NO` y presionar **Guardar**. El mensaje debe indicar que el videojuego se registró y la nueva fila aparece al final del grid.
13. **Leer:** el `GridView` se recarga automáticamente con `bll.Listar()` cada vez que se guarda o elimina un registro.
14. **Editar:** presionar **Editar** en una fila. Los datos suben al formulario, el botón cambia a **Actualizar** y el mensaje indica qué ID se está editando. Modificar algún campo y presionar **Actualizar**.
15. **Eliminar:** presionar **Eliminar** en una fila y aceptar el mensaje de confirmación del navegador. La fila desaparece del grid.
16. **Validaciones:** intentar guardar con el título vacío, con un año no numérico (`"abc"`) o con un año fuera de rango; la aplicación debe mostrar el mensaje de error de la BLL sin insertar nada.
17. **Limpiar:** presionar **Limpiar** para cancelar una edición y dejar el formulario listo para un registro nuevo.

### 6.5. Solución de problemas frecuentes

| Síntoma | Causa probable | Solución |
|---------|----------------|----------|
| *"Login failed for user 'Sarasti.Sebastian.Ex1'"* | El login no existe o el servidor está en modo solo Windows | Ejecutar la parte del script que crea el login y habilitar autenticación mixta; reiniciar el servicio |
| *"A network-related or instance-specific error..."* | SQL Server no está corriendo o los protocolos TCP/IP están deshabilitados | Iniciar el servicio *SQL Server (MSSQLSERVER)* desde `services.msc` |
| *"Cannot open database ColeccionJuegosDB requested by the login"* | El usuario no tiene permisos sobre la base | Ejecutar `EXEC sp_addrolemember 'db_owner', 'Sarasti.Sebastian.Ex1';` |
| El grid aparece vacío | No hay registros en la tabla | Insertar datos con la aplicación o con el `INSERT` del script |
| *"The GridView fired event RowDeleting which wasn't handled"* | Falta el atributo `OnRowDeleting` en el ASPX | Verificar que el GridView tenga `OnRowDeleting="gvVideojuegos_RowDeleting"` |

---

## 7. Pruebas de funcionalidad

| # | Caso de prueba | Acción realizada | Resultado esperado | Resultado obtenido |
|---|----------------|------------------|--------------------|--------------------|
| 1 | Registrar videojuego | Llenar el formulario y presionar **Guardar** | Mensaje de confirmación y nueva fila en el grid | Correcto |
| 2 | Validar campo obligatorio | Dejar el título vacío y presionar **Guardar** | Mensaje "Debe ingresar el título del videojuego." | Correcto |
| 3 | Validar tipo de dato | Escribir `"abc"` en el año y presionar **Guardar** | Mensaje "El año de lanzamiento debe ser un número entero." | Correcto |
| 4 | Validar rango | Escribir `1800` en el año | Mensaje de rango permitido (1950–2100) | Correcto |
| 5 | Cargar registro para editar | Presionar **Editar** en una fila | Los datos aparecen en el formulario y el botón cambia a **Actualizar** | Correcto |
| 6 | Actualizar registro | Modificar las horas jugadas y presionar **Actualizar** | El grid refleja el nuevo valor | Correcto |
| 7 | Eliminar registro | Presionar **Eliminar** y aceptar la confirmación | La fila desaparece del grid y de la base de datos | Correcto |
| 8 | Cancelar edición | Presionar **Limpiar** durante una edición | El formulario se vacía y el botón vuelve a **Guardar** | Correcto |
| 9 | Persistencia | Ejecutar `SELECT * FROM TBL_VIDEOJUEGOS` en SSMS | Los datos coinciden con lo mostrado en la página | Correcto |

> **[INSERTAR CAPTURA DE PANTALLA DE: el GridView con varios registros y el mensaje de confirmación de guardado]**

> **[INSERTAR CAPTURA DE PANTALLA DE: el mensaje de validación al intentar guardar un registro incompleto]**

> **[INSERTAR CAPTURA DE PANTALLA DE: la consulta SELECT en SQL Server mostrando los registros insertados desde la aplicación]**

---

## 8. Conclusiones

- La separación en capas permitió que cada proyecto tuviera una única responsabilidad: la entidad solo modela datos, la DAL solo habla con SQL Server, la BLL solo aplica reglas de negocio y la WebApp solo se ocupa de la interfaz.
- El uso de **parámetros** (`SqlParameter`) en lugar de concatenar cadenas evita la inyección SQL y permite reutilizar los comandos.
- La restricción de que la WebApp **no** referencie a la DAL obliga a pasar siempre por la BLL, lo que garantiza que ninguna validación sea evitable desde la interfaz.
- El `HiddenField` resultó una solución simple y efectiva para reutilizar el mismo formulario y el mismo botón tanto para insertar como para actualizar, cumpliendo el requisito de resolver todo el CRUD en una sola página.
- ADO.NET con `DataTable` es suficiente y adecuado para un `GridView` en .NET Framework 2.0, sin necesidad de ORM ni de librerías adicionales.
