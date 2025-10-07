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
            decimal[] mounts = { 100.50m, 250.00m, 75.25m };
            string[] users = { "Carlos", "Juan", "Alan" };

            RC_PaymentService[] paymentServices = 
            {
            new RC_PaymentService(new RC_CardPayment(), new RC_EmailNotifier()),
            new RC_PaymentService(new RC_BankTransferPayment(), new RC_SMSNotifier()),
            new RC_PaymentService(new RC_CashPayment(), new RC_WhatsAppNotifier())
            };

           
            RC_PaymentRunner runner = new RC_PaymentRunner(paymentServices, users, mounts);
            runner.Run();
        }
    }
}



