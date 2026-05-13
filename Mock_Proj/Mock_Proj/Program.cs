//using Mock_Proj;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
// 1. DODAJ TO (zamiast lub obok AddOpenApi):
builder.Services.AddSwaggerGen(); 

//builder.Services.AddScoped<IVendorRepository, VendorRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // 2. DODAJ TE DWIE LINIIKI TUTAJ:
    app.UseSwagger();
    app.UseSwaggerUI();
    
    // To możesz zostawić lub usunąć, nie przeszkadza:
    app.MapOpenApi(); 
}

// Opcjonalnie: Zakomentuj to, jeśli masz błędy z certyfikatem (SSL) w przeglądarce
// app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();
app.Run();