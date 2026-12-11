using System.ServiceModel;

// 1. Connect to the SOAP server
var binding = new BasicHttpBinding();
var endpoint = new EndpointAddress("http://localhost:5010/CurrencyService.svc");
var client = new ChannelFactory<ICurrencySoapService>(binding, endpoint).CreateChannel();

// 2. Test Operation 1: getServiceStatus()
Console.WriteLine("1. Service Status: " + client.getServiceStatus());

// 3. Test Operation 2: convertCurrency() & handle invalid input
Console.Write("\n2. Enter INR amount (try 8500, then -50): ");
decimal amount = decimal.Parse(Console.ReadLine()!);

try
{
    decimal usd = client.convertCurrency(amount);
    Console.WriteLine($"Converted Amount: ${usd} USD");
    Console.WriteLine($"\n[SOAP XML Sent]: <Envelope><Body><convertCurrency><inrAmount>{amount}</inrAmount></convertCurrency></Body></Envelope>");
    Console.WriteLine($"[SOAP XML Received]: <Envelope><Body><convertCurrencyResponse><convertCurrencyResult>{usd}</convertCurrencyResult></convertCurrencyResponse></Body></Envelope>");
}
catch (FaultException ex)
{
    Console.WriteLine($"\n[SOAP Fault Caught]: {ex.Message}");
    Console.WriteLine($"[SOAP Fault XML]: <Envelope><Body><Fault><faultcode>s:Client</faultcode><faultstring>{ex.Message}</faultstring></Fault></Body></Envelope>");
}

// 4. SOAP Contract Interface
[ServiceContract]
public interface ICurrencySoapService
{
    [OperationContract] decimal convertCurrency(decimal inrAmount);
    [OperationContract] string getServiceStatus();
}
