using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace List
{
    //Öğretim Görevlisi ŞENOL DEMİRCİ, Enformatik Bölümü Bölüm Başkanı, Kütahya Dumlupınar Üniversitesi, Aralık 2026, Matematik Bölümü, C# Ders Notları, List ve Tuple Kullanımı
    public partial class Form1 : Form
    {
        //sehirler adında bir List tanımladık.
        //Burada tanımlamamızın sebebi; tüm metodlarda kullanabilmek için global olarak tanımladık.
        List<string> sehirler = new List<string>();
        //bir başka list tanımladık. Bu list'in elemanları tuple tipindedir. Tuple tipinde elemanlar birden fazla veri tipini tek bir değişkende tutmamızı sağlar.
        List<string> city = new List<string>{ "Kütahya", "Mardin", "Ankara" };

        //ogrenciler isimli list'in elemanları tuple tipindedir. Böylelikle birden fazla öğrenciye birden fazla veri kaydedeceğimiz bir list oluşturmuş olduk. Örneğin; ogrenciler list'inde bir öğrencinin numarası, adı soyadı ve genel not ortalaması gibi bilgileri tek bir tuple tipinde tutabiliriz.
        List<(long ogrno, string adSoyad, double gno)> 
            ogrenciler = new List<(long ogrno, string adSoyad, double gno)>();

        List<(string ürün_kodu, string ürün_adı, string kategorisi, int stok_miktarı, double  satış_fiyatı)> 
            urunler = new List<(string ürün_kodu, string ürün_adı, string kategorisi, int stok_miktarı, double  satış_fiyatı)>();

        public Form1()
        {
            InitializeComponent();
        }

        void listOrnekleri()
        {
            //******************LİST TANIMLAMA VE ÖRNEKLER***************//
            //******************LİST TANIMLAMA VE ÖRNEKLER***************//

            //Add metodu ile listeye eleman ekleme
            sehirler.Add("İstanbul");
            sehirler.Add("Ankara");
            sehirler.Add("İzmir");
            sehirler.Add("Bursa");
            sehirler.Add("Adana");
            //Count metodu ile listenin eleman sayısını öğrenme
            int sehirSayisi = sehirler.Count;
            MessageBox.Show("Şehir sayısı : " + sehirSayisi);
            //Remove metodu ile listeden eleman silme
            sehirler.Remove("Bursa");
            //RemoveAt metodu ile listeden index numarasına göre eleman silme
            sehirler.RemoveAt(0);
            //Insert metodu ile listede belirtilen index numarasına eleman ekleme
            sehirler.Insert(0, "Kocaeli");
            //indis ile eleman ekleme/okuma
            List<int> sayilar = new List<int>();
            sayilar.Add(100);
            sayilar.Add(222);
            int sayi = sayilar[0]; //indis ile eleman okuma
            //sayi değişkeninin içeriği 100 olacaktır.

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            //***************************************************//
            //ürünler isimli list'e tuple tipinde eleman ekledik.
            urunler.Add(("A001", "Klavye", "Bilgisayar", 50, 150));
            urunler.Add(("A002", "laptop", "Bilgisayar", 20, 150));
            urunler.Add(("A003", "mouse", "Bilgisayar", 50, 150));

            //ürünler isimli list'in ilk elemanının/satırın ürün_adı alanını urunAdi değişkenine atadık.
            string urunAdi = urunler[0].ürün_adı;
            int stokMiktari = urunler[1].stok_miktarı;
            MessageBox.Show("Stok miktarı : "+stokMiktari);

            //***************************************************//
            //add metodu listeye eleman eklemek için kullanılır.
            sehirler.Add("İstanbul");
            sehirler.Add("İzmir");
            sehirler.Add("Bursa");
            sehirler.Add("Adana");
            sehirler.Add("Antalya");
            //listBox1.Items.Add(sehirler[0]);
            //listBox1.Items.Add(sehirler[1]);
            //AddRangeMetodu() listbox'a tüm elemanları eklemek için kullanılır.'
            //burada ToArray() metodu ile listeyi diziye çeviriyoruz. Çünkü AddRange metodu dizi alır.
            listBox1.Items.AddRange(sehirler.ToArray());
            string[] sehirler2 = new string[] { "Kocaeli", "Sakarya", "Bolu" };
            listBox1.Items.AddRange(sehirler2);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            //textbox1'e yazılan şehirleri listbox'a eklemek için kullanılır.
            sehirler.Add(textBox1.Text);
            //lisbox ögesinin tüm elemanlarını siler
            listBox1.Items.Clear();
            //listbox ögesine sehirler isimli list'in tüm elemanlarını ekler.
            listBox1.Items.AddRange(sehirler.ToArray());
            //RemoveRange metodu belirtilen indisten itibaren belirtilen sayıda elemanı siler.
            int startIndex = 2;
            int endIndex = 3;
            sehirler.RemoveRange(startIndex, sehirler.Count-endIndex);
        }

        private void btnTupleList_Click(object sender, EventArgs e)
        {
            sehirler.Add(textBox1.Text);
            //ogrenciler isimli list'e tuple tipinde eleman ekledik.
            ogrenciler.Add((202412121001, "Ahmet Yılmaz", 3.5));
            //ogr isimli değişkene tuple tipinde değer atadık.
            var ogr = ( 202412121002,  "Ali veli",  4);
            ogrenciler.Add(ogr);
            //ogrenciler isimli list'in son elemanını değiştirmek için aşağıdaki kodu kullandık.
            ogrenciler[ogrenciler.Count-1] = (202412121003, "Ayşe Demir", 3.8);
            //aşağıdaki satır yani;
            //ogrenciler[3] = (202412121003, "Murat Demir",2.3); satırı,
            // hatalıdır. Çünkü list'in 3. index numarasına eleman eklemeye çalışıyoruz. Oysa list'in 3. index numarası yoktur. Bu yüzden hata alırız.
            //Ancak ogrenciler.Add((202412121003, "Murat Demir",2.3)); //bu şekilde ekleme yapabiliriz.
            ogrenciler[3] = (202412121003, "Murat Demir",2.3);

            //ogrenciler isimli list'in tüm elemanlarını listbox'a eklemek için foreach döngüsü kullandık.
            foreach (var item in ogrenciler)
            {
                listBox1.Items.Add(item.ogrno + " " + item.adSoyad + " " + item.gno);
            }

        }
    }
}
