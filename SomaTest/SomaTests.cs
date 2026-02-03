namespace SomaTest
{
    public class SomaTests
    {
        [Fact(DisplayName ="Dados numeros válidos, quando ha soma, retorna resultado")]
        // GWT: Given When Then
        // Dado um cenário específico, quando uma ação é realizada, então um resultado esperado deve ocorrer.
        public void DadosNumerosValidos_QuandoSoma_RetornaResultado()
        {
            //Arrange - Preparação do cenário
            int primeiroNumero = 5;
            int segundoNumero = 10;
            int resultadoEsperado = 15;

            //Act - Ação que será testada
            int resultadoatual = Soma.Soma.Calculo(primeiroNumero, segundoNumero);

            //Assert - Verificação do resultado
            Assert.Equal(resultadoEsperado, resultadoatual);
        }
    }
}
