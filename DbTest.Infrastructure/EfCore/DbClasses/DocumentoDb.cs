namespace DbTest.Infrastructure.EfCore.DbClasses;

public class DocumentoDb
{
    public Guid Id { get; set; }
    public string Nome { get; set; }
    public string Descrizione { get; set; }
    public int Progressivo { get; set; }
    public IList<RevisioneDb> Revisioni { get; set; }
}

public class RevisioneDb
{
    public Guid Id { get; set; }
    public Guid DocumentoId { get; set; }
    public string Motivazione { get; set; }
    public string Denominazione { get; set; }
}

public class DocumentoDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; }
    public List<RevisioneDto> Revisioni { get; set; }
}

public class RevisioneDto
{
    public Guid Id { get; private set; }
    public Guid DocumentoId { get; private set; }
    public string Motivazione { get; private set; }
}
