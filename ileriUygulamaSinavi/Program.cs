using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ileriUygulamaSinavi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //add();
            //soru1();
            //soru2();
            //soru3();
            //soru4();
            //soru5();
            //soru6();
            //soru7();
            //soru8();
            //soru9();
            soru10();
        }
        public static void add()
        {
            using (BisikletciDBEntities1 entities = new BisikletciDBEntities1())
            {
                KullaniciKayitlari kullanici = new KullaniciKayitlari();
                kullanici.Ad = "enes";
                kullanici.Soyad = "duvan";
                entities.KullaniciKayitlari.Add(kullanici);
                entities.SaveChanges();
            }
        }
        public static void soru1()
        {
            using (BisikletciDBEntities1 entities = new BisikletciDBEntities1())
            {
                BisikletUrunleri urunler = new BisikletUrunleri();
                var read = entities.BisikletUrunleri.Where(t => t.GeriDonusturulebilirMi == true).OrderBy(x => x.BirimFiyat).ToList();
                foreach (var item in read)
                {
                    if (item.GeriDonusturulebilirMi == true)
                    {
                        Console.WriteLine("ad :" + item.UrunAdi + "fiyat :" + item.BirimFiyat);
                    }
                }

                var result = entities.BisikletUrunleri.Where(t => t.BirimFiyat > 500).Select(x => x.BirimFiyat * x.StokAdedi).Sum();
                Console.WriteLine("toplam değer :" + result);
            }
        }
        public static void soru2()
        {
            using (BelediyeDBEntities entities = new BelediyeDBEntities())
            {
                var read = entities.HizmetAraclari.Where(x => x.ModelYili > 2018).OrderByDescending(x => x.ModelYili).Select(x => new { x.Marka, x.Model });
                foreach (var item in read)
                {
                    Console.WriteLine("marka :" + item.Marka + "   Model :" + item.Model);
                }

                Console.WriteLine("---------------------------------------------");

                var result = entities.HizmetAraclari.OrderByDescending(x => x.Buyukluk).Take(3).Average(x => x.ModelYili);
                Console.WriteLine("ortalama yıl :" + result);
            }
        }
        public static void soru3()
        {
            using (DershaneDBEntities entities = new DershaneDBEntities())
            {
                var read = entities.DershaneSinavlari.Where(x => x.SinavUcreti >= 500).OrderByDescending(x => x.SinavUcreti).Take(3).Select(x => new { x.SinavAdi, x.SinavUcreti });
                foreach (var item in read)
                {
                    Console.WriteLine("isim :" + item.SinavAdi + "\tfiyat :" + item.SinavUcreti);
                }
                Console.WriteLine("---------------------------------------------");
                var result = entities.DershaneSinavlari.Where(x => x.SinavAdi.StartsWith("Deneme")).Average(x => x.SoruSayisi);
                Console.WriteLine("oratalama soru sayısı :" + result);
            }
        }
        public static void soru4()
        {
            using (KirtasiyeDBEntities entities = new KirtasiyeDBEntities())
            {
                var read = entities.KirtasiyeStoklari.Where(x => x.StokAdedi > 500).OrderByDescending(x => x.StokAdedi).Select(x => new { x.MalzemeAdi, x.StokAdedi });
                foreach (var item in read)
                {
                    Console.WriteLine("isim :" + item.MalzemeAdi + "\tadet :" + item.StokAdedi);
                }
                var result = entities.KirtasiyeStoklari.Where(x => x.SonKullanmaTarihi < new DateTime(2025, 01, 01)).Sum(x => x.StokAdedi);
                Console.WriteLine("tarihi geçmiş ürün sayısı :" + result);
            }
        }
        public static void soru5()
        {
            using (KlimaSistemleriDBEntities entities = new KlimaSistemleriDBEntities())
            {
                var read = entities.KlimaEkipmanlari.Where(x => x.SonKullanmaTarihi == null).OrderBy(x => x.Adet).Select(x => new { x.EkipmanAdi, x.Adet });
                foreach (var item in read)
                {
                    Console.WriteLine("isim :" + item.EkipmanAdi + "\tadet :" + item.Adet);
                }
                var result = entities.KlimaEkipmanlari.Where(x => x.GeriDonusturulebilir == true).Average(x => x.Adet);
                Console.WriteLine("ortalama geri dönüştürülebilir ürün sayısı :" + result);
            }
        }
        public static void soru6()
        {
            using (KutuphaneDBEntities entities = new KutuphaneDBEntities())
            {
                var read = entities.KutuphaneSinavlari.Where(x => x.SinavTarihi >= new DateTime(2025, 01, 01) && x.SinavTarihi <= new DateTime(2025, 06, 30))
                    .OrderBy(x => x.SinavTarihi).Select(x => new { x.SinavAdi, x.SinavTarihi });
                foreach (var item in read)
                {
                    Console.WriteLine("isim :" + item.SinavAdi + "\ttarih :" + item.SinavTarihi);
                }
                var result = entities.KutuphaneSinavlari.OrderByDescending(x => x.SoruSayisi).Take(5).Sum(x => x.Ucret);
                Console.WriteLine("en fazla sorulu sınavların toplam fiyatı :" + result);
            }
        }
        public static void soru7()
        {
            using (MarketDBEntities entities = new MarketDBEntities())
            {
                var read = entities.ReyonUrunleri.Where(x => (x.SonKullanmaTarihi >= new DateTime(2026, 01, 01)) && x.Miktar > 300)
                    .OrderByDescending(x => x.Miktar).Select(x => new { x.UrunIsmi, x.Miktar });
                foreach (var item in read)
                {
                    Console.WriteLine("isim :" + item.UrunIsmi + "\tadet :" + item.Miktar);
                }
                var result = entities.ReyonUrunleri.Where(x => x.GeriDonusumlu == false).Average(x => x.Miktar);
                Console.WriteLine("geri dönüştürlemeyen ürünlerin ortalama fiyatı :" + result);
            }
        }
        public static void soru8()
        {
            using (OkulDBEntities entities = new OkulDBEntities())
            {
                var read = entities.OkulSinavlari.Where(x => x.SoruSayisi > 30)
                    .OrderByDescending(x => x.SoruSayisi).Select(x => new { x.SinavIsmi, x.SoruSayisi });
                foreach (var item in read)
                {
                    Console.WriteLine("isim :" + item.SinavIsmi + "\tsoru sayısı :" + item.SoruSayisi);
                }
                var result = entities.OkulSinavlari.Where(x => (x.SinavTarihi >= new DateTime(2024, 01, 01)) && (x.SinavTarihi <= new DateTime(2024, 12, 31)))
                    .Sum(x => x.SureDakika);

                Console.WriteLine("2024 yılı sınavlarının toplam dakikası :" + result);
            }
        }
        public static void soru9()
        {
            using (OtoYedekParcaDBEntities entities = new OtoYedekParcaDBEntities())
            {
                var read = entities.YedekParcalar.Where(x => x.StokAdedi < 100)
                    .OrderBy(x => x.StokAdedi).Select(x => new { x.ParcaAdi, x.StokAdedi });
                foreach (var item in read)
                {
                    Console.WriteLine("isim :" + item.ParcaAdi + "\tparça sayısı :" + item.StokAdedi);
                }
                var result = entities.YedekParcalar.OrderByDescending(x => x.StokAdedi).Take(3).Average(x => x.StokAdedi);

                Console.WriteLine("stokta en çok bulunan 3 parçanın ortalama sayısı :" + result);
            }
        }
        public static void soru10()
        {
            using (RestoranDBEntities entities = new RestoranDBEntities())
            {
                var read = entities.MutfakMalzemeleri.Where(x => x.GeriDonusumluMu == false)
                    .OrderBy(x => x.SonKullanmaTarihi).Take(3).Select(x => new { x.MalzemeAdi, x.SonKullanmaTarihi });
                foreach (var item in read)
                {
                    Console.WriteLine("isim :" + item.MalzemeAdi + "\tson kullanma tarihi :" + item.SonKullanmaTarihi);
                }
                var result = entities.MutfakMalzemeleri.Where(x => x.GeriDonusumluMu == true)
                    .Sum(x => x.Adet);

                Console.WriteLine("geri dönüşümlü malzemelerin toplam sayısı :" + result);
            }
        }
    }
}
