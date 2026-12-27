# Control de cuotas en mora

La función usa el calendario de `TimeTrigger` en el proceso aislado de Azure Functions. Solo marca cuotas vencidas, impagadas y todavía sin marca de atraso. La comparación se hace en UTC. Una segunda ejecución en el mismo instante no vuelve a modificar esas cuotas.

La [prueba de integración](../tests/ArtemisBanking.Tests/BankingTests.cs) invoca `MarkOverdueAsync` con un reloj controlado sobre SQL Server LocalDB. Para ejecutar el host local se necesita Azure Functions Core Tools, almacenamiento de desarrollo y la conexión de prueba. Consulta la [guía de ejecución](../README.md).
