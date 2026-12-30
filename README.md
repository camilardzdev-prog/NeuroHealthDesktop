# NeuroHealth Desktop

[Presentación](https://camilardzdev-prog.github.io/NeuroHealthDesktop/) · [Descargar demo para Windows x64](https://github.com/camilardzdev-prog/NeuroHealthDesktop/releases/download/v1.0.0/NeuroHealth-Windows-x64.zip) · [Pruebas en Windows](https://github.com/camilardzdev-prog/NeuroHealthDesktop/actions/workflows/pruebas.yml)

NeuroHealth es un proyecto que realicé en C# y Windows Forms para simular el ingreso de pacientes a una guardia.

**Usá solo datos ficticios.** Las reglas de clasificación no tienen validación clínica y la aplicación no está preparada para atender pacientes reales.

![NeuroHealth después de evaluar el segundo caso de la demo](docs/demo.png)

## Cómo abrir la demo en Windows

Si descargaste la versión portátil para Windows x64, descomprimí toda la carpeta y abrí `NeuroHealthDesktop.exe`. La demo ya trae tres casos de ejemplo. Los cambios se guardan en memoria y se pierden cuando cerrás la aplicación.

Si preferís ejecutarla desde el código fuente, necesitás el SDK de .NET 10. Abrí PowerShell en la carpeta del proyecto y ejecutá este comando.

```powershell
dotnet run --project NeuroHealthDesktop.csproj
```

También podés abrir `NeuroHealthDesktop.slnx` en una versión de Visual Studio compatible con .NET 10.

## Probá con la segunda fila

Elegí **Ejemplo B** en la lista de espera y hacé clic en **Evaluar**. B pasa a admitidos y A sigue en espera. Si abrís **Estadísticas**, vas a ver dos casos admitidos y uno en espera.

Elegí B otra vez, ahora en la tabla de admitidos. En **Observaciones** podés agregar una nota y después buscarla con el DNI `90000002`.

Para cargar un caso propio, entrá en **Nuevo paciente**. Usá un DNI ficticio de ocho cifras que no empiece con cero. Si elegís **Pediátrico**, completá también el nombre del adulto responsable. Al guardar, el caso aparece en la lista de espera.

## Por qué importa qué fila elegís

Al principio usé una cola que siempre sacaba al primer paciente. El formulario, en cambio, permitía elegir a cualquiera. Si seleccionaba B, el programa podía clasificar a A con los signos de B.

Ahora el formulario envía el DNI seleccionado. El [servicio de pacientes](Servicios/ServicioPacientes.cs) busca los signos en esa misma ficha y espera la confirmación del repositorio antes de moverla a admitidos. Una [prueba de interfaz](tests/Program.cs) repite el ejemplo y comprueba que A siga en espera.

## Pruebas

```powershell
dotnet build tests/Pruebas.csproj -c Release -warnaserror
dotnet run --project tests/Pruebas.csproj -c Release --no-build
```

Las 23 pruebas usan datos en memoria. Algunas abren los formularios en segundo plano para comprobar qué pasa al hacer clic en los botones. GitHub Actions las ejecuta en Windows.

## Persistencia opcional en SQL Server

Todavía no probé la persistencia con una instancia real de SQL Server. Si querés probarla, creá una base vacía llamada `NeuroHealthDemo` y ejecutá el [script de creación de tablas](Datos/esquema.sql) en esa base. El script no importa las notas que la primera versión guardaba en archivos de texto.

Si usás SQL Express en tu equipo con autenticación de Windows, podés probar esta configuración desde PowerShell.

```powershell
$env:NEUROHEALTH_SQL = 'Server=localhost\SQLEXPRESS;Database=NeuroHealthDemo;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=5'
dotnet run --project NeuroHealthDesktop.csproj
Remove-Item Env:NEUROHEALTH_SQL
```

El ejemplo acepta el certificado de desarrollo local. No incluyas contraseñas en el repositorio. El modo SQL empieza vacío. Para probarlo, registrá dos casos ficticios, evaluá el segundo, agregá una nota con dos líneas, cerrá la aplicación y repetí los comandos para abrirla con la misma configuración. Verificá que se conservaron los DNI, el nivel y la nota.

## Límites del proyecto

El modelo admite una sola visita por DNI. Las consultas SQL son síncronas y las listas completas se cargan en memoria. La aplicación no implementa autenticación propia, permisos por rol ni auditoría de accesos.
