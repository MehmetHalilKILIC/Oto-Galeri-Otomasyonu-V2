using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.Linq;

namespace GaleriV2
{
    public partial class MainForm : Form
    {
        readonly Store store;
        readonly Color navy=Color.FromArgb(16,40,61),green=Color.FromArgb(0,110,96);
        readonly DataGridView grid=new DataGridView();
        readonly TextBox search=new TextBox();
        readonly Panel editor=new Panel();
        readonly Label title=new Label(),summary=new Label(),notice=new Label();
        readonly Button[] tabs=new Button[3];
        readonly TextBox[] fields=new TextBox[4];
        readonly ComboBox cars=new ComboBox(),people=new ComboBox();
        int tab;
        long editing;
        bool switching;
        static T Put<T>(Control parent,T c,int x,int y,int w,int h) where T:Control
        {
            c.SetBounds(x,y,w,h);parent.Controls.Add(c);return c;
        }
        Label Caption(Control parent,string text,int x,int y,int w,int size)
        {
            return Put(parent,new Label{Text=text,ForeColor=navy,Font=new Font("Segoe UI",size,FontStyle.Bold),AutoEllipsis=true},x,y,w,32);
        }
        Button ActionButton(Control parent,string label,int x,int y,int w,Action action,Color bg)
        {
            var b=Put(parent,new Button{Text=label,BackColor=bg,ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand},x,y,w,39);
            b.FlatAppearance.BorderSize=0;
            b.Click+=(o,e)=>Guard(action);
            return b;
        }
        void Guard(Action action)
        {
            try{action();}
            catch(Exception e){MessageBox.Show(this,e.Message,"İşlem tamamlanamadı",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
        }
        public MainForm(Store s,bool demo)
        {
            store=s;Text="Oto Galeri Otomasyonu V2";
            Font=new Font("Segoe UI",10);ForeColor=navy;BackColor=Color.FromArgb(241,245,248);
            AutoScaleMode=AutoScaleMode.None;ClientSize=new Size(1100,640);MinimumSize=Size;
            StartPosition=FormStartPosition.CenterScreen;
            var head=Put(this,new Panel{BackColor=navy},0,0,1100,82);
            head.Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;
            Caption(head,"Oto Galeri   /   V2",24,22,280,17).ForeColor=Color.White;
            if(demo)Caption(head,"DEMO",296,30,100,10).ForeColor=Color.Aquamarine;
            if(!demo)
                ActionButton(head,"Demo",348,21,96,()=>{
                    using(var sample=new Store(":memory:")){
                        Program.Seed(sample);
                        using(var form=new MainForm(sample,true)) form.ShowDialog(this);
                    }
                },green);
            ActionButton(head,"Tanıtım",454,21,128,()=>{
                using(var player=new Tanitim()) player.ShowDialog(this);
            },green);
            string[] names={"Araçlar","Müşteriler","Satışlar"};
            for(int i=0;i<3;i++){
                int t=i;tabs[i]=ActionButton(head,names[i],600+i*158,21,146,()=>Switch(t),navy);
                tabs[i].Anchor=AnchorStyles.Right|AnchorStyles.Top;
            }
            Put(this,title,24,105,290,38);title.Font=new Font("Segoe UI",16,FontStyle.Bold);
            Caption(this,"Ara",385,116,48,10);Put(this,search,434,112,222,28);
            search.TextChanged+=(o,e)=>{if(!switching)Guard(RefreshList);};
            ActionButton(this,"Yenile",666,106,97,RefreshList,navy);
            Put(this,grid,24,162,739,365);grid.Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Top|AnchorStyles.Bottom;
            grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;grid.ReadOnly=true;
            grid.AllowUserToAddRows=false;grid.AllowUserToDeleteRows=false;grid.RowHeadersVisible=false;
            grid.BackgroundColor=Color.White;grid.BorderStyle=BorderStyle.None;grid.EnableHeadersVisualStyles=false;
            grid.SelectionMode=DataGridViewSelectionMode.FullRowSelect;grid.MultiSelect=false;
            grid.ColumnHeadersDefaultCellStyle.BackColor=navy;grid.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;
            grid.ColumnHeadersHeight=40;grid.RowTemplate.Height=38;grid.GridColor=Color.FromArgb(226,235,240);
            grid.DefaultCellStyle.SelectionBackColor=Color.FromArgb(202,239,230);grid.DefaultCellStyle.SelectionForeColor=navy;
            grid.DefaultCellStyle.Padding=new Padding(4,0,0,0);
            grid.CellFormatting+=(o,e)=>{
                if(e.ColumnIndex<0||e.Value==null||e.Value==DBNull.Value)return;
                string col=grid.Columns[e.ColumnIndex].Name;
                if(col=="Tutar"||col=="Fiyat"){e.Value=(Convert.ToDecimal(e.Value)/100).ToString("N2",Store.Tr)+" TL";e.FormattingApplied=true;}
                if(col=="Durum")e.CellStyle.ForeColor=green;
            };
            grid.CellDoubleClick+=(o,e)=>{if(e.RowIndex>=0&&tab<2)Guard(Edit);};
            Put(this,editor,785,108,290,500);editor.BackColor=Color.White;editor.Anchor=AnchorStyles.Top|AnchorStyles.Right;
            Put(this,summary,24,546,754,33);summary.Anchor=AnchorStyles.Bottom|AnchorStyles.Left;
            summary.Font=new Font("Segoe UI",11,FontStyle.Bold);
            Put(this,notice,24,586,748,40);notice.Anchor=AnchorStyles.Bottom|AnchorStyles.Left;notice.ForeColor=green;
            cars.SelectedIndexChanged+=(o,e)=>{if(tab==2&&cars.SelectedItem!=null)fields[0].Text=((Choice)cars.SelectedItem).Price;};
            Switch(0);
        }
        void Switch(int t)
        {
            switching=true;tab=t;search.Clear();switching=false;
            for(int i=0;i<3;i++)tabs[i].BackColor=i==t?green:navy;
            title.Text=new[]{"Araç envanteri","Müşteri rehberi","Satış geçmişi"}[t];
            notice.Text=t==2?"Satış kaydı için stoktaki bir aracı ve müşteriyi seçin.":"Düzenlemek için satıra çift tıklayın.";
            ResetEditor();RefreshList();
        }
        void RefreshList()
        {
            var table=store.List(tab,search.Text);
            grid.DataSource=table;grid.Columns[0].FillWeight=35;
            foreach(DataGridViewColumn col in grid.Columns)
                if(col.Name=="Tarih"||col.Name=="Fiyat"||col.Name=="Tutar")col.FillWeight=148;
            var rows=table.Rows.Cast<DataRow>();
            summary.Text=table.Rows.Count+" kayıt";
            if(tab==0)summary.Text+="     Stokta "+rows.Count(r=>r["Durum"].ToString()=="Stokta")+" araç";
            if(tab==2)summary.Text+="     Toplam satış  "+(rows.Sum(r=>Convert.ToDecimal(r["Tutar"]))/100).ToString("N2",Store.Tr)+" TL";
        }
        sealed class Choice
        {
            public long Id; public string Text,Price;
            public override string ToString(){return Text;}
        }
        void ResetEditor()
        {
            editing=0;
            editor.Controls.Remove(cars);editor.Controls.Remove(people);
            while(editor.Controls.Count>0)editor.Controls[0].Dispose();
            Caption(editor,tab==0?"Araç bilgileri":tab==1?"Müşteri bilgileri":"Yeni satış",18,16,255,13);
            if(tab==2){
                fields[0]=Put(editor,new TextBox(),18,244,254,28);
                Caption(editor,"Satış fiyatı (TL)",18,214,250,10);
                cars.Items.Clear();people.Items.Clear();
                foreach(DataRow r in store.List(0,"").Rows)
                    if(r["Durum"].ToString()=="Stokta")
                        cars.Items.Add(new Choice{Id=Convert.ToInt64(r[0]),Text=r[0]+" · "+r[1]+" "+r[2]+" ("+r[3]+")",Price=(Convert.ToDecimal(r[4])/100).ToString("N2",Store.Tr)});
                foreach(DataRow r in store.List(1,"").Rows)
                    people.Items.Add(new Choice{Id=Convert.ToInt64(r[0]),Text=r[0]+" · "+r[1]+" "+r[2]});
                Caption(editor,"Stoktaki araç",18,58,250,10);Caption(editor,"Müşteri",18,136,250,10);
                cars.DropDownStyle=people.DropDownStyle=ComboBoxStyle.DropDownList;
                Put(editor,cars,18,89,254,28);Put(editor,people,18,166,254,28);
                ActionButton(editor,"Satışı kaydet",18,327,254,Sell,green);
                return;
            }
            string[] labels=tab==0?new[]{"Marka","Model","Model yılı","Fiyat (TL)"}:new[]{"Ad","Soyad","Telefon"};
            for(int i=0;i<labels.Length;i++){
                Caption(editor,labels[i],18,55+64*i,250,10);
                fields[i]=Put(editor,new TextBox{MaxLength=60},18,82+64*i,254,28);
            }
            ActionButton(editor,"Ekle",18,327,254,Save,green).Name="save";
            ActionButton(editor,"Düzenle",18,380,122,Edit,navy);
            ActionButton(editor,"Temizle",150,380,122,ResetEditor,navy);
            ActionButton(editor,"Seçili kaydı sil",18,435,254,Delete,Color.FromArgb(159,53,59));
        }
        DataRow Selected()
        {
            if(grid.CurrentRow==null)throw new InvalidOperationException("Önce bir kayıt seçin.");
            return ((DataRowView)grid.CurrentRow.DataBoundItem).Row;
        }
        void Edit()
        {
            var r=Selected();
            if(tab==0&&r["Durum"].ToString()=="Satıldı")throw new InvalidOperationException("Satılmış araç değiştirilemez.");
            editing=Convert.ToInt64(r[0]);
            for(int i=0;i<3;i++)fields[i].Text=r[i+1].ToString();
            if(tab==0)fields[3].Text=(Convert.ToDecimal(r[4])/100).ToString("N2",Store.Tr);
            editor.Controls["save"].Text="Güncelle  #"+editing;
        }
        void Complete(string text)
        {
            Switch(tab);notice.Text=text;
        }
        void Save()
        {
            if(tab==0)store.Car(editing,fields[0].Text,fields[1].Text,fields[2].Text,fields[3].Text);
            else store.Customer(editing,fields[0].Text,fields[1].Text,fields[2].Text);
            Complete(editing==0?"Yeni kayıt eklendi.":"Kayıt güncellendi.");
        }
        bool Confirm(string msg)
        {
            return MessageBox.Show(this,msg,"İşlemi onaylayın",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes;
        }
        void Delete()
        {
            var r=Selected();
            if(!Confirm("#"+r[0]+" "+r[1]+" "+r[2]+" kaydı silinsin mi?"))return;
            store.Delete(tab==0,Convert.ToInt64(r[0]));Complete("Kayıt silindi.");
        }
        void Sell()
        {
            var a=cars.SelectedItem as Choice;var m=people.SelectedItem as Choice;
            if(a==null||m==null)throw new ArgumentException("Araç ve müşteri seçin.");
            var amount=Store.Money(fields[0].Text);
            if(!Confirm(a.Text+"\n"+m.Text+"\n"+(amount/100m).ToString("N2",Store.Tr)+" TL tutarındaki satış kaydedilsin mi? Bu işlem geri alınamaz."))return;
            store.Sell(a.Id,m.Id,fields[0].Text);Complete("Satış kaydedildi. Araç stoktan düştü.");
        }
    }
}
