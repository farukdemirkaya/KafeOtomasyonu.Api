var builder = WebApplication.CreateBuilder(args);

// Controller sınıflarını kullanacağımızı söylüyoruz
builder.Services.AddControllers();

var app = builder.Build();

// Gelen isteği, adresine göre doğru controller metoduna gönderir
app.MapControllers();

app.Run();
