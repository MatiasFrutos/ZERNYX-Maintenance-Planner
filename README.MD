# ZERNYX Maintenance Planner

ZERNYX Maintenance Planner es una herramienta de escritorio desarrollada en C# WinForms para planificar, registrar y controlar mantenimientos técnicos preventivos, correctivos e inspecciones operativas.

Está pensada para pymes, técnicos, áreas de mantenimiento, soporte IT, seguridad electrónica, edificios, talleres, plantas, oficinas y cualquier entorno donde sea necesario controlar equipos, vencimientos, responsables y tareas pendientes.

============================================================
DESCRIPCIÓN GENERAL
============================================================

ZERNYX Maintenance Planner permite administrar mantenimientos técnicos desde una interfaz local, simple y profesional.

La herramienta permite cargar activos o equipos, asignarles una fecha programada, definir prioridad, estado, responsable, observaciones y realizar seguimiento visual de vencimientos.

El sistema guarda los datos localmente en formato JSON, sin necesidad de base de datos ni conexión a internet.

============================================================
FUNCIONALIDADES PRINCIPALES
============================================================

- Crear mantenimientos técnicos.
- Editar mantenimientos existentes.
- Eliminar registros.
- Marcar mantenimientos como completados.
- Cargar equipo o activo.
- Cargar ubicación.
- Seleccionar tipo de mantenimiento.
- Seleccionar prioridad.
- Seleccionar estado.
- Definir fecha programada.
- Asignar responsable.
- Agregar observaciones técnicas.
- Buscar registros por texto.
- Filtrar por estado.
- Filtrar por prioridad.
- Filtrar por tipo.
- Visualizar mantenimientos vencidos.
- Visualizar próximos vencimientos.
- Exportar reporte en TXT.
- Guardar información localmente.
- Cargar datos automáticamente al iniciar.

============================================================
TIPOS DE MANTENIMIENTO DISPONIBLES
============================================================

- Preventivo
- Correctivo
- Inspección
- Limpieza
- Calibración
- Revisión eléctrica
- Revisión mecánica
- Software / Sistema
- Otro

============================================================
ESTADOS DISPONIBLES
============================================================

- Pendiente
- En curso
- Completado
- Postergado
- Cancelado

============================================================
PRIORIDADES DISPONIBLES
============================================================

- Baja
- Media
- Alta
- Crítica

============================================================
MÉTRICAS DEL PANEL
============================================================

La pantalla principal muestra indicadores rápidos:

TOTAL:
Cantidad total de mantenimientos cargados.

PENDIENTES:
Cantidad de tareas abiertas o en curso.

VENCIDOS:
Cantidad de mantenimientos cuya fecha programada ya venció y todavía no fueron completados ni cancelados.

7 DÍAS:
Cantidad de mantenimientos próximos a vencer dentro de los próximos 7 días.

============================================================
TECNOLOGÍAS UTILIZADAS
============================================================

Lenguaje: C#
Framework: .NET 8
Interfaz: Windows Forms
Persistencia local: JSON
Sistema operativo objetivo: Windows
Dependencias externas: Ninguna

============================================================
ESTRUCTURA DEL PROYECTO
============================================================

ZERNYX-Maintenance-Planner/
│
├─ ZERNYX-Maintenance-Planner.csproj
├─ Program.cs
├─ MainForm.cs
└─ README.md

============================================================
REQUISITOS
============================================================

Para ejecutar o compilar el proyecto necesitás:

- Windows 10 o superior.
- .NET SDK 8 o superior.
- Visual Studio 2022, Visual Studio Code o PowerShell.

Verificar versión instalada de .NET:

dotnet --version

============================================================
CREAR EL PROYECTO DESDE CERO
============================================================

Desde PowerShell o terminal:

dotnet new winforms -n ZERNYX-Maintenance-Planner

Entrar al proyecto:

cd ZERNYX-Maintenance-Planner

Reemplazar los archivos generados por:

Program.cs
MainForm.cs
ZERNYX-Maintenance-Planner.csproj

============================================================
CONFIGURACIÓN DEL ARCHIVO .CSPROJ
============================================================

El archivo ZERNYX-Maintenance-Planner.csproj debe tener una configuración similar a:

<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net8.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>disable</Nullable>
  </PropertyGroup>

</Project>

============================================================
COMANDOS PARA EJECUTAR
============================================================

Restaurar dependencias:

dotnet restore

Compilar:

dotnet build

Ejecutar:

dotnet run

Comando completo recomendado:

dotnet clean
dotnet restore
dotnet build
dotnet run

============================================================
GENERAR EJECUTABLE .EXE
============================================================

Para generar una versión final en un solo archivo ejecutable:

dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true

El ejecutable queda en:

