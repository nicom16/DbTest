using DbTest.Infrastructure.EfCore.DbClasses;
using Mapster;

namespace DbTest.Infrastructure.Mapster.Configurations;

public class DocumentoDbConfiguration : IRegister
{
    public static TypeAdapterConfig NoChildern;
    
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<DocumentoDb, DocumentoDto>();
        
        NoChildern = config.Fork(f =>
        {
            f.ForType<DocumentoDb, DocumentoDto>().Ignore(d => d.Revisioni);
        });
    }
}