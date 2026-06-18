using Calculadora_IMC_WEB.Services;

namespace CalculadoraIMC;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void CalcularImc_QuandoDadosForemZeroOuInvalidos_RetornaMensagemDeErro()
    {
        // Arrange
        var servico = new ImcCalculatorService();
        double peso = 0, altura = 0;

        // Act
        var resultado = servico.CalcularImc(peso, altura);

        // Assert
        Assert.AreEqual("Insira valores possíveis de realizar o cálculo de IMC", resultado.Classificacao);
    }

    [TestMethod]
    public void CalcularImc_QuandoValoresForemAbsurdos_RetornaMensagemDeLimiteExcedido()
    {
        // Arrange
        var servico = new ImcCalculatorService();
        double altura = 3.00, peso = 999;
        
        // Act
        var resultado = servico.CalcularImc(peso, altura);

        // Assert
        Assert.AreEqual("Insira valores dentro dos limites reais", resultado.Classificacao);
    }
    
    [TestMethod]
    public void CalcularImc_QuandoValoresForemNegativos_RetornaMensagemDeErro()
    {
        // Arrange
        var servico = new ImcCalculatorService();
        double altura = 0, peso = -70;

        // Act
        var resultado = servico.CalcularImc(peso, altura);

        // Assert
        Assert.AreEqual("Insira valores possíveis de realizar o cálculo de IMC", resultado.Classificacao);
    }

    [TestMethod]
    public void CalcularImc_QuandoDadosSaoValidos_RetornaClassificacaoObesidadeGrauIII()
    {
        // Arrange
        var servico = new ImcCalculatorService();
        double altura = 1.40, peso = 250;

        // Act
        var resultado = servico.CalcularImc(peso, altura);

        // Assert
        Assert.AreEqual("Obesidade Grau III", resultado.Classificacao);
    }
}
