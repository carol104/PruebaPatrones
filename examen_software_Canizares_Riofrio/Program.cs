using examen_software_Canizares_Riofrio.Classes;
using examen_software_Canizares_Riofrio.Classes.RC_Notifiers;
using examen_software_Canizares_Riofrio.Classes.RC_Processing;
using examen_software_Canizares_Riofrio.Classes.RC_Services;

namespace examen_software_Canizares_Riofrio
{
    public class Program
    {
        static void Main(string[] args)
        {
            // Datos iniciales internos (no se ingresan por consola)
            decimal[] mounts = { 100.50m, 250.00m, 75.25m };
            string[] usuarios = { "Carlos", "María", "Lucía" };

            // Principio O (Open/Closed):
            // Podemos combinar diferentes tipos de pago y notificación sin modificar el código existente.
            RC_PaymentService[] servicios = new RC_PaymentService[]
            {
            new RC_PaymentService(new RC_CardPayment(), new RC_EmailNotifier()),
            new RC_PaymentService(new RC_BankTransferPayment(), new RC_SMSNotifier()),
            new RC_PaymentService(new RC_CashPayment(), new RC_WhatsAppNotifier())
            };

            RC_PaymentRunner runner = new RC_PaymentRunner(servicios, usuarios, montos);
            runner.Run();
        }
    }
}



