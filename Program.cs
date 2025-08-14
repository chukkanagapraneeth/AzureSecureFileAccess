
using AzureBlobStorage.Services;

namespace AzureBlobStorage
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddSingleton<AzureBlobService>();
            builder.Services.AddSingleton<ImageService>();

            //KeyVaultData
            string? clientId = builder.Configuration["AzureKeyVault:AppId"];
            string? clientSecret = builder.Configuration["AzureKeyVault:AppSecret"];
            string? tenantId = builder.Configuration["AzureKeyVault:TenantId"];
            string? keyVaultUri = builder.Configuration["AzureKeyVault:KeyVaultUri"];

            builder.Services.AddSingleton(new KeyVaultService(clientId, clientSecret, tenantId, keyVaultUri));




            builder.Services.AddCors((options) =>
            {
                options.AddPolicy("AllowAll", (corsBuilder) =>
                {
                    corsBuilder.AllowAnyHeader().AllowAnyOrigin().AllowAnyMethod();
                });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors("AllowAll");

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
