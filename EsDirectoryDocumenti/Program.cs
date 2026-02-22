namespace EsDirectoryDocumenti
{
    class Program
    {
        static void Main()
        {
            // Cartella Documenti
            string documenti = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            long sizeDocumenti = GetPeso(documenti);
            Console.WriteLine("Dimensione Documenti: " + FormatoPeso(sizeDocumenti));

            // Sottocartelle di Documenti
            Console.WriteLine("\nSottocartelle di Documenti:");

            foreach (string cartella in Directory.GetDirectories(documenti))
            {
                long size = GetPeso(cartella);
                Console.WriteLine(Path.GetFileName(cartella) + " -> " + FormatoPeso(size));
            }
        }

        static long GetPeso(string path)
        {
            long total = 0;
            try
            {
                foreach (string file in Directory.GetFiles(path))   //tutti i file della cartella
                {
                    total += new FileInfo(file).Length;
                }

                foreach (string dir in Directory.GetDirectories(path))  //tutte le sottocartelle della cartella
                {
                    total += GetPeso(dir); // ricorsione
                }
            }
            catch { }
            return total;
        }
        static string FormatoPeso(long size) 
        { 
            if (size < 1024) 
                return size + " B";
            double kb = size / 1024.0;
            if (kb < 1024) 
                return kb.ToString("F2") + " KB";
            double mb = kb / 1024.0;
            if (mb < 1024) 
                return mb.ToString("F2") + " MB";
            double gb = mb / 1024.0;
            return gb.ToString("F2") + " GB"; 
        }
    }
}

