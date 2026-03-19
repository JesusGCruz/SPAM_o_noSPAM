using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SPAMnoSPAM
{
    internal class FormulaBayes
    {
        private static List<string> spams = new List<string> {
            // Finanzas
            "gratis",
            "gana dinero",
            "ingresos rapidos",
            "oferta limitada",
            "dinero extra",
            "sin inversion",
            "credito facil",
            "prestamo inmediato",
            // Urgencias
            "urgente",
            "actua ahora",
            "ultimo aviso",
            "tiempo limitado",
            "no pierdas esta oportunidad",
            // Promosiones
            "100% gratis",
            "premio",
            "has ganado",
            "felicidades",
            "oferta exclusiva",
            "descuento increible",
            // Sospechosas
            "haz clic aqui",
            "verifica tu cuenta",
            "confirmacion requerida",
            "acceso inmediato",
            "seguridad comprometida",
            // Productos
            "viagra",
            "farmacia online",
            "perder peso rapido",
            "suplemento milagro",
            // Contenido adulto
            "xxx",
            "adulto",
            "citas calientes",
            "contenido exclusivo"
        };
        public static string check(String message)
        {
            //System.Diagnostics.Debug.WriteLine(message);
            string[] palabras = message.Trim().ToLower().Split(" ");
            bool test = false;
            foreach (string palabra in palabras)
            {
                if (spams.Contains(palabra))
                    test = true;
            }
            return test.ToString();
        }
    }
}
