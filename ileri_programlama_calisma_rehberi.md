# İleri Programlama Uygulama Sınavı — Çalışma Dokümanı

> [!CAUTION]
> **SINAV ESNASINDA BU DOKÜMANI AÇMA!**
> Bu dosya **sınav öncesi hazırlık ve tekrar** içindir. Sınav kurallarına göre **her türlü yapay zekâ aracı** ve **önceden kaydedilmiş sorguların bulunduğu dokümanların kullanımı yasaktır**.
> - ✅ **Sınavda serbest:** Genel internet kullanımı ve yalnızca **kullanıcı açma görevi (Görev 1)** için dokümanlar.
> - ❌ **Sınavda yasak:** Yapay zekâ araçları, önceden hazırlanmış LINQ sorgu dosyaları / notları.

---

## 1. Sınav Akışı, Kurallar ve Hazırlık Kontrol Listesi (45 Dakika / 50 Puan)

| Görev | Yapılacak İş | Puan | Kritik Kural |
| :--- | :--- | :---: | :--- |
| **Görev 1** | SQL Server'da `ogr_` ile başlayan login + şifre oluşturma | 10 | Adı mutlaka **`ogr_`** ile başlamalı (örn. `ogr_okulnumaran`). |
| **Görev 2** | C# + EF ile kullanıcı tablosuna kendi Ad/Soyadını ekleme | 15 | SSMS'ten elle değil, C# koduyla (**nesne oluşturma → `Add` → `SaveChanges`**) eklenmeli. |
| **Görev 3** | Atanan veritabanının 1. LINQ (lambda) sorusu | 15 | Lambda sözdizimi, `GroupBy` yok, sonucu ekrana yazdır. |
| **Görev 4** | Atanan veritabanının 2. LINQ (lambda) sorusu | 10 | Lambda sözdizimi, `GroupBy` yok, sonucu ekrana yazdır. |

### Sınav Günü Teknik ve Donanım Sorumlulukları
- **Kendi bilgisayarını getirebilirsin**, ancak **Ethernet kartıyla kablolu ağa bağlanmak zorunlu**. Laptopunda RJ-45 Ethernet girişi yoksa **USB / Type-C → Ethernet dönüştürücünü** mutlaka yanında getir!
- **C# Console App (.NET Framework)** projesini açmak, `EntityFramework` kurmak, bağlantıyı sağlamak ve kodu çalıştırmak **tamamen senin sorumluluğunda**. Sınavdan önce bilgisayarında Visual Studio, `.NET Framework 4.8` ve SSMS'in sorunsuz çalıştığını test et.
- Yalnızca **sana atanan veritabanında** çalış. Başka veritabanlarındaki veya başka öğrencilere ait kayıtları silmek/değiştirmek kopya sayılır (0 puan).

---

## 2. Görev 1: SQL Server Kullanıcısı (Login) Oluşturma (10 Puan)

### SSMS Üzerinden Adım Adım
1. Hocanın tahtaya yazdığı **IP adresi** ve **yönetici bilgileriyle** SSMS'ten sunucuya bağlan.
2. Sol menüde **Security → Logins** üzerine sağ tıkla → **New Login...**
3. **General** sekmesi:
   - **Login name:** `ogr_okulnumaran` *(mutlaka `ogr_` ile başlasın!)*
   - **SQL Server authentication** seç.
   - **Password** ve **Confirm password** alanına hatırlayacağın bir şifre yaz ve **not et**.
   - Gerekirse *"Enforce password policy"* işaretini kaldır (basit şifre izin vermezse).
4. **User Mapping** sekmesi *(EF bağlantısında yetki hatası almamak için çok önemli!)*:
   - Listeden **sana atanan veritabanını** işaretle.
   - Altta **`db_datareader`** ve **`db_datawriter`** rollerini (veya gerekiyorsa `db_owner`) işaretle.
5. **OK** butonuna bas.

### İstersen T-SQL ile (Alternatif)
```sql
CREATE LOGIN [ogr_okulnumaran] WITH PASSWORD = N'Sifre123!', CHECK_POLICY = OFF;
GO
USE [AtananVeritabani];
GO
CREATE USER [ogr_okulnumaran] FOR LOGIN [ogr_okulnumaran];
ALTER ROLE [db_datareader] ADD MEMBER [ogr_okulnumaran];
ALTER ROLE [db_datawriter] ADD MEMBER [ogr_okulnumaran];
GO
```

---

## 3. Visual Studio + Entity Framework 6 Kurulum Kontrol Listesi