bin\Release\net8.0-windows\win-x64\publish\

============================================================
EJECUTAR EL .EXE
============================================================

Luego de publicar el proyecto, entrar a la carpeta:

bin\Release\net8.0-windows\win-x64\publish\

Ejecutar el archivo generado:

ZERNYX-Maintenance-Planner.exe

El nombre exacto puede variar según el nombre configurado en el proyecto.

============================================================
ARCHIVOS PRINCIPALES
============================================================

Program.cs

Contiene el punto de entrada principal de la aplicación.

------------------------------------------------------------

MainForm.cs

Contiene:

- Construcción visual de la interfaz.
- Formulario lateral de carga.
- Panel de filtros.
- Cards de métricas.
- Tabla de mantenimientos.
- Lógica de guardado.
- Lógica de edición.
- Lógica de eliminación.
- Exportación TXT.
- Persistencia local JSON.
- Modelo MaintenanceItem.

------------------------------------------------------------

ZERNYX-Maintenance-Planner.csproj

Contiene la configuración del proyecto .NET.

============================================================
GUARDADO DE DATOS
============================================================

La aplicación guarda los mantenimientos localmente en formato JSON.

Ruta aproximada de guardado:

C:\Users\TU_USUARIO\AppData\Roaming\ZERNYX\MaintenancePlanner\maintenance_items.json

El archivo se crea automáticamente al ejecutar la aplicación por primera vez.

============================================================
DATOS DE PRUEBA
============================================================

Si no existe un archivo de datos previo, la aplicación crea algunos registros iniciales de ejemplo, como:

- Tablero eléctrico principal.
- Cámara perimetral Norte.
- Servidor administrativo.

Estos registros sirven para visualizar la herramienta funcionando desde el primer inicio.

============================================================
USO BÁSICO
============================================================

1. Abrir ZERNYX Maintenance Planner.

2. Completar el formulario lateral:
   - Equipo / Activo.
   - Ubicación.
   - Tipo.
   - Prioridad.
   - Estado.
   - Fecha programada.
   - Responsable.
   - Observaciones.

3. Presionar Guardar mantenimiento.

4. El registro aparecerá en la tabla principal.

5. Para editar:
   - Hacer doble clic sobre un mantenimiento.
   - Modificar los datos.
   - Presionar Guardar mantenimiento.

6. Para completar:
   - Seleccionar un mantenimiento.
   - Presionar Marcar completado.

7. Para eliminar:
   - Seleccionar un mantenimiento.
   - Presionar Eliminar.

8. Para exportar:
   - Presionar Exportar TXT.

============================================================
FILTROS DISPONIBLES
============================================================

La aplicación permite filtrar por:

Texto:
Busca por equipo, ubicación, responsable u observación.

Estado:
- Todos
- Pendiente
- En curso
- Completado
- Postergado
- Cancelado

Prioridad:
- Todas
- Baja
- Media
- Alta
- Crítica

Tipo:
- Todos
- Preventivo
- Correctivo
- Inspección
- Limpieza
- Calibración
- Revisión eléctrica
- Revisión mecánica
- Software / Sistema
- Otro

============================================================
EXPORTACIÓN DE REPORTE
============================================================

El botón Exportar TXT genera un reporte técnico con todos los mantenimientos cargados.

El archivo incluye:

- Fecha de exportación.
- Total de registros.
- ID del mantenimiento.
- Equipo / Activo.
- Ubicación.
- Tipo.
- Prioridad.
- Estado.
- Fecha programada.
- Responsable.
- Estado de vencimiento.
- Observaciones.

Nombre sugerido del archivo:

ZERNYX_Maintenance_Report_YYYYMMDD_HHMM.txt

============================================================
LÓGICA DE VENCIMIENTOS
============================================================

La aplicación clasifica visualmente los vencimientos:

Vencido:
Cuando la fecha programada es anterior al día actual y el estado no es Completado ni Cancelado.

Hoy:
Cuando la fecha programada coincide con el día actual.

Próximo:
Cuando la fecha programada está dentro de los próximos 7 días y el estado no es Completado ni Cancelado.

Programado:
Cuando la fecha está más adelante y todavía no está vencida.

Finalizado:
Cuando el estado es Completado.

Cancelado:
Cuando el estado es Cancelado.

============================================================
CASOS DE USO REALES
============================================================

La herramienta puede usarse para controlar:

- Mantenimiento de cámaras de seguridad.
- Revisión de tableros eléctricos.
- Control de servidores.
- Revisión de notebooks o PCs.
- Mantenimiento de impresoras.
- Limpieza de equipos.
- Revisión de routers y switches.
- Control de bombas.
- Control de portones eléctricos.
- Inspecciones de planta.
- Mantenimiento preventivo mensual.
- Tareas técnicas pendientes.
- Seguimiento de proveedores.
- Auditorías internas.
- Rutinas de soporte IT.

