

using net_poo_DIO.models;

Iphone iphone = new Iphone("123456789", "iPhone 12", "IMEI123456789", 128);
Nokia nokia = new Nokia("987654321", "Nokia 3310", "IMEI987654321", 16);

Console.WriteLine($"Número do iPhone: {iphone.numero}");
Console.WriteLine($"Modelo do iPhone: {iphone.modelo}");
Console.WriteLine($"IMEI do iPhone: {iphone.imei}");
Console.WriteLine($"Memória do iPhone: {iphone.memoria} GB");
Console.WriteLine($"Número do Nokia: {nokia.numero}");
Console.WriteLine($"Modelo do Nokia: {nokia.modelo}");
Console.WriteLine($"IMEI do Nokia: {nokia.imei}");
Console.WriteLine($"Memória do Nokia: {nokia.memoria} GB");
iphone.Ligar();
nokia.ReceberLigacao();
iphone.InstalarAplicativo("WhatsApp");
nokia.InstalarAplicativo("Snake");

