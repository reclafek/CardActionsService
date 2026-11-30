using CardActionsService.Exceptions;
using CardActionsService.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.SuppressModelStateInvalidFilter = true;
        options.DisableImplicitFromServicesParameters = true;
    })    
    .AddJsonOptions(options => //endpointy zwrócą stringi z enum zamiast wartości liczbowych, co ułatwia czytelność i zgodność z dokumentacją API
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter()));
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SupportNonNullableReferenceTypes();
});

//rejestracja poprzez extensions Services serwisów w kontenerze DI, które mają zakres (scoped) i będą tworzone na żądanie dla każdego żądania HTTP.
builder.Services.AddScopedServices();
//rejestracja poprzez extensions Services strategii akcji kart w kontenerze DI, które mogą być używane przez serwis CardService do określania dostępnych akcji dla karty.
builder.Services.AddCardActionStrategies(builder.Configuration);

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
//zarejestrowanie usługi IProblemDetailsService, która pozwala middleware generować odpowiedzi w formacie Problem Details dla nieobsłużonych wyjątków.
builder.Services.AddProblemDetails(); 

var app = builder.Build();

/*komentuję bo używam AddProblemDetails(), który obsługuje wyjątki i zwraca odpowiedź w formacie RFC 7807
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(new
        {
            error = "An unexpected server error occurred."
        });
    });
});*/

app.UseExceptionHandler();//przechwytuje nieobsłużone wyjątki i korzysta z tej usługi do wygenerowania odpowiedzi błędu.

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

//poniższe niepotrzebne bo nie ma w naszym serwisie użycia [Authorize] ani JWT Bearer Authentication, ale zostawiam na przyszłość jakbyśmy chcieli dodać autoryzację
//app.UseAuthentication()
//app.UseAuthorization(); 

app.MapControllers();

app.Run();
