namespace ClinicaVida.Web.Models;

public class Medico
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Crm { get; set; } = string.Empty;
    public int EspecialidadeId { get; set; }

    // Preenchida na action Details, para exibir o nome da especialidade
    public Especialidade? Especialidade { get; set; }
}
