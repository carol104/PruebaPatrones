using examen_software_Canizares_Riofrio.Classes.RC_Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examen_software_Canizares_Riofrio.Classes.RC_Processing
{
    public class RC_PaymentRunner
    {
        private readonly RC_PaymentService[] _services;
        private readonly string[] _users;
        private readonly decimal[] _mounts;
        // Principio 1 Single Responsibility:
        // Esta clase solo se encarga de ejecutar y mostrar los pagos.
        public RC_PaymentRunner(RC_PaymentService[] services , string[] users, decimal[] mounts)
        {
            _services = services;
            _users = users;
            _mounts = mounts;
        }

        public void Run()
        {
            for (int i = 0; i < _services.Length; i++)
            {
                Console.WriteLine($"\n----- Procesando pago para {_users[i]} -----");
                _services[i].ExecutePayment(_mounts[i]);
            }

            Console.WriteLine("\n------- FIN DEL PROCESAMIENTO -------");
        }
    }
}
