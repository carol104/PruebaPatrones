using examen_software_Canizares_Riofrio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examen_software_Canizares_Riofrio.Classes.RC_Notifiers
{
    // Principio 1 Single Responsibility:
    // Cada clase solo envía notificaciones por un canal específico.
    // En este caso por WhatsApp.
    public class RC_WhatsAppNotifier : RC_INotifier
    {
        public void SendNotification(string message)
        {
            Console.WriteLine($"Enviando notificación a WhatsApp: {message}");
        }
    }
}
