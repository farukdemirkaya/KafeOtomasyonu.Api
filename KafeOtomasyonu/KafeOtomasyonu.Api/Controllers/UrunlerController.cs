using KafeOtomasyonu.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace KafeOtomasyonu.Api.Controllers;

[ApiController]
[Route("urunler")]
public class UrunlerController : ControllerBase
{
    // Geçici liste: program kapanınca sıfırlanır. Veritabanı dersinde kalkacak.
    private static readonly List<Urun> _urunler =
    [
        new Urun(1, "Latte", 85),
        new Urun(2, "Cappuccino", 90),
        new Urun(3, "Espresso", 75)
    ];

    // GET /urunler
    [HttpGet]
    public ActionResult<List<Urun>> HepsiniGetir()
    {
        return Ok(_urunler);
    }

    // GET /urunler/2
    [HttpGet("{id}")]
    public ActionResult<Urun> BirTaneGetir(int id)
    {
        var urun = _urunler.FirstOrDefault(u => u.Id == id);

        if (urun is null)
            return NotFound();

        return Ok(urun);
    }

    // POST /urunler
    [HttpPost]
    public ActionResult<Urun> Ekle(UrunEkleIstegi istek)
    {
        var yeniId = _urunler.Max(u => u.Id) + 1;
        var urun = new Urun(yeniId, istek.Ad, istek.Fiyat);

        _urunler.Add(urun);

        return CreatedAtAction(nameof(BirTaneGetir), new { id = urun.Id }, urun);
    }
}