============================================================
CLIENTES OBJETIVO
============================================================

ZERNYX Maintenance Planner puede ser útil para:

- Pymes.
- Oficinas.
- Estudios contables.
- Comercios.
- Talleres.
- Edificios.
- Consorcios.
- Empresas de seguridad electrónica.
- Técnicos independientes.
- Áreas de mantenimiento.
- Áreas de soporte IT.
- Plantas industriales pequeñas.
- Depósitos.
- Escuelas.
- Instituciones.

============================================================
MODELO COMERCIAL SUGERIDO
============================================================

La herramienta puede venderse como:

Versión básica:
Aplicación local para control de mantenimientos.

Versión personalizada:
Aplicación con logo del cliente, campos propios y estética adaptada.

Versión pro:
Incluye reportes mejorados, exportación avanzada, historial y filtros adicionales.

Versión empresa:
Incluye base de datos, usuarios, roles, múltiples técnicos y panel web.

============================================================
POSIBLES MEJORAS FUTURAS
============================================================

- Exportar a PDF.
- Exportar a Excel o CSV.
- Agregar base de datos SQLite.
- Agregar historial por equipo.
- Agregar adjuntos o fotos.
- Agregar firma del técnico.
- Agregar firma del cliente.
- Agregar recordatorios.
- Agregar calendario mensual.
- Agregar vista tipo agenda.
- Agregar dashboard gráfico.
- Agregar logo personalizado.
- Agregar múltiples usuarios.
- Agregar roles.
- Agregar alertas por vencimiento.
- Agregar notificaciones locales.
- Agregar impresión directa.
- Agregar plantillas por rubro.
- Agregar campo proveedor.
- Agregar costo estimado.
- Agregar repuestos usados.
- Agregar horas trabajadas.
- Agregar prioridad visual con colores.
- Agregar backup automático del JSON.
- Agregar sincronización con servidor.
- Agregar instalador MSI.
- Agregar firma digital del ejecutable.

============================================================
SEGURIDAD
============================================================

La herramienta funciona localmente.

No envía información a internet.
No requiere conexión externa.
No utiliza servidores externos.
No almacena credenciales.
No modifica configuraciones del sistema.
No ejecuta comandos críticos.
No requiere permisos de administrador para uso normal.

Los datos se guardan únicamente en el equipo local del usuario.

============================================================
MANTENIMIENTO DEL ARCHIVO JSON
============================================================

El archivo JSON puede respaldarse manualmente desde:

AppData\Roaming\ZERNYX\MaintenancePlanner\maintenance_items.json

Recomendación:

Realizar copias periódicas de este archivo si la herramienta se usa en producción.

============================================================
SOLUCIÓN DE PROBLEMAS
============================================================

Si la aplicación no compila:

1. Verificar que .NET 8 esté instalado.

dotnet --version

2. Limpiar compilación anterior.

dotnet clean

3. Restaurar dependencias.

dotnet restore

4. Compilar nuevamente.

dotnet build

5. Ejecutar.

dotnet run

------------------------------------------------------------

Si no se guardan datos:

- Verificar permisos de escritura del usuario.
- Revisar la carpeta AppData\Roaming.
- Ejecutar la aplicación con permisos normales de usuario.
- Confirmar que el antivirus no bloquee la escritura del archivo JSON.

------------------------------------------------------------

Si no aparecen datos:

- Revisar si existe el archivo maintenance_items.json.
- Eliminar el archivo para regenerar datos iniciales de prueba.
- Volver a ejecutar la aplicación.

============================================================
COMANDOS RÁPIDOS
============================================================

Crear proyecto:

dotnet new winforms -n ZERNYX-Maintenance-Planner

Entrar al proyecto:

cd ZERNYX-Maintenance-Planner

Limpiar:

dotnet clean

Restaurar:

dotnet restore

Compilar:

dotnet build

Ejecutar:

dotnet run

Publicar EXE:

dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true

============================================================
AUTOR
============================================================

Desarrollo realizado por:

Matías Isaac Frutos Gonzales
ZERNYX

============================================================
NOMBRE DEL PROYECTO
============================================================

ZERNYX Maintenance Planner

Herramienta local de planificación y seguimiento de mantenimientos técnicos.

============================================================
LICENCIA
============================================================

Proyecto creado con fines técnicos, educativos, operativos y comerciales.

Puede adaptarse, modificarse y ampliarse según necesidades internas o de clientes.

============================================================
ESTADO DEL PROYECTO
============================================================

Versión inicial funcional.

Estado: estable para pruebas locales, demostraciones y uso técnico básico.

============================================================
FIN DEL README
============================================================