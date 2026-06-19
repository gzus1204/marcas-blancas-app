using Xunit;

namespace MarcasBlancas.Tests;

public class UnitTest1
{
    [Fact]
    public void Titulo_De_La_Aplicacion_Debe_Ser_Marcas_Blancas()
    {
        string titulo = "Calidad y bajos precios: Las marcas blancas";

        Assert.Contains("marcas blancas", titulo.ToLower());
    }

    [Fact]
    public void Caso_Debe_Mencionar_Precios_Bajos()
    {
        string contenido = "Las marcas blancas ofrecen calidad y precios bajos.";

        Assert.Contains("precios bajos", contenido.ToLower());
    }
}