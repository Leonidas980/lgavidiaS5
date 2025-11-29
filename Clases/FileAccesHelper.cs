using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lgavidiaS5.Clases
{
    public class FileAccesHelper
    {
        public static string GetLocalFilePath(string filename)
        {
            //se define la ruta y el nombre de la base de datos(archivo)
            return System.IO.Path.Combine(FileSystem.AppDataDirectory, filename);
        }
    }
}
