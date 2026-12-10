using Nikon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices.ComTypes;
using System.Windows.Forms;
using Xabe.FFmpeg;
using System.Drawing.Imaging;

namespace demo_winforms_csharp.Properties
{
    public class StopMotionProject
    {
        public string ProjectName { get; set; }
        public string Created { get; set; }
        public string Modified { get; set; }
        public List<string> Frames { get; set; }
        public int FPS { get; set; }
    }

    public class ModuleType
    {
        [JsonProperty("file")]
        public string FilePath {  get; set; }
        [JsonProperty("macchine")]
        public string[] NomeMacchine { get; set; }

        public override string ToString()
        {
            if (NomeMacchine.Count() > 1)
            {
                string macchine = "";
                foreach (string macchina in NomeMacchine)
                {
                    macchine += macchina;
                    macchine += NomeMacchine[NomeMacchine.Count() - 1] != macchina ? ", " : "";
                }
                return macchine;
            }
            else
                return NomeMacchine[0];
        }
    }

    public static class convert
    {
        public static Stream ToStream(this Image image, ImageFormat format)
        {
            var stream = new System.IO.MemoryStream();
            image.Save(stream, format);
            stream.Position = 0;
            return stream;
        }
        
    }


    public class ProgettoRecente
    {
        public string Nome { get; set; }
        public string Percorso { get; set; }
        public DateTime UltimaApertura { get; set; }
        public bool Appuntato { get; set; }   // NUOVO (nei vecchi JSON vale false)
    }

    public static class RecentiStore
    {
        private static readonly string FilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "TuaApp", "recenti.json");

        public static List<ProgettoRecente> Carica()
        {
            try
            {
                if (!File.Exists(FilePath)) return new List<ProgettoRecente>();
                var lista = JsonConvert.DeserializeObject<List<ProgettoRecente>>(File.ReadAllText(FilePath))
                            ?? new List<ProgettoRecente>();

                return lista.Where(p => Directory.Exists(p.Percorso) || File.Exists(p.Percorso))
                            .OrderByDescending(p => p.Appuntato)          // appuntati in cima
                            .ThenByDescending(p => p.UltimaApertura)
                            .ToList();
            }
            catch { return new List<ProgettoRecente>(); }
        }

        public static void Salva(List<ProgettoRecente> lista)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
            File.WriteAllText(FilePath, JsonConvert.SerializeObject(lista, Formatting.Indented));
        }

        public static void Aggiungi(string nome, string percorso)
        {
            var lista = Carica();

            // se esisteva già, mantieni lo stato "appuntato"
            var esistente = lista.FirstOrDefault(p =>
                string.Equals(p.Percorso, percorso, StringComparison.OrdinalIgnoreCase));
            bool appuntato = esistente != null && esistente.Appuntato;

            lista.RemoveAll(p => string.Equals(p.Percorso, percorso, StringComparison.OrdinalIgnoreCase));
            lista.Insert(0, new ProgettoRecente
            {
                Nome = nome,
                Percorso = percorso,
                UltimaApertura = DateTime.Now,
                Appuntato = appuntato
            });

            // il limite di 50 non deve mai tagliare gli appuntati
            var daSalvare = lista.Where(p => p.Appuntato)
                .Concat(lista.Where(p => !p.Appuntato).OrderByDescending(p => p.UltimaApertura).Take(50))
                .ToList();
            Salva(daSalvare);
        }

        // NUOVO
        public static void Rimuovi(string percorso)
        {
            var lista = Carica();
            lista.RemoveAll(p => string.Equals(p.Percorso, percorso, StringComparison.OrdinalIgnoreCase));
            Salva(lista);
        }

        // NUOVO
        public static void ImpostaAppuntato(string percorso, bool appuntato)
        {
            var lista = Carica();
            var p = lista.FirstOrDefault(x =>
                string.Equals(x.Percorso, percorso, StringComparison.OrdinalIgnoreCase));
            if (p == null) return;
            p.Appuntato = appuntato;
            Salva(lista);
        }
    }
}