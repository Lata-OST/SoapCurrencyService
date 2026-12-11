using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;

var builder = WebApplication.CreateBuilder(args);

// 1. Enable SOAP and WSDL metadata services
builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();

var app = builder.Build();

// 2. Configure the SOAP endpoint (/CurrencyService.svc) and publish ?wsdl
app.UseServiceModel(serviceBuilder =>
{
    serviceBuilder.AddService<CurrencySoapService>();
    serviceBuilder.AddServiceEndpoint<CurrencySoapService, ICurrencySoapService>(
        new BasicHttpBinding(), "/CurrencyService.svc");

    var metadata = app.Services.GetRequiredService<ServiceMetadataBehavior>();
    metadata.HttpGetEnabled = true;
});

// Support cloud port (Render) if deployed online
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(port))
{
    app.Urls.Add($"http://0.0.0.0:{port}");
}

app.Run();

// ====================================================
// 3. SOAP CONTRACT (Defines public operations in WSDL)
// ====================================================
[ServiceContract]
public interface ICurrencySoapService
{
    [OperationContract]
    decimal convertCurrency(decimal inrAmount);

    [OperationContract]
    string getServiceStatus();
}

// ====================================================
// 4. SOAP SERVICE LOGIC (Actual working code)
// ====================================================
public class CurrencySoapService : ICurrencySoapService
{
    // Operation 1: Convert INR to USD
    public decimal convertCurrency(decimal inrAmount)
    {
        // Validate parameter and return a SOAP Fault if invalid
        if (inrAmount <= 0)
        {
            throw new FaultException("Invalid parameter: Amount must be greater than zero.");
        }

        decimal exchangeRate = 85.00m; // 1 USD = 85 INR
        return Math.Round(inrAmount / exchangeRate, 2);
    }

    // Operation 2: Service health check
    public string getServiceStatus()
    {
        return "ACTIVE: Currency SOAP Service is running properly.";
    }
}
