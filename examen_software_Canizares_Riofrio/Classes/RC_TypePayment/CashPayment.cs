using examen_software_Canizares_Riofrio.Interfaces;

namespace examen_software_Canizares_Riofrio.Classes
{
    public class RC_CashPayment : RC_IPaymentProcessor
    {
        // Principio 1 Single Responsibility:
        // Cada clase tiene una sola responsabilidad, que es procesar un tipo de pago específico
        // En este caso pago por efectivo
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"[Efectivo] Pago procesado por ${amount}");
        }
    }
}