Sınavda zaman kaybetmemek ve *"entity'ye erişemiyorum"* hatası yaşamamak için sırayı bozma:

1. Visual Studio'da **Console App (.NET Framework)** projesi oluştur *(⚠️ `.NET Core` / `.NET 8` değil, `.NET Framework` seç — `.edmx` tasarımcısı orada çalışır)*.
2. **Önce NuGet paketini kur:** Projeye sağ tık → **Manage NuGet Packages...** → **Browse** → **`EntityFramework`** (`6.x`) kur.
3. **Modeli ekle:** Projeye sağ tık → **Add → New Item → Data → ADO.NET Entity Data Model** → **EF Designer from database**.
4. **New Connection:**
   - Server name: Hocanın verdiği **IP adresi**
   - Authentication: **SQL Server Authentication** (kendi `ogr_...` veya verilen bilgilerle)
   - Database: **Sana atanan veritabanı**
   - *"Trust Server Certificate"* varsa işaretle.
5. Bağlantı ekranında **"Yes, include the sensitive data in the connection string."** seçeneğini işaretle.
6. **Tables** kutusunu işaretle → **Finish**.
7. **Save All (`Ctrl + Shift + S`)** yap → **Build → Rebuild Solution (`Ctrl + Shift + B`)** yap.
8. `Model1.Context.cs` dosyasını açıp oluşan **Context sınıfının tam adına** ve **DbSet (tablo) adlarına** bak.

> [!TIP]
> Veritabanı yapısında değişiklik olursa `.edmx` ekranında boş alana sağ tıkla → **Update Model from Database** → kaydet ve yeniden derle.

---

## 4. Görev 2: Entity Framework ile Kayıt Ekleme (15 Puan)

> [!IMPORTANT]
> Sınav dokümanı bu görevde özellikle **3 adımın C# koduyla yapılmasını** şart koşar: **nesne oluşturma → ekleme (`Add`) → kaydetme (`SaveChanges`)**. SSMS üzerinden elle eklenen kayıt **0 puan** alır!

Tablo ve kolon adlarını `Model1.Context.cs` ve ilgili `.cs` sınıfından kontrol edip şu 3 adımı uygula:

```csharp
using (AtananDBEntities db = new AtananDBEntities())
{
    // 1. ADIM: Nesne oluşturma (ID otomatik artan olduğu için ID'ye değer ATANMAZ!)
    KullaniciTablosu yeni = new KullaniciTablosu();
    yeni.Ad = "Enes";
    yeni.Soyad = "Duvan";

    // 2. ADIM: Ekleme — kaydı yalnızca bellekte (EF takibine) "eklenecek" olarak işaretler
    db.KullaniciTablosu.Add(yeni);

    // 3. ADIM: Kaydetme (EN KRİTİK SATIR!) — SQL'e INSERT gönderip veritabanına kalıcı yazar
    db.SaveChanges();
}
```

### Her Satır Neden Önemli?
- **`using (AtananDBEntities db = new AtananDBEntities())`:** Veritabanı bağlantısını açar, blok bitince güvenli biçimde kapatır.
- **`new KullaniciTablosu()`:** Tablodaki yeni satırı temsil eden C# nesnesini oluşturur. Birincil anahtar (`ID` / `IDENTITY`) SQL Server tarafından otomatik verildiği için **ID kolonuna değer yazılmaz**, yalnızca `Ad` ve `Soyad` doldurulur.
- **`db.KullaniciTablosu.Add(yeni);`:** Yeni nesneyi EF'in değişiklik takipçisine ekler. **Dikkat:** `Add(...)` tek başına veritabanına yazmaz!
- **`db.SaveChanges();`:** **Asla unutma!** `Add` ile bekleyen kaydı SQL `INSERT` komutuyla gerçek veritabanına işler. `SaveChanges()` yazılmazsa kod hatasız çalışır ama tabloya **hiçbir şey eklenmez** (15 puan gider!).

> [!TIP]
> Bu metodu **sadece 1 kez** çalıştır. SSMS'te veya C#'ta kaydın tabloya düştüğünü gördükten sonra `Main()` içinde `//add();` şeklinde yorum satırına al ki 1. ve 2. soruyu test ederken kendini tekrar tekrar ekleme.

---

## 5. Unutmaman Gereken EF & LINQ Metotları ve Kuralları

### A. Hangi Metot Ne İşe Yarar? (Kısa ve Net)

