using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace SYSVENTAS_LURDFER
{
    class Utilitario
    {
        public static void cargarLista(string ruta, List<string[]> listaProductos)
        {
            if (!File.Exists(ruta)) return;

            listaProductos.Clear();

            string[] lineas = File.ReadAllLines(ruta);

            foreach (string linea in lineas)
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;

                string[] registro = linea.Split('|');

                if (registro.Length == 7)
                    listaProductos.Add(registro);
            }
        }

        public static void guardarLista(string ruta, List<string[]> listaProductos)
        {
            using (StreamWriter sw = new StreamWriter(ruta, false)) // false = sobreescribir
            {
                foreach (string[] p in listaProductos)
                {
                    sw.WriteLine(p[0] + "|" + p[1] + "|" + p[2] + "|" +
                                 p[3] + "|" + p[4] + "|" + p[5] + "|" + p[6]);
                }
            }
        }
    }
}