namespace ExpensasPro.Services.Utils;

public static class CodigoPagoGenerator
{
    public static string Generar(
        int codigoContrato,
        int codigoConsorcio,
        int codigoUnidadFuncional)
    {
        string contrato = codigoContrato.ToString("D4");
        string consorcio = codigoConsorcio.ToString("D4");
        string unidadFuncional = codigoUnidadFuncional.ToString("D5");

        string codigoBase = $"{contrato}{consorcio}{unidadFuncional}";

        int digitoVerificador = CalcularDigitoVerificador(codigoBase);

        return $"{codigoBase}{digitoVerificador}";
    }

    private static int CalcularDigitoVerificador(string codigo)
    {
        int suma = 0;
        int multiplicador = 2;

        for (int i = codigo.Length - 1; i >= 0; i--)
        {
            int resultado = (codigo[i] - '0') * multiplicador;

            suma += resultado > 9
                ? resultado - 9
                : resultado;

            multiplicador = multiplicador == 2 ? 1 : 2;
        }

        return (10 - (suma % 10)) % 10;
    }
}