- **`Add(nesne)`** → Yeni oluşturduğun kaydı Entity Framework'ün belleğine *"bu veritabanına eklenecek"* diye sıraya koyar. **Tek başına veritabanına yazmaz!**
- **`SaveChanges()`** → `Add` ile sıraya koyduğun değişiklikleri gerçek SQL (`INSERT`) komutu olarak SQL Server'a gönderir ve kalıcı olarak kaydeder. **Unutursan hata vermez ama tabloya hiçbir şey eklenmez!**
- **`Where(x => koşul)`** → Tablodaki kayıtları şarta göre **filtreler** (sadece koşula uyanları geçirir).
  - Örnek: `.Where(x => x.Fiyat > 500)` → Fiyatı 500'den büyük olanları alır.
  - Örnek: `.Where(x => x.SonKullanmaTarihi == null)` → Tarihi boş (`NULL`) olanları alır.
  - Örnek: `.Where(x => x.SinavTarihi.Year == 2024)` → Tarihi 2024 yılı içinde olanları alır.
- **`OrderBy(x => alan)`** → Kayıtları **küçükten büyüğe (artan)** sıralar *(ucuzdan pahalıya, azdan çoğa, eskiden yeniye, **en eski** tarih en başa gelir)*.
- **`OrderByDescending(x => alan)`** → Kayıtları **büyükten küçüğe (azalan)** sıralar *(pahalıdan ucuza, çoktan aza, yeniden eskiye, **en pahalı / en çok / en büyük** en başa gelir)*.
- **`Take(N)`** → Listenin **en başından `N` tane kayıt** alır *(örneğin `Take(3)` ilk 3 kaydı alır)*.
  - **Önemli:** Anlamlı olması için mutlaka `OrderBy` veya `OrderByDescending` **sonrasında** yazılır! *(En pahalı 3 = `OrderByDescending` + `Take(3)`; en eski 3 = `OrderBy` + `Take(3)`)*
