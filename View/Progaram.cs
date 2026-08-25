using Microsoft.IdentityModel.Protocols;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Topics.Controller;

namespace Topics.View
{
    internal class Progaram
    {
        public static StorageManager storagemanager;
        public static ConsoleView;
        static void Main(string[] args)
        {
            string connectionString = "Data Source=DESKTOP-0F7J9G3;Initial Catalog=Topics;Integrated Security=True";
            storagemanager = new StorageManager(connectionString);

            
            
        }
       
        

    }
}
