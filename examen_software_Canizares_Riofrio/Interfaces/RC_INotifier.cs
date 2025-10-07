using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examen_software_Canizares_Riofrio.Interfaces
{
    // Principio 4 Interface Segregation:
    // Se crean interfaces específicas para que cada clase implemente solo lo que necesita.
    // En este caso una interfaz para las notificaciones
    internal interface RC_INotifier
    {
        void SendNotification(string message);
    }
}
