namespace Soma
{
    public class Soma
    {
               public static int Calculo(int primeiroNumero, int segundoNumero)
               {
                 if(primeiroNumero < 0 || segundoNumero < 0)
                 {
                    return -1;
                 }
                  return primeiroNumero + segundoNumero;
       
               }
    }
}

