using ContainRs.Domain.Models;

namespace ContainRS.Testes;

public class EmailCtor
{
    [Fact]
    public void Deve_Lancar_ArgumentException_Quando_Valor_Invalido()
    {
        //Arrange
        string emailInvalido = " valor qualquer";

        //Act & Assert
        Assert.Throws<ArgumentException>(() => new Email(emailInvalido));
    }
}
