# Tutorial Status — BlazorAndEF / Accreditamento Clinico

## Obiettivo
Integrazione Entity Framework Core in Blazor Server .NET 10
seguendo Clean Architecture, SOLID e DRY.

---

## Struttura creata
```
Domain/
  Entities/        ← entity del dominio
  Interfaces/      ← contratti repository (da fare)
Application/
  Services/        ← logica business (da fare)
  DTOs/            ← oggetti trasferimento dati (da fare)
Infrastructure/
  Persistence/     ← DbContext (da fare)
  Repositories/    ← implementazioni repository (da fare)
```

---

## Pacchetti da installare (non ancora eseguito)
```bash
dotnet add BlazorAndEF/BlazorAndEF.csproj package Microsoft.EntityFrameworkCore.Sqlite
dotnet add BlazorAndEF/BlazorAndEF.csproj package Microsoft.EntityFrameworkCore.Design
dotnet tool install --global dotnet-ef
```

---

## Entity — stato

### AuditableEntity.cs ✅
```csharp
public abstract class AuditableEntity
{
    public DateTime CreatoIl { get; set; }
    public int CreatoDaId { get; set; }
    public DateTime? ModificatoIl { get; set; }
    public int? ModificatoDaId { get; set; }
    public DateTime? EliminatoIl { get; set; }
    public int? EliminatoDaId { get; set; }
}
```

### Sezione.cs ✅
```csharp
public class Sezione : AuditableEntity
{
    public int SezioneId { get; set; }
    public Guid SezioneGuid { get; set; }
    public string Codice { get; set; } = string.Empty;
    public string Titolo { get; set; } = string.Empty;
    public int? SezioneParenteId { get; set; }
    public Sezione? SezioneParente { get; set; }
    public List<Sezione> SottoSezioni { get; set; } = [];
}
```

### Attivita.cs ⚠️ in corso di correzione
```csharp
public class Attivita : AuditableEntity
{
    public int AttivitaId { get; set; }
    public string Descrizione { get; set; } = string.Empty;
    public DateTime Data { get; set; }
    public int? PrioritaId { get; set; }
    public Priorita? Priorita { get; set; }
    public int RequisitoId { get; set; }
    public Requisito Requisito { get; set; } = null!;
}
```

### Requisito.cs ❌ da correggere
- Aggiungere navigation property `Sezione`
- `DataScadenza` da `DateTime` a `DateOnly`
- `Annotazioni` aggiungere `= string.Empty`
- `List<Attivita>` aggiungere `= []`
- Decidere se `Priorita` è facoltativa o obbligatoria
- Valutare `Autovalutazione` e `Verifica` come enum
- Valutare `Owners` e `Documenti` come collection

### Priorita.cs ❌ aggiungere `= string.Empty` su Nome
### Ruolo.cs ❌ aggiungere `= string.Empty` su Nome
### RisorsaUmana.cs ❌ navigation property Ruolo + string.Empty
### Documento.cs ❌ non ancora revisionata

---

## Decisioni di design

| Argomento | Scelta |
|---|---|
| Database | SQLite (dev), intercambiabile |
| Date di sistema (audit) | `DateTime` UTC |
| Date di dominio (scadenze) | `DateOnly` |
| Soft delete | `EliminatoIl == null` → attivo |
| FK obbligatoria | `int` + `= null!` |
| FK facoltativa | `int?` + `?` |
| Presentazione date | salva UTC, mostra ora italiana |

---

## Prossimi passi

- [ ] Correggere entity rimanenti (Requisito, Priorita, Ruolo, RisorsaUmana, Documento)
- [ ] Creare interfacce in `Domain/Interfaces/`
- [ ] **Passo 3** — `AppDbContext` in `Infrastructure/Persistence/`
- [ ] **Passo 4** — Repository in `Infrastructure/Repositories/`
- [ ] **Passo 5** — Services in `Application/Services/`
- [ ] **Passo 6** — Registrazione DI in `Program.cs`
- [ ] **Passo 7** — Prima Migration e creazione database
- [ ] **Passo 8** — Usare tutto in un componente Blazor
