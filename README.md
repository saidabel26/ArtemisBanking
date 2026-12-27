# ArtemisBanking

**Español** | [English](README.en.md)

ArtemisBanking es un simulador de banca en línea. Permite seguir el recorrido de una operación desde el formulario o la API hasta el saldo, los movimientos y las cuotas que se guardan en SQL Server.

Desarrollé la versión académica en el Instituto Tecnológico de Las Américas (ITLA) con apoyo de GitHub Copilot. Esta revisión conserva los casos de uso originales, migra de .NET 9 a .NET 10 y añade pruebas de integración para comprobar las correcciones. La aplicación está pensada para trabajar en local con datos ficticios.

## Qué se puede probar

| Perfil | Recorrido |
| --- | --- |
| Administrador | Gestionar usuarios y productos, consultar indicadores, asignar préstamos y modificar tasas y límites. |
| Cliente | Consultar movimientos, amortización y consumos. Gestionar beneficiarios, transferir fondos, pagar cuotas y tarjetas y solicitar avances. |
| Cajero | Registrar depósitos, retiros, transferencias a terceros y pagos de préstamos o tarjetas. |
| Comercio | Procesar cobros simulados mediante Hermes Pay y consultar sus transacciones por API. |

### Cómo comprobar un pago

Supongamos que quedan 100 de deuda y el cliente envía 150 desde una cuenta con saldo suficiente. El historial debe mostrar un débito de 150 y un crédito de 50. El saldo disminuye en 100 y el préstamo queda saldado. La [prueba `PaymentMatchesLedger`](tests/ArtemisBanking.Tests/BankingTests.cs) contrasta los movimientos con los importes aplicados a las cuotas.

La misma suite simula escrituras simultáneas y fallos de correo. Si otra operación modificó el saldo, el guardado en conflicto debe fallar sin dejar movimientos parciales. Si un aviso falla después de guardar la transferencia, la operación sigue registrada.

## Estructura de la solución

- [Dominio](ArtemisBanking.Core.Domain) y [aplicación](ArtemisBanking.Core.Application) contienen entidades, reglas, contratos, comandos y consultas. MediatR canaliza los casos de uso y AutoMapper transforma los modelos de respuesta.
- [Persistencia](ArtemisBanking.Infrastructure.Persistence) e [Identity](ArtemisBanking.Infrastructure.Identity) usan dos contextos de EF Core con migraciones independientes. [Shared](ArtemisBanking.Infrastructure.Shared) se ocupa del correo.
- [MVC](ArtemisBanking) usa vistas Razor y cookies. La [Web API](ArtemisBankingAPI) usa JWT y expone Swagger en desarrollo. Ambos procesos comparten la identidad de aplicación de Data Protection para la activación local.
- La [función programada](ControlOfTheDelayIndicator) marca las cuotas vencidas que siguen impagadas.

## Ejecución local

La guía usa Windows, PowerShell 7.1 o posterior, el SDK de .NET 10, SQL Server Express LocalDB y Node.js con npm. Ejecuta los bloques desde la raíz del repositorio. Usa una instancia dedicada y una base nueva. Los ejemplos HTTP están limitados a `localhost`.

### 1. Compilar y ejecutar las pruebas

```powershell
sqllocaldb create ArtemisDemo -s
$env:ARTEMIS_TEST_INSTANCE = 'ArtemisDemo'
dotnet restore ArtemisBanking.sln
npm --prefix ArtemisBanking ci --ignore-scripts
npm --prefix ArtemisBanking run assets
dotnet build ArtemisBanking.sln --no-restore
dotnet test --project tests/ArtemisBanking.Tests --no-build
```

Si ya creaste la instancia para esta demo, sustituye la primera línea por `sqllocaldb start ArtemisDemo`. El script `assets` genera los archivos locales de Bootstrap, jQuery y validación a partir del archivo de bloqueo de npm. Cada prueba crea y elimina su propia base en la instancia indicada. El ejecutor es Microsoft.Testing.Platform.

### 2. Iniciar la web y activar usuarios