- **`Select(x => new { x.Alan1, x.Alan2 })`** → Tablonun tamamı yerine **yalnızca istenen kolonları seçer** *(örneğin sadece ad ve fiyat)*. Listeleme sorularında mutlaka ekle.
- **`ToList()`** → Yazdığın LINQ sorgusunu SQL Server'da çalıştırıp sonucu C# listesine çevirir (`foreach` ile ekrana yazdırmadan önce sonuna eklenir).
- **`Sum(x => alan)`** → Filtrelenen kayıtların **toplamını** tek sayı olarak verir. İçinde çarpma işlemi de yapılabilir: `.Sum(x => x.Adet * x.Fiyat)`. *(Mutlaka `Where` veya `Take`'ten sonra yazılır!)*
- **`Average(x => alan)`** → Filtrelenen kayıtların **ortalamasını** ondalıklı (`double`/`decimal`) olarak hesaplar. *(Mutlaka `Where` veya `Take`'ten sonra yazılır; sonucu `(int)` yapma!)*
- **`StartsWith("metin")`** → Bir metnin belli bir kelimeyle **başlayıp başlamadığını** kontrol eder.
  - Örnek: `.Where(x => x.SinavAdi.StartsWith("Deneme"))` → Adı `"Deneme"` ile başlayanları alır. **Dikkat:** `Contains("Deneme")` ortada geçenleri de getirir, o yüzden *"ile başlayan"* sorusunda mutlaka `StartsWith` kullan!

### B. Sınır Operatörleri Sözlüğü
| Soru Metnindeki İfade | Doğru Operatör | Örnek |
| :--- | :---: | :--- |
| `...den fazla` / `...den büyük` / `...den sonra` | `>` | `x.Fiyat > 500` |
| `...den az` / `...den küçük` / `...den önce` | `<` | `x.Adet < 100` |
| `...ve üzeri` / `...veya sonrası` / `en az` | `>=` | `x.Ucret >= 500` |
| `...ve altı` / `...veya öncesi` / `en fazla` | `<=` | `x.Tarih <= bitis` |
| `A ile B (dahil) arasında` | `>= A && <= B` | İki uç da dâhil! |

### C. Sıralama Yönü Sözlüğü
| Soru Metnindeki İfade | Metot |
| :--- | :--- |
| Artan, ucuzdan pahalıya, azdan çoğa, eskiden yeniye, **en eski** | `.OrderBy(x => ...)` |
| Azalan, pahalıdan ucuza, çoktan aza, yeniden eskiye, **en pahalı / en çok / en büyük** | `.OrderByDescending(x => ...)` |

### D. Metot Zinciri Sırası
- **Listeleme sorularında sıra:**
  `db.Tablo` → `.Where(...)` → `.OrderBy / OrderByDescending(...)` → `.Take(...)` → `.Select(x => new { ... })` → `.ToList()`
- **Hesaplama sorularında sıra:**
  - Filtreli toplam/ortalama: `db.Tablo` → `.Where(...)` → `.Sum(...)` / `.Average(...)`
  - İlk N kaydın toplamı/ortalaması: `db.Tablo` → `.OrderByDescending(...)` → `.Take(N)` → `.Sum(...)` / `.Average(...)`

### E. Pratiklerde Yakaladığımız 5 Kritik Dikkat Noktası
1. **Kolon adını iki kez oku:** Soru *"ortalama adedi"* derken yanlışlıkla `Fiyat` yazma!
2. **İki tarih arasında işaret yönü:** Başlangıç **`>=`**, bitiş **`<=`** olmalı (ikisini de `>=` yazma!).
3. **Toplama/Ortalama için `foreach` değil `Sum`/`Average` kullan:** `foreach` içinde `(int)` dönüşümü kuruşları siler ve sınav LINQ metodu ister.
4. **Listelemede `.Select(...)` unutma:** Soru *"adlarını ve fiyatlarını"* diyorsa tüm tabloyu değil, sadece o kolonları seç: `.Select(x => new { x.Ad, x.Fiyat })`.
5. **"İle başlayan" ≠ "İçeren":** `"Deneme"` ile başlayan için `Contains` değil **`StartsWith("Deneme")`** kullan.

---

## 6. Unutulmaması Gereken LINQ Kod Kalıpları

### Kalıp 1 — Filtrele + Sırala + İstenen Kolonları Listele
```csharp
var liste = db.Tablo
    .Where(x => x.GeriDonusturulebilir == true)
    .OrderBy(x => x.Fiyat) // azalan için: OrderByDescending
    .Select(x => new { x.Ad, x.Fiyat })
    .ToList();

foreach (var item in liste)
{
    Console.WriteLine(item.Ad + " - " + item.Fiyat);
}
```

### Kalıp 2 — Filtrele + En Pahalı / En Eski İlk N Kayıt (`Take`)
```csharp
// Örnek 1: Ücreti 500 ve üzeri en pahalı 3 kayıt
var enPahali3 = db.Tablo
    .Where(x => x.Ucret >= 500)
    .OrderByDescending(x => x.Ucret)
    .Take(3)
    .Select(x => new { x.Ad, x.Ucret })
    .ToList();

// Örnek 2: Geri dönüştürülemeyen en eski 3 kayıt
var enEski3 = db.Tablo
    .Where(x => x.GeriDonusumlu == false)
    .OrderBy(x => x.SonKullanmaTarihi)
    .Take(3)
    .Select(x => new { x.Ad, x.SonKullanmaTarihi })
    .ToList();
```

### Kalıp 3 — Çarpımların Toplamı (`Sum` ile hesap)
```csharp
var toplamDeger = db.Tablo
    .Where(x => x.Fiyat > 500)
    .Sum(x => x.Adet * x.Fiyat);

Console.WriteLine("Toplam stok değeri: " + toplamDeger);
```

### Kalıp 4 — Sıralayıp İlk N Kaydın Ortalaması veya Toplamı
```csharp
// En büyük 3 aracın ortalama model yılı
var ortYil = db.Tablo
    .OrderByDescending(x => x.Buyukluk)
    .Take(3)
    .Average(x => x.ModelYili);

// En çok sorulu 5 sınavın toplam ücreti
var toplamUcret = db.Tablo
    .OrderByDescending(x => x.SoruSayisi)
    .Take(5)
    .Sum(x => x.Ucret);
```

### Kalıp 5 — Metin Başlangıcı (`StartsWith`)
```csharp
var ortSoru = db.Tablo
    .Where(x => x.SinavAdi.StartsWith("Deneme"))
    .Average(x => x.SoruSayisi);
```

### Kalıp 6 — Boş (`NULL`) Kontrolü
```csharp
var sktBos = db.Tablo
    .Where(x => x.SonKullanmaTarihi == null)
    .OrderBy(x => x.Adet)
    .Select(x => new { x.Ad, x.Adet })
    .ToList();
```

### Kalıp 7 — Tek Tarih ve Tarih Aralığı (Dahil)
```csharp
// 01.01.2025'ten önce
DateTime sinir = new DateTime(2025, 1, 1);
var toplam = db.Tablo
    .Where(x => x.SonKullanmaTarihi < sinir)
    .Sum(x => x.Adet);

// 01.01.2025 ile 30.06.2025 (dahil) arası
DateTime baslangic = new DateTime(2025, 1, 1);
DateTime bitis = new DateTime(2025, 6, 30);
var aralik = db.Tablo
    .Where(x => x.SinavTarihi >= baslangic && x.SinavTarihi <= bitis)
    .OrderBy(x => x.SinavTarihi)
    .Select(x => new { x.SinavAdi, x.SinavTarihi })
    .ToList();
```

### Kalıp 8 — Belirli Bir Yıl İçinde (`Year`)
```csharp
// Kısa ve hatasız yöntem:
var toplamSure = db.Tablo
    .Where(x => x.SinavTarihi.Year == 2024)
    .Sum(x => x.Sure);

// Alternatif (aralık ile):
var toplamSure2 = db.Tablo
    .Where(x => x.SinavTarihi >= new DateTime(2024, 1, 1) && x.SinavTarihi <= new DateTime(2024, 12, 31))
    .Sum(x => x.Sure);
```

### Kalıp 9 — İki Koşullu Filtre (`&&`)
```csharp
DateTime tarih = new DateTime(2026, 1, 1);
var urunler = db.Tablo
    .Where(x => x.SonKullanmaTarihi >= tarih && x.Adet > 300)
    .OrderByDescending(x => x.Adet)
    .Select(x => new { x.Ad, x.Adet })
    .ToList();
```

---

## 7. 10 Veritabanının Hızlı Mantık Haritası

| Veritabanı | Soru 1 (15 Puan) — LINQ Zinciri | Soru 2 (10 Puan) — LINQ Zinciri |
| :--- | :--- | :--- |
| **BelediyeDB** | `Where(Yil > 2018)` → `OrderByDescending(Yil)` → `Select(Marka, Model)` | `OrderByDescending(Buyukluk)` → `Take(3)` → `Average(Yil)` |
| **BisikletciDB** | `Where(GeriDonusum == true)` → `OrderBy(Fiyat)` → `Select(Ad, Fiyat)` | `Where(Fiyat > 500)` → `Sum(Adet * Fiyat)` |
| **DershaneDB** | `Where(Ucret >= 500)` → `OrderByDescending(Ucret)` → `Take(3)` → `Select(Ad, Ucret)` | `Where(Ad.StartsWith("Deneme"))` → `Average(SoruSayisi)` |
| **KirtasiyeDB** | `Where(Adet > 500)` → `OrderByDescending(Adet)` → `Select(Ad, Adet)` | `Where(SKT < 2025-01-01)` → `Sum(Adet)` |
| **KlimaSistemleriDB** | `Where(SKT == null)` → `OrderBy(Adet)` → `Select(Ad, Adet)` | `Where(GeriDonusum == true)` → `Average(Adet)` |
| **KutuphaneDB** | `Where(Tarih >= 2025-01-01 && Tarih <= 2025-06-30)` → `OrderBy(Tarih)` → `Select(Ad, Tarih)` | `OrderByDescending(SoruSayisi)` → `Take(5)` → `Sum(Ucret)` |
| **MarketDB** | `Where(SKT >= 2026-01-01 && Adet > 300)` → `OrderByDescending(Adet)` → `Select(Ad, Adet)` | `Where(GeriDonusum == false)` → `Average(Adet)` |
| **OkulDB** | `Where(SoruSayisi > 30)` → `OrderByDescending(SoruSayisi)` → `Select(Ad, SoruSayisi)` | `Where(Tarih.Year == 2024)` → `Sum(Sure)` |
| **OtoYedekParcaDB** | `Where(Adet < 100)` → `OrderBy(Adet)` → `Select(Ad, Adet)` | `OrderByDescending(Adet)` → `Take(3)` → `Average(Adet)` |
| **RestoranDB** | `Where(GeriDonusum == false)` → `OrderBy(SKT)` → `Take(3)` → `Select(Ad, SKT)` | `Where(GeriDonusum == true)` → `Sum(Adet)` |

---

## 8. Teslim Etmeden Önce 30 Saniyelik Son Kontrol

- [ ] SQL kullanıcısı **`ogr_`** ile başlıyor mu ve şifresini not ettim mi?
- [ ] Kullanıcı tablosunda kendi adım ve soyadım **C# koduyla eklenmiş** ve tek kayıt olarak duruyor mu?
- [ ] Soru 1 ve Soru 2'de `>` / `>=`, `<` / `<=` ve `OrderBy` / `OrderByDescending` soru metniyle birebir uyuşuyor mu?
- [ ] Doğru kolon üzerinde `Select` / `Sum` / `Average` uyguladım mı?
- [ ] Programı çalıştırdığımda iki sorunun sonucu da ekranda hatasız görünüyor mu?
