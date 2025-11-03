// Define que este é um WebApplication
var builder = WebApplication.CreateBuilder(args);

// Adiciona serviços de API (como o Swagger, para documentação)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configura o pipeline de HTTP
if (app.Environment.IsDevelopment())
{
    // Habilita o Swagger UI só em modo de desenvolvimento
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// --- NOSSOS ENDPOINTS ---

// Endpoint 1: Raiz
app.MapGet("/", () => "API da DIO - AZ-204. Deploy na Prática!");

// Endpoint 2: Um endpoint de "health check"
app.MapGet("/health", () => new { 
    status = "healthy", 
    timestamp = DateTime.UtcNow 
}).WithName("GetHealthCheck");


// --- FIM DOS ENDPOINTS ---

// Inicia a aplicação
app.Run();