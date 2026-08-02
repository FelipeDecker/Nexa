# Instruções para o GitHub Copilot - Projeto Nexa

## Convenções de código C#

- **Namespaces**: sempre utilizar namespace com chaves (block-scoped namespace), nunca file-scoped namespace (`namespace X;`).

  Correto:
  ```csharp
  namespace Nexa.Catalog.Api.Entities
  {
	  public class Show
	  {
	  }
  }
  ```

  Incorreto:
  ```csharp
  namespace Nexa.Catalog.Api.Entities;

  public class Show
  {
  }
  ```
