using examen_software_Canizares_Riofrio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examen_software_Canizares_Riofrio.Classes
{
    public class RC_CardPayment : RC_IPaymentProcessor
    {
        // Principio 1 Single Responsibility:
        // Cada clase tiene una sola responsabilidad, que es procesar un tipo de pago específico.
        // En este caso pago con tarjeta de crédito.
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"[Tarjeta] Pago procesado por ${amount}");
        }
    }
}
