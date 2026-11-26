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
using System.Text.Json;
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
        public string CameraModel { get; set; }
    }

    public class FrameInfo
    {
        public string Filename { get; set; }
        public string Note { get; set; }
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
    
}
