namespace BlazorAndEF.Domain.Entities;



public class Sezione: AuditableEntity
{
    public int SezioneId { get; set; }
    public Guid SezioneGuid { get; set; }
    public string Codice { get; set; } = string.Empty;
    public string Titolo { get; set; } = string.Empty;
    public int? SezioneParenteId { get; set; } // indica che è una sottosezione di...
    public Sezione? SezioneParente { get; set; }
    public List<Sezione> SottoSezioni { get; set; } = [];
}

