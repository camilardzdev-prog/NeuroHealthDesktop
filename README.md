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

## Cómo se usa

Para empezar, te recomiendo probar con **Ejemplo B**, la segunda fila de la lista de espera. Seleccionala y hacé clic en **Evaluar**. Vas a ver que B pasa a la tabla de admitidos y A sigue en espera. Si abrís **Estadísticas** en ese momento, vas a encontrar dos casos admitidos y uno en espera.

Para agregar una nota, seleccioná **Ejemplo B** en la tabla de admitidos, abrí **Observaciones**, escribí el texto y hacé clic en **Agregar**. Podés volver a consultar la nota buscando el DNI `90000002`.

Si querés cargar un caso desde cero, entrá en **Nuevo paciente**. Usá un DNI ficticio de ocho cifras que no empiece con cero y completá los datos y los signos vitales. Si elegís **Pediátrico**, también tenés que indicar quién es el adulto responsable. Al guardar, el nuevo registro aparece en la lista de espera.

## Por qué te propuse probar con la segunda fila

En la primera versión encontré un problema justo en ese paso. Al elegir la segunda fila, el programa podía tomar los signos de B y usarlos para clasificar a A, que estaba primero en la cola.

Ahora el formulario envía únicamente el DNI seleccionado. El servicio busca los signos de esa misma ficha y espera a que se confirme el guardado antes de moverla a admitidos. Una de las pruebas automatizadas repite ese recorrido y comprueba que A siga en espera.

## Pruebas

```powershell
dotnet build tests/Pruebas.csproj -c Release -warnaserror
dotnet run --project tests/Pruebas.csproj -c Release --no-build
```

La suite incluye 23 comprobaciones en memoria y abre los formularios en segundo plano. También dejé configurado GitHub Actions para ejecutar estas pruebas en Windows. La conexión a SQL Server queda fuera de estas pruebas.

## Persistencia opcional en SQL Server

Todavía queda pendiente probar este modo en una instancia real de SQL Server. Creá una base vacía llamada `NeuroHealthDemo` y ejecutá [Datos/esquema.sql](Datos/esquema.sql) dentro de ella. El esquema no migra los archivos de texto de la versión original. Usá una base separada.

Si usás SQL Express en tu equipo con autenticación de Windows, podés probar esta configuración desde PowerShell.

```powershell
$env:NEUROHEALTH_SQL = 'Server=localhost\SQLEXPRESS;Database=NeuroHealthDemo;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=5'
dotnet run --project NeuroHealthDesktop.csproj
Remove-Item Env:NEUROHEALTH_SQL
```

El ejemplo acepta el certificado de desarrollo local. No incluyas contraseñas en el repositorio. El modo SQL empieza vacío. Para probarlo, registrá dos casos ficticios, evaluá el segundo, agregá una nota con dos líneas, cerrá la aplicación y volvé a abrirla con la misma configuración. Verificá que se conservaron los DNI, el nivel y la nota.

## Límites del proyecto

El modelo admite una sola visita por DNI. Las consultas SQL son síncronas y las listas completas se cargan en memoria. La aplicación no implementa autenticación propia, permisos por rol ni auditoría de accesos.
