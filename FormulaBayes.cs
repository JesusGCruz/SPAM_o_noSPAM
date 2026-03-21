using System;
using System.Collections.Generic;
using System.Linq;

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

        /* Caso 1 - 8 palabras - 40%
         ¡Felicidades! Has ganado la oportunidad de generar dinero extra con nuestro nuevo sistema de ingresos rapidos. Es totalmente sin inversion y 100% gratis. Para comenzar y reclamar tu premio, haz clic aqui.
         */

        /* Caso 2 - 6 palabras - 35%
            Urgente: Hemos detectado que tu seguridad comprometida. Este es tu ultimo aviso para evitar la suspensión definitiva de la plataforma. Verifica tu cuenta para recuperar el acceso inmediato a tu información. Actua ahora.
         */


        private static HashSet<string> palabrasClaveSpam = new HashSet<string>();
        private static bool listaProcesada = false;

        private static void ProcesarLista()
        {
            if (listaProcesada) return;

            foreach (string frase in spams)
            {
                string[] palabras = frase.ToLower().Split([' ', '.', ',', '!', '?']);
                foreach (string p in palabras)
                {
                    palabrasClaveSpam.Add(p);
                }
            }
            listaProcesada = true;
        }

        public static string check(string message)
        {
            ProcesarLista();

            string[] palabrasMensaje = message.Trim().ToLower().Split([' ', '.', ',', '!', '¡', '?', '¿']);
            foreach(string p in palabrasMensaje)
                System.Diagnostics.Debug.WriteLine(p);

            double probabilidadSpamTotal = 0;
            int palabrasEvaluadas = 0;

            foreach (string palabra in palabrasMensaje)
            {
                double probPalabraDadoSpam;
                double probPalabraDadoNoSpam;


                if (palabrasClaveSpam.Contains(palabra))
                {
                    probPalabraDadoSpam = 0.85;
                    probPalabraDadoNoSpam = 0.15;
                }
                else
                {
                    probPalabraDadoSpam = 0.05;
                    probPalabraDadoNoSpam = 0.95;
                }


                double pSpamGeneral = 0.5;
                double pNoSpamGeneral = 0.5;

                double pPalabra = (probPalabraDadoSpam * pSpamGeneral) + (probPalabraDadoNoSpam * pNoSpamGeneral);
                double probSpamDadoPalabra = (probPalabraDadoSpam * pSpamGeneral) / pPalabra;

                probabilidadSpamTotal += probSpamDadoPalabra;
                palabrasEvaluadas++;
            }

            if (palabrasEvaluadas == 0) return "Indeterminado (Mensaje vacío)";


            double probabilidadFinal = (probabilidadSpamTotal / palabrasEvaluadas) * 100;

            if (probabilidadFinal > 50)
                return $"SPAM (Probabilidad: {probabilidadFinal:F2}%)";
            else if (probabilidadFinal > 30)
                return $" SPAM moderado (Probabilidad: {probabilidadFinal:F2}%)";
            else
                return $" No SPAM (Probabilidad: {probabilidadFinal:F2}%)";
        }

    }
}