Elige una contraseña ficticia para la demo con ocho caracteres como mínimo, mayúsculas, minúsculas, un número y un símbolo.

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:ConnectionStrings__DefaultConnection = 'Server=(localdb)\ArtemisDemo;Database=ArtemisDemo;Trusted_Connection=True;TrustServerCertificate=True'
$env:ARTEMIS_MAIL_DIR = Join-Path $env:TEMP 'ArtemisDemo-Mail'
$env:ARTEMIS_WEB_URL = 'http://localhost:5180'
$env:Demo__Initialize = 'true'
$env:ARTEMIS_SEED_PASSWORD = Read-Host 'Demo password' -MaskInput
dotnet run --project ArtemisBanking --no-launch-profile --no-build -- --urls http://localhost:5180
```

En desarrollo, `Demo__Initialize` aplica las migraciones de ambos contextos y crea los usuarios `admin`, `client`, `teller` y `commerce`. Empiezan inactivos. Abre los archivos `.eml` de `$env:TEMP\ArtemisDemo-Mail` con un lector de correo y sigue los enlaces de activación. El directorio de recogida evita el envío externo. Los mensajes contienen tokens privados.

1. Entra como `admin` en [la web](http://localhost:5180/Account/Login). Los usuarios de demostración empiezan sin productos.
2. Crea un cliente ficticio con un saldo inicial y asígnale otra cuenta de ahorro. Actívalo mediante el mensaje local.
3. Inicia sesión como ese cliente, transfiere un importe entre sus cuentas y comprueba el débito y el crédito en los detalles de ambas.
4. Para los siguientes arranques con la misma base, usa `$env:Demo__Initialize = 'false'`. La inicialización no cambia las contraseñas de usuarios existentes.

### 3. Iniciar la API

Mantén la web en ejecución. Abre otra terminal con el mismo usuario de Windows y ejecuta el bloque desde la raíz.

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:ConnectionStrings__DefaultConnection = 'Server=(localdb)\ArtemisDemo;Database=ArtemisDemo;Trusted_Connection=True;TrustServerCertificate=True'
$env:ARTEMIS_MAIL_DIR = Join-Path $env:TEMP 'ArtemisDemo-Mail'
$env:ARTEMIS_WEB_URL = 'http://localhost:5180'
$env:Demo__Initialize = 'false'
$env:JwtSettings__SecretKey = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
dotnet run --project ArtemisBankingAPI --no-launch-profile --no-build -- --urls http://localhost:5181
```

En [Swagger](http://localhost:5181/swagger), llama a `POST /account/login` con `userName` y `password` del administrador activado. Usa el campo `jwt` en la cabecera `Authorization: Bearer <jwt>`. Al generar otra clave se invalidan los tokens anteriores.

- Administración expone `/api/users`, `/api/savings-account`, `/api/loan`, `/api/credit-card` y `/api/commerce`.
- Para probar Hermes Pay, crea un comercio y vincula un usuario mediante `POST /api/users/commerce/{commerceId}`. La cuenta inicial `commerce` carece de establecimiento asociado.
- En `POST /pay/process-payment/{commerceId}` y `GET /pay/get-transactions/{commerceId}`, un comercio opera con la identidad vinculada a su sesión. El administrador selecciona el establecimiento por el identificador de la ruta.

### 4. Control de mora opcional

Para ejecutar el host local, instala Azure Functions Core Tools v4 e inicia Azurite. En otra terminal, define `ConnectionStrings__DefaultConnection` como en el paso 2 y ejecuta desde la raíz el siguiente ejemplo de programación diaria.

```powershell
$env:FUNCTIONS_WORKER_RUNTIME = 'dotnet-isolated'
$env:AzureWebJobsStorage = 'UseDevelopmentStorage=true'
$env:TimeTrigger = '0 0 0 * * *'
Set-Location ControlOfTheDelayIndicator
func start
```

La lógica compara los vencimientos en UTC. Las pruebas invocan `MarkOverdueAsync` con fechas controladas y comprueban que repetir la ejecución no vuelve a marcar las cuotas ni afecta a las ya pagadas.

## Alcance y límites

- El simulador usa datos ficticios. Evita introducir información personal, tarjetas o credenciales reales. Mantén los mensajes, claves y bases fuera del repositorio.
- La protección frente al reenvío de confirmaciones web usa memoria del proceso. No garantiza idempotencia entre instancias ni después de un reinicio.
- Las pruebas incluidas cubren reglas y persistencia en SQL Server. La revisión visual y los recorridos HTTP se realizaron por separado. No requieren un despliegue en Azure.
- Antes de usar AutoMapper o MediatR fuera de esta demo, revisa las condiciones de licencia de las versiones referenciadas.
