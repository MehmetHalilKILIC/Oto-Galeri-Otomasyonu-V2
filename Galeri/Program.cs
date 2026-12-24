using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Data;
using System.Linq;

namespace GaleriV2
{
    static class Program
    {
        [STAThread] static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"OtoGaleriV2");
                Directory.CreateDirectory(dir);
                bool demo=args.Contains("--demo");
                using(var store=new Store(demo ? ":memory:" : Path.Combine(dir,"galeri.db")))
                {
                    if(demo) Seed(store);
                    Application.Run(new MainForm(store,demo));
                }
            }
            catch(Exception e){MessageBox.Show(e.Message,"Başlatma hatası");}
        }
        internal static void Seed(Store s)
        {
            s.Car(0,"Toyota","Corolla","2020","925000");
            s.Car(0,"Renault","Clio","2021","780000");
            s.Car(0,"Honda","Civic","2022","1150000");
            s.Customer(0,"Selin","Kaya","05000000001");
            s.Customer(0,"Deniz","Yalın","05000000002");
        }
    }
}
