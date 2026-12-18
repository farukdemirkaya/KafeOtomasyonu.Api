namespace KafeOtomasyonu.Api.Models;

// Sistemdeki ürün
public record Urun(int Id, string Ad, decimal Fiyat);

// Yeni ürün eklerken istemciden gelen bilgiler (Id yok, onu biz veriyoruz)
public record UrunEkleIstegi(string Ad, decimal Fiyat);
