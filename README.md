# Mi barbería (app de escritorio)

App para Windows hecha con ASP.NET Core MVC. Se abre en su propia ventana, sin internet y sin instalar nada.

## Crear el .exe

Desde la carpeta `BarberiaMVC`:

```
dotnet publish -c Release -o ../publish
```

El resultado es un solo archivo: `publish/MiBarberia.exe`.

## Llevarlo a la laptop

1. Copia `MiBarberia.exe` a una memoria USB.
2. Pásalo al Escritorio de la laptop y ábrelo con doble clic.

La primera vez empieza vacío.

## Activar en cada laptop

La primera vez, la app muestra un código de esa laptop (por ejemplo `SYSCL-CDGTX`) y pide una clave. Se pide una sola vez.

1. Abre `GeneradorClaves.exe` (en la carpeta `GeneradorClaves\Generador`, fuera de este repositorio).
2. Escribe el código y presiona Enter. La clave queda copiada.
3. Pégala en la laptop, o mándala por WhatsApp para que la peguen.

Si el `.exe` se copia a otra laptop, allí sale otro código y la clave vieja no sirve.
Al programar (Debug) no se pide; el `.exe` publicado siempre la pide.

## Llevar una versión nueva

1. Guarda una copia de seguridad desde **Resumen > Guardar copia**.
2. Cierra la app y cambia el `.exe` viejo por el nuevo.

Las ventas y las fotos no se pierden, porque no están dentro del `.exe`.

## Dónde están los datos

En `%LOCALAPPDATA%\MiBarberia` (se puede pegar en la barra del Explorador de archivos).
Al programar se usa `MiBarberiaPruebas`, para no mezclarlos.

## Restaurar una copia de seguridad

1. Cierra la app.
2. Abre `%LOCALAPPDATA%\MiBarberia` y borra `barberia.db`, `barberia.db-wal`, `barberia.db-shm` (los que existan) y la carpeta `fotos`.
3. Extrae ahí lo que trae el `.zip`.

## Cambiar los modelos

```
dotnet ef migrations add NombreDelCambio
```

No hace falta `database update`: la app actualiza la base al abrir y antes guarda una copia.
