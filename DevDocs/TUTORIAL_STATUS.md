# Tutorial Status — BlazorAndEF / Accreditamento Clinico

## Obiettivo
Integrazione Entity Framework Core in Blazor Server .NET 10
seguendo Clean Architecture, SOLID e DRY.

---

## Struttura creata
```
Domain/
  Entities/        ✅ completato (rinominate in inglese)
  Interfaces/      ✅ completato (IRepository<T>, IRequirementRepository, ISectionRepository)
Application/
  Services/        ← da fare
  DTOs/            ← da fare
Infrastructure/
  Persistence/     ✅ completato (AppDbContext, Migration InitialCreate, DB creato)
  Repositories/    ✅ completato (Repository<T>, RequirementRepository, SectionRepository)
```

---

## Pacchetti installati ✅
```bash
dotnet add BlazorAndEF/BlazorAndEF.csproj package Microsoft.EntityFrameworkCore.Sqlite
dotnet add BlazorAndEF/BlazorAndEF.csproj package Microsoft.EntityFrameworkCore.Design
dotnet tool install --global dotnet-ef
```

---

## Entity — stato ✅ TUTTE COMPLETE

### AuditableEntity.cs ✅
Classe base astratta con campi audit: CreatoIl, CreatoDaId, ModificatoIl, ModificatoDaId, EliminatoIl, EliminatoDaId.

### Sezione.cs ✅
Gerarchia auto-referenziale: SezioneParenteId (nullable) + SottoSezioni.

### Requisito.cs ✅
- Codice (string)
- Testo (string) — testo completo del requisito
- Autovalutazione (int?) — null=non valutato, 0=NO, 1=SI
- Verifica (int?) — stessa logica
- DataScadenza (DateOnly)
- Annotazioni (string)
- PrioritaId (int?) — facoltativa
- RequisitoStatoId (int?) — facoltativo
- List<Documento> Documenti — uno-a-molti (FK su Documento)
- List<Attivita> Attivita
- List<RisorsaUmana> RisorseUmane — molti-a-molti (owners del requisito)

### Attivita.cs ✅
Collegata a Requisito (obbligatorio) e Priorita (facoltativa).

### Priorita.cs ✅
PrioritaId, Livello (int), Nome (string).

### RequisitoStato.cs ✅
Lookup table per lo stato del requisito (es. Aperto, Chiuso, In revisione).

### Documento.cs ✅
- ValidoDal / ValidoAl → DateOnly (date di dominio)
- TipoDocumentoId → FK obbligatoria
- RequisitoId → FK obbligatoria (ogni documento appartiene a un requisito)

### TipoDocumento.cs ✅
Lookup table per la tipologia di documento.

### RisorsaUmana.cs ✅
Persona nell'organizzazione. Ha RuoloId (ruolo organizzativo), Email, Attivo (bool).

### Ruolo.cs ✅
Ruolo organizzativo (es. Medico, Infermiere). NON è il ruolo di sistema.

### RuoloSistema.cs ✅
Ruolo di sistema (es. Admin, Editor, ReadOnly). Controlla i permessi nell'applicazione.
Ha campo Descrizione oltre a Nome.

### Login.cs ✅
- Username, Email, HashedPassword, PasswordSalt
- RuoloSistemaId → FK obbligatoria (permessi)
- RisorsaUmanaId → FK obbligatoria (collegato alla persona)
- Estende AuditableEntity

### Azienda.cs ✅
RagioneSociale. Da espandere in futuro (Partita IVA, indirizzo, ecc.).

---

## Decisioni di design

| Argomento | Scelta |
|---|---|
| Database | SQLite (dev), intercambiabile |
| Date di sistema (audit) | `DateTime` UTC |
| Date di dominio (scadenze, validità) | `DateOnly` |
| Soft delete | `EliminatoIl == null` → attivo |
| FK obbligatoria | `int` + `= null!` |
| FK facoltativa | `int?` + `?` |
| Autovalutazione / Verifica | `int?` — null=non valorizzato, 0=NO, 1=SI |
| Owners di un Requisito | `List<RisorsaUmana>` molti-a-molti |
| Documenti di un Requisito | `List<Documento>` uno-a-molti (FK su Documento) |
| Ruolo organizzativo | `Ruolo` in `RisorsaUmana` |
| Ruolo di sistema (permessi) | `RuoloSistema` in `Login` (entity, non enum) |
| Autenticazione | Login custom (no ASP.NET Core Identity per ora) |

---

## Prossimi passi

- [x] Creare `Domain/Interfaces/IRepository.cs` — interfaccia generica CRUD
- [x] Creare interfacce specifiche: `IRequirementRepository`, `ISectionRepository`
- [x] `AppDbContext` in `Infrastructure/Persistence/`
- [x] Repository: `Repository<T>`, `RequirementRepository`, `SectionRepository`
- [x] Registrazione DI in `Program.cs` (DbContext + Scoped repositories)
- [x] Migration `InitialCreate` — DB SQLite `accreditamento.db` creato
- [ ] **PASSO CORRENTE** — Primo componente Blazor che usa `IRequirementRepository`
- [ ] **Futuro** — Services in `Application/Services/`
- [ ] **Futuro** — Autenticazione: hashing password (BCrypt), cookie auth, pagina login
- [ ] **Futuro** — Autenticazione: hashing password (BCrypt), cookie auth, pagina login