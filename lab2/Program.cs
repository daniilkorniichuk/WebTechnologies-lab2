using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.ListenAnyIP(5001, listenOptions =>
    {
        listenOptions.UseHttps(httpsOptions =>
        {
            var pemCert = X509Certificate2.CreateFromPemFile("../../cert.pem", "../../key.pem");
            
            httpsOptions.ServerCertificate = new X509Certificate2(pemCert.Export(X509ContentType.Pkcs12));
            
            httpsOptions.SslProtocols = SslProtocols.Tls12;
        });
    });
});

var app = builder.Build();

app.MapGet("/hello", () => "Hello from Korniichuk Daniil КР-32");

app.Run();