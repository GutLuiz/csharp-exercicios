using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicios.Palindromo
{
    /*
        Dado um número inteiro x, retorne truese xfor umpalíndromoe falsede outra forma .

        Exemplo 1:
        Entrada: x = 121
         Saída: verdadeiro
         Explicação: 121 lê-se como 121 da esquerda para a direita e da direita para a esquerda.

        Exemplo 2:
        Entrada: x = -121
         Saída: falso
         Explicação: Da esquerda para a direita, lê-se -121. Da direita para a esquerda, torna-se 121-. Portanto, não é um palíndromo.
        Exemplo 3:

        Entrada: x = 10
         Saída: falso
         Explicação: Lê-se 01 da direita para a esquerda. Portanto, não é um palíndromo.
 
        Restrições:
        -231 <= x <= 231 - 1
         */
    public class Solution
    {
        public bool IsPalindrome(int x)
        {
            string texto = x.ToString();

            string resultado = "";
            for (int i = texto.Length - 1; i >= 0; i--)
            {
                resultado += texto[i];
            }

            if (resultado == texto)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
