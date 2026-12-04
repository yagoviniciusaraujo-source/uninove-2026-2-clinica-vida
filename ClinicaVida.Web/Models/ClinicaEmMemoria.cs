namespace ClinicaVida.Web.Models;

public static class ClinicaEmMemoria
{
    public static List<Especialidade> Especialidades { get; } = new()
    {
        new Especialidade { Id = 1, Nome = "Cardiologia", Descricao = "Coração e vasos" },
        new Especialidade { Id = 2, Nome = "Pediatria", Descricao = "Saúde de bebês, crianças e adolescentes" },
        new Especialidade { Id = 3, Nome = "Dermatologia", Descricao = "Pele, cabelos e unhas" },
        new Especialidade { Id = 4, Nome = "Ortopedia", Descricao = "Ossos, músculos e articulações" },
    };

    public static List<Medico> Medicos { get; } = new()
    {
        new Medico { Id = 1, Nome = "Dra. Marta Lisboa", Crm = "55307", EspecialidadeId = 1 },
        new Medico { Id = 2, Nome = "Dr. Ricardo Alves", Crm = "61842", EspecialidadeId = 1 },
        new Medico { Id = 3, Nome = "Dra. Ana Souza", Crm = "48215", EspecialidadeId = 2 },
        new Medico { Id = 4, Nome = "Dr. Bruno Costa", Crm = "73590", EspecialidadeId = 2 },
        new Medico { Id = 5, Nome = "Dra. Carla Mendes", Crm = "52964", EspecialidadeId = 3 },
        new Medico { Id = 6, Nome = "Dr. Paulo Ribeiro", Crm = "69071", EspecialidadeId = 4 },
    };
}
