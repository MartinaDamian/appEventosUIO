using System.Text.RegularExpressions;
using QuitoVibesMvc.Services.Interfaces;

namespace QuitoVibesMvc.Services
{
    /// <summary>
    /// Servicio de validación estricta de RUC ecuatoriano (Personas Naturales, Sociedades Privadas e Instituciones Públicas).
    /// </summary>
    public class RucValidationService : IRucValidationService
    {
        public bool ValidarRuc(string ruc, out string mensajeError)
        {
            mensajeError = string.Empty;

            if (string.IsNullOrWhiteSpace(ruc))
            {
                mensajeError = "El RUC es obligatorio.";
                return false;
            }

            ruc = ruc.Trim();

            if (ruc.Length != 13 || !Regex.IsMatch(ruc, @"^\d{13}$"))
            {
                mensajeError = "El RUC ecuatoriano debe constar exactamente de 13 dígitos numéricos.";
                return false;
            }

            // Validar código de provincia (primeros dos dígitos: 01 a 24 o 30)
            int provincia = int.Parse(ruc.Substring(0, 2));
            if ((provincia < 1 || provincia > 24) && provincia != 30)
            {
                mensajeError = "Los dos primeros dígitos deben corresponder a una provincia válida del Ecuador (01-24).";
                return false;
            }

            int tercerDigito = int.Parse(ruc.Substring(2, 1));

            // Caso 1: Persona Natural (tercer dígito entre 0 y 5)
            if (tercerDigito >= 0 && tercerDigito <= 5)
            {
                if (!ruc.EndsWith("001"))
                {
                    mensajeError = "El RUC de persona natural debe finalizar en el establecimiento '001'.";
                    return false;
                }

                if (!ValidarModulo10(ruc.Substring(0, 10)))
                {
                    mensajeError = "El RUC de persona natural no supera el dígito verificador módulo 10.";
                    return false;
                }

                return true;
            }
            // Caso 2: Sociedad Pública (tercer dígito = 6)
            else if (tercerDigito == 6)
            {
                if (!ruc.EndsWith("0001"))
                {
                    mensajeError = "El RUC de entidad pública debe finalizar en '0001'.";
                    return false;
                }

                if (!ValidarModulo11Publica(ruc.Substring(0, 9)))
                {
                    mensajeError = "El RUC de institución pública no supera el algoritmo verificador oficial.";
                    return false;
                }

                return true;
            }
            // Caso 3: Sociedad Privada o Extranjeros (tercer dígito = 9)
            else if (tercerDigito == 9)
            {
                if (!ruc.EndsWith("001"))
                {
                    mensajeError = "El RUC de sociedad privada debe finalizar en el establecimiento '001'.";
                    return false;
                }

                if (!ValidarModulo11Privada(ruc.Substring(0, 10)))
                {
                    mensajeError = "El RUC de sociedad privada no supera el dígito verificador módulo 11.";
                    return false;
                }

                return true;
            }

            mensajeError = "El tercer dígito del RUC es inválido.";
            return false;
        }

        private static bool ValidarModulo10(string cedulaDiezDigitos)
        {
            int[] coeficientes = { 2, 1, 2, 1, 2, 1, 2, 1, 2 };
            int digitoVerificador = int.Parse(cedulaDiezDigitos[9].ToString());
            int suma = 0;

            for (int i = 0; i < 9; i++)
            {
                int val = int.Parse(cedulaDiezDigitos[i].ToString()) * coeficientes[i];
                if (val >= 10) val -= 9;
                suma += val;
            }

            int residuo = suma % 10;
            int resultado = (residuo == 0) ? 0 : 10 - residuo;

            return resultado == digitoVerificador;
        }

        private static bool ValidarModulo11Privada(string diezDigitos)
        {
            int[] coeficientes = { 4, 3, 2, 7, 6, 5, 4, 3, 2 };
            int digitoVerificador = int.Parse(diezDigitos[9].ToString());
            int suma = 0;

            for (int i = 0; i < 9; i++)
            {
                suma += int.Parse(diezDigitos[i].ToString()) * coeficientes[i];
            }

            int residuo = suma % 11;
            int resultado = (residuo == 0) ? 0 : 11 - residuo;

            return resultado == digitoVerificador;
        }

        private static bool ValidarModulo11Publica(string nueveDigitos)
        {
            int[] coeficientes = { 3, 2, 7, 6, 5, 4, 3, 2 };
            int digitoVerificador = int.Parse(nueveDigitos[8].ToString());
            int suma = 0;

            for (int i = 0; i < 8; i++)
            {
                suma += int.Parse(nueveDigitos[i].ToString()) * coeficientes[i];
            }

            int residuo = suma % 11;
            int resultado = (residuo == 0) ? 0 : 11 - residuo;

            return resultado == digitoVerificador;
        }
    }
}
