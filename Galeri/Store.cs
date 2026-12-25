using System;
using System.Data;
using System.Data.SQLite;
using System.Globalization;
using System.Linq;

namespace GaleriV2
{
    public sealed class Store : IDisposable
    {
        readonly SQLiteConnection db;
        public static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");
        public Store(string file)
        {
            var options = new SQLiteConnectionStringBuilder { DataSource = file, ForeignKeys = true };
            db = new SQLiteConnection(options.ConnectionString);
            db.Open();
            Execute(@"CREATE TABLE IF NOT EXISTS Araclar(
                Id INTEGER PRIMARY KEY AUTOINCREMENT, Marka TEXT NOT NULL, Model TEXT NOT NULL,
                Yil INTEGER NOT NULL, Kurus INTEGER NOT NULL CHECK(Kurus>0));
                CREATE TABLE IF NOT EXISTS Musteriler(
                Id INTEGER PRIMARY KEY AUTOINCREMENT, Ad TEXT NOT NULL, Soyad TEXT NOT NULL, Telefon TEXT NOT NULL);
                CREATE TABLE IF NOT EXISTS Satislar(
                Id INTEGER PRIMARY KEY AUTOINCREMENT, AracId INTEGER NOT NULL UNIQUE REFERENCES Araclar(Id),
                MusteriId INTEGER NOT NULL REFERENCES Musteriler(Id), Tutar INTEGER NOT NULL CHECK(Tutar>0),
                Tarih TEXT NOT NULL DEFAULT(datetime('now','localtime')));");
        }
        SQLiteCommand Command(string sql, params object[] values)
        {
            var cmd = new SQLiteCommand(sql, db);
            for (int i=0; i<values.Length; i++) cmd.Parameters.AddWithValue("@p"+i,values[i]);
            return cmd;
        }
        int Execute(string sql, params object[] values)
        {
            using (var cmd=Command(sql,values)) return cmd.ExecuteNonQuery();
        }
        static string Required(string x)
        {
            if (String.IsNullOrWhiteSpace(x)) throw new ArgumentException("Tüm alanları doldurun.");
            return x.Trim();
        }
        public static long Money(string input)
        {
            decimal n;
            if (!System.Text.RegularExpressions.Regex.IsMatch(input.Trim(),@"^(?:[0-9]+|[0-9]{1,3}(?:\.[0-9]{3})+)(?:,[0-9]{1,2})?$") ||
                !decimal.TryParse(input,NumberStyles.Number,Tr,out n) || n<=0 || n>99999999999m)
                throw new ArgumentException("Geçerli bir TL tutarı girin. Örneğin 850.000,50");
            return (long)(100*n);
        }
        static void Check(int rows)
        {
            if(rows!=1) throw new InvalidOperationException("Kayıt bulunamadı veya bir satışa bağlı. Listeyi yenileyin.");
        }
        public void Car(long id,string brand,string model,string year,string price)
        {
            int y;
            if (!int.TryParse(year,out y) || y<1886 || y>DateTime.Today.Year+1)
                throw new ArgumentException("Geçerli bir model yılı girin.");
            string sql=id==0 ? "INSERT INTO Araclar(Marka,Model,Yil,Kurus) VALUES(@p0,@p1,@p2,@p3)" :
              "UPDATE Araclar SET Marka=@p0,Model=@p1,Yil=@p2,Kurus=@p3 WHERE Id=@p4 AND NOT EXISTS(SELECT 1 FROM Satislar WHERE AracId=@p4)";
            Check(Execute(sql,Required(brand),Required(model),y,Money(price),id));
        }
        public void Customer(long id,string first,string last,string phone)
        {
            phone=phone.Replace(" ","").Replace("-","").Replace("(","").Replace(")","");
            if(!System.Text.RegularExpressions.Regex.IsMatch(phone,@"^(?:\+90|0)?[0-9]{10}$"))
                throw new ArgumentException("Telefonu alan kodu ile birlikte girin.");
            Check(Execute(id==0 ? "INSERT INTO Musteriler(Ad,Soyad,Telefon) VALUES(@p0,@p1,@p2)" :
              "UPDATE Musteriler SET Ad=@p0,Soyad=@p1,Telefon=@p2 WHERE Id=@p3",
              Required(first),Required(last),phone,id));
        }
        public void Delete(bool car,long id)
        {
            Check(Execute(car ? "DELETE FROM Araclar WHERE Id=@p0 AND NOT EXISTS(SELECT 1 FROM Satislar WHERE AracId=@p0)" :
              "DELETE FROM Musteriler WHERE Id=@p0 AND NOT EXISTS(SELECT 1 FROM Satislar WHERE MusteriId=@p0)",id));
        }
        public void Sell(long car,long customer,string price)
        {
            Check(Execute(@"INSERT INTO Satislar(AracId,MusteriId,Tutar)
                SELECT @p0,@p1,@p2 WHERE EXISTS(SELECT 1 FROM Araclar WHERE Id=@p0)
                AND EXISTS(SELECT 1 FROM Musteriler WHERE Id=@p1)
                AND NOT EXISTS(SELECT 1 FROM Satislar WHERE AracId=@p0)",car,customer,Money(price)));
        }
        public DataTable List(int tab,string search)
        {
            string[] sql={
                @"SELECT a.Id,Marka,Model,Yil AS Yıl,Kurus AS Fiyat,
                CASE WHEN s.Id IS NULL THEN 'Stokta' ELSE 'Satıldı' END AS Durum
                FROM Araclar a LEFT JOIN Satislar s ON s.AracId=a.Id ORDER BY a.Id DESC",
                "SELECT Id,Ad,Soyad,Telefon FROM Musteriler ORDER BY Id DESC",
                @"SELECT s.Id,Tarih, a.Id||' · '||Marka||' '||Model AS Araç,
                m.Id||' · '||Ad||' '||Soyad AS Müşteri,Tutar FROM Satislar s JOIN Araclar a ON a.Id=s.AracId
                JOIN Musteriler m ON m.Id=s.MusteriId ORDER BY s.Id DESC"};
            var table=new DataTable();
            using(var cmd=Command(sql[tab]))
            using(var reader=cmd.ExecuteReader()) table.Load(reader);
            string term=(search ?? "").Trim().ToLower(Tr);
            if(term.Length>0)
                for(int i=table.Rows.Count-1;i>=0;i--)
                    if(String.Join(" ",table.Rows[i].ItemArray).ToLower(Tr).IndexOf(term,StringComparison.Ordinal)<0)
                        table.Rows.RemoveAt(i);
            return table;
        }
        public void Dispose(){db.Dispose();}
    }
}
