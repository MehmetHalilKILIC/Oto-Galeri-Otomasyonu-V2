using System;
using System.Data.SQLite;
using System.IO;
using GaleriV2;
class Tests
{
    static int n;
    static void Verify(bool yes){if(!yes)throw new Exception("Test failed: "+(n+1));n++;}
    static void Reject(Action action)
    {
        try {action();}
        catch(ArgumentException){n++;return;}
        catch(InvalidOperationException){n++;return;}
        catch(SQLiteException){n++;return;}
        throw new Exception("Invalid action allowed");
    }
    static void Main()
    {
        int[] starts={0,6000,12000,19000,25000,31000,37000,43000,51000,58000};
        for(int i=0;i<starts.Length;i++){
            Verify(Sunum.Konum(i)==starts[i] && Sunum.Slayt(starts[i])==i);
            Verify(Sunum.Slayt(Sunum.Konum(i+1)-1)==i);
            using(var frame=Sunum.Resim(i)) Verify(frame.Width>0 && frame.Height>0);
        }
        Verify(Sunum.Konum(-1)==0 && Sunum.Konum(10)==66000 && Sunum.Slayt(66000)==9);
        string file=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".db");
        try{
            using(var s=new Store(file)){
                Verify(s.List(0,"").Rows.Count==0);
                Reject(()=>s.Car(0,"","Clio","2020","100"));
                Reject(()=>s.Car(0,"Honda","Civic","abc","100"));
                Reject(()=>s.Car(0,"Honda","Civic","2022","123.4"));
                Reject(()=>s.Customer(0,"Ali","Can","12"));
                Verify(Store.Money("1.150.000,49")==115000049);
                s.Car(0,"Honda","Civic","2022","1150000");
                s.Car(1,"Honda","Civic","2021","990000");
                Verify(s.List(0,"2021").Rows.Count==1);
                s.Customer(0,"İrem","Kaya","05000000001");
                s.Customer(1,"İrem","Kılıç","05000000001");
                Verify(s.List(1,"irem kılıç").Rows.Count==1);
                Reject(()=>s.Sell(1,8,"1"));
                s.Sell(1,1,"985000,32");
                Verify(Convert.ToInt64(s.List(2,"").Rows[0]["Tutar"])==98500032);
                Reject(()=>s.Sell(1,1,"1"));
                Reject(()=>s.Delete(true,1));
                Reject(()=>s.Delete(false,1));
                Reject(()=>s.Car(1,"Honda","Civic","2022","1"));
                s.Car(0,"B","C","2024","500");
                s.Delete(true,2);
                s.Customer(0,"Ece","Deniz","05000000002");
                s.Delete(false,2);
                Verify(s.List(0,"").Rows.Count==1 && s.List(1,"").Rows.Count==1);
            }
            using(var s=new Store(file)){
                Verify(s.List(2,"").Rows.Count==1);
                Verify(s.List(0,"Satıldı").Rows.Count==1);
            }
            Console.WriteLine(n+" test passed");
        } finally {File.Delete(file);}
    }
}
