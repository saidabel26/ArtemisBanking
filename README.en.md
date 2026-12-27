# ArtemisBanking

[Español](README.md) | **English**

ArtemisBanking is an online banking simulator. You can trace a transaction from a web form or an API request to the account balance, ledger entries and loan installments stored in SQL Server.

I developed the original coursework at Instituto Tecnológico de Las Américas (ITLA) with assistance from GitHub Copilot. This revision preserves the original use cases, upgrades .NET 9 to .NET 10 and adds integration tests for the fixes. The application is intended for local use with synthetic data.

## What to try

| Role | Workflow |
| --- | --- |
| Administrator | Manage users and products, inspect dashboard metrics, issue loans and change rates and limits. |
| Customer | Review account activity, repayment schedules and card charges. Manage beneficiaries, transfer funds, pay loans and cards, and request cash advances. |
| Teller | Record deposits, withdrawals, third-party transfers, loan payments and card payments. |
| Merchant | Simulate charges through Hermes Pay and retrieve the merchant's transactions through the API. |

### Checking a loan payment

Suppose a customer owes 100 and sends 150 from an account with sufficient funds. The ledger should show a debit of 150 and a credit of 50. The balance falls by 100 and the loan is paid off. The [`PaymentMatchesLedger` test](tests/ArtemisBanking.Tests/BankingTests.cs) reconciles these entries with the amounts applied to the installments.

The same suite simulates concurrent writes and email failures. If another operation changes the balance, the conflicting write must fail without leaving partial entries. If an email fails after the transfer is committed, the transfer remains recorded.

## Solution structure

- [Domain](ArtemisBanking.Core.Domain) and [Application](ArtemisBanking.Core.Application) contain entities, rules, contracts, commands and queries. MediatR dispatches requests and AutoMapper maps response models.
- [Persistence](ArtemisBanking.Infrastructure.Persistence) and [Identity](ArtemisBanking.Infrastructure.Identity) use separate EF Core contexts and migrations. [Shared](ArtemisBanking.Infrastructure.Shared) handles email.
- [MVC](ArtemisBanking) uses Razor views and cookies. The [Web API](ArtemisBankingAPI) uses JWT and exposes Swagger in development. Both processes share a Data Protection application name for local account activation.
- A [scheduled function](ControlOfTheDelayIndicator) flags overdue installments that remain unpaid.

## Run locally

These instructions use Windows, PowerShell 7.1 or later, the .NET 10 SDK, SQL Server Express LocalDB and Node.js with npm. Run the commands from the repository root. Use a dedicated instance and a new database. The HTTP examples are restricted to `localhost`.

### 1. Build and run the tests

```powershell
sqllocaldb create ArtemisDemo -s
$env:ARTEMIS_TEST_INSTANCE = 'ArtemisDemo'
dotnet restore ArtemisBanking.sln
npm --prefix ArtemisBanking ci --ignore-scripts
npm --prefix ArtemisBanking run assets
dotnet build ArtemisBanking.sln --no-restore
dotnet test --project tests/ArtemisBanking.Tests --no-build
```

If the demo instance already exists, replace the first command with `sqllocaldb start ArtemisDemo`. The `assets` script generates local Bootstrap, jQuery and validation files from the npm lockfile. Each test creates and drops its own database on the selected instance. The test runner is Microsoft.Testing.Platform.

### 2. Start the web app and activate users

Choose a disposable demo password with at least eight characters, uppercase and lowercase letters, a digit and a symbol.

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:ConnectionStrings__DefaultConnection = 'Server=(localdb)\ArtemisDemo;Database=ArtemisDemo;Trusted_Connection=True;TrustServerCertificate=True'
$env:ARTEMIS_MAIL_DIR = Join-Path $env:TEMP 'ArtemisDemo-Mail'
$env:ARTEMIS_WEB_URL = 'http://localhost:5180'
$env:Demo__Initialize = 'true'
$env:ARTEMIS_SEED_PASSWORD = Read-Host 'Demo password' -MaskInput
dotnet run --project ArtemisBanking --no-launch-profile --no-build -- --urls http://localhost:5180
```

In development, `Demo__Initialize` applies migrations for both contexts and creates four inactive users, `admin`, `client`, `teller` and `commerce`. Open the `.eml` files in `$env:TEMP\ArtemisDemo-Mail` with a mail reader and follow the activation links. The pickup directory keeps email local. These messages contain private tokens.

1. Sign in as `admin` on the [website](http://localhost:5180/Account/Login). Demo users start without banking products.
2. Create a fictional customer with an opening balance and assign a second savings account. Activate the customer through the local email.
3. Sign in as the new customer, transfer funds between the two accounts and check the debit and credit in each account's details.
4. For subsequent runs against the same database, use `$env:Demo__Initialize = 'false'`. Initialization leaves existing passwords unchanged.

### 3. Start the API

Keep the website running. Open a second terminal under the same Windows account and run the following from the repository root.

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:ConnectionStrings__DefaultConnection = 'Server=(localdb)\ArtemisDemo;Database=ArtemisDemo;Trusted_Connection=True;TrustServerCertificate=True'
$env:ARTEMIS_MAIL_DIR = Join-Path $env:TEMP 'ArtemisDemo-Mail'
$env:ARTEMIS_WEB_URL = 'http://localhost:5180'
$env:Demo__Initialize = 'false'
$env:JwtSettings__SecretKey = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
dotnet run --project ArtemisBankingAPI --no-launch-profile --no-build -- --urls http://localhost:5181
```

In [Swagger](http://localhost:5181/swagger), call `POST /account/login` with the activated administrator's `userName` and `password`. Use the `jwt` response field in the `Authorization: Bearer <jwt>` header. Generating a new key invalidates previous tokens.

- Administrative routes include `/api/users`, `/api/savings-account`, `/api/loan`, `/api/credit-card` and `/api/commerce`.
- To try Hermes Pay, create a merchant and link a user through `POST /api/users/commerce/{commerceId}`. The initial `commerce` account has no linked merchant.
- For `POST /pay/process-payment/{commerceId}` and `GET /pay/get-transactions/{commerceId}`, a merchant operates under its authenticated identity. Administrators select the merchant through the route identifier.

### 4. Optional overdue installment check

To run the local host, install Azure Functions Core Tools v4 and start Azurite. In another terminal, set `ConnectionStrings__DefaultConnection` as in step 2 and run this daily schedule example from the repository root.

```powershell
$env:FUNCTIONS_WORKER_RUNTIME = 'dotnet-isolated'
$env:AzureWebJobsStorage = 'UseDevelopmentStorage=true'
$env:TimeTrigger = '0 0 0 * * *'
Set-Location ControlOfTheDelayIndicator
func start
```

The function compares due dates in UTC. Tests call `MarkOverdueAsync` with controlled dates and verify that repeated runs leave previously flagged and paid installments unchanged.

## Scope and limitations

- Use fictional data. Keep personal information, real cards and real credentials out of the simulator. Keep messages, keys and databases out of source control.
- Web confirmation replay protection uses process memory. It does not guarantee idempotency across instances or restarts.
- The included tests cover business rules and SQL Server persistence. Visual checks and HTTP walkthroughs were performed separately. They do not require an Azure deployment.
- Review the license terms of the referenced AutoMapper and MediatR versions before using them beyond this demo.
