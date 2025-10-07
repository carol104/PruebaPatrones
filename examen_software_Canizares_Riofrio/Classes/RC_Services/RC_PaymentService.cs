using examen_software_Canizares_Riofrio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examen_software_Canizares_Riofrio.Classes.RC_Services
{
    public class RC_PaymentService
    {

        // Clase principal
        // Principio 5 Dependency Inversion:
        // Esta clase depende de abstracciones o interfaces y no de clases concretas.
        // Principio 1 (Open/Closed):
        // Clase abierta a extensión pero no a modificaciones
        // Se puede agregar nuevos tipos de pagos o notificaciones sin modificar esta clase.
        
            private readonly RC_IPaymentProcessor _paymentProcessor;
            private readonly RC_INotifier _notifier;

            // Inyección de dependencias (Dependency Injection):
            // Se inyectan las interfaces por el constructor.
            public RC_PaymentService(RC_IPaymentProcessor paymentProcessor, RC_INotifier notifier)
            {
                _paymentProcessor = paymentProcessor;
                _notifier = notifier;
            }

            public void ExecutePayment(decimal amount)
            {
            // Principio 3 Liskov Substitution:
            // Cualquier clase que implemente RC_IPaymentProcessor o RC_INotifier
            // puede reemplazarse sin afectar el funcionamiento.
            _paymentProcessor.ProcessPayment(amount);
                _notifier.SendNotification($"Pago de ${amount} procesado correctamente.");
            }
        }

    }

