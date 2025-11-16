// Salario.cs
using System;

namespace AppTeste.Models // Garanta que este namespace esteja correto (AppTeste.Models)
{
    public class Salario
    {
        // Propriedades usadas para o cálculo
        public decimal ValorHora { get; set; }
        public decimal HorasTrabalhadas { get; set; }

        // Método chamado pelo ViewModel (CalcularSalario)
        public decimal CalcularSalario()
        {
            // Calcular salário bruto
            decimal salarioBruto = ValorHora * HorasTrabalhadas * 4.5m * (1 + 1 / 6);
            decimal salarioINSS = salarioBruto - CalcularINSS(salarioBruto);
            decimal salarioLiquido = salarioINSS - CalcularIRRF(salarioINSS);

            return salarioLiquido;

        }

        private decimal CalcularINSS(decimal salarioBruto)
        {
            decimal INSS;
            if (salarioBruto <= 1100.00m)
                INSS = salarioBruto * 0.075m;
            else if (salarioBruto <= 2203.48m)
                INSS = salarioBruto * 0.09m - 16.50m;
            else if (salarioBruto <= 3305.22m)
                INSS = salarioBruto * 0.12m - 82.60m;
            else if (salarioBruto <= 6433.57m)
                INSS = salarioBruto * 0.14m - 148.71m;
            else
                INSS = 751.97m;

            return INSS;
        }
        private decimal CalcularIRRF(decimal salarioINSS)
        {
            decimal IRRF;
            if (salarioINSS <= 2259.2m)
                IRRF = 0;
            else if (salarioINSS <= 2826.65m)
                IRRF = salarioINSS * 0.075m - 169.44m;
            else if (salarioINSS <= 3751.06m)
                IRRF = salarioINSS * 0.15m - 381.44m;
            else if (salarioINSS <= 4664.68m)
                IRRF = salarioINSS * 0.225m - 6620.77m;
            else
                IRRF = salarioINSS * 0.275m - 896m; 

            return IRRF;
        }

    }
}