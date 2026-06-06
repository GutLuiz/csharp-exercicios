using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicios.Somas_de_dois
{
    /*
        Dado um array de inteiros nums e um inteiro target, retorne os índices dos dois números de forma que a soma deles seja igual a target.
        Você pode assumir que cada entrada terá exatamente uma solução e que não poderá usar o mesmo elemento duas vezes.
        Você pode retornar a resposta em qualquer ordem.

        Exemplo 1:
        Entrada: nums = [2,7,11,15], alvo = 9
         Saída: [0,1]
         Explicação: Como nums[0] + nums[1] == 9, retornamos [0, 1].

        Exemplo 2:
        Entrada: nums = [3,2,4], alvo = 6
         Saída: [1,2]
        Exemplo 3:

        Entrada: nums = [3,3], alvo = 6
         Saída: [0,1]
 
        Restrições:
        2 <= nums.length <= 104
        -109 <= nums[i] <= 109
        -109 <= target <= 109
        Só existe uma resposta válida.
     */
    public class Solution
    {
        public int[] TwoSum(int[] nums, int target)
        {
            for (int i = 0; i < nums.Length; i++)
            {
                for (int j = i + 1; j < nums.Length; j++)
                {
                    if (nums[i] + nums[j] == target)
                    {
                        return new int[] { i, j };
                    }
                }
            }
            return null;
        }
    }
}
