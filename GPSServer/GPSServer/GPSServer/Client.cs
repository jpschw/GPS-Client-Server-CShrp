using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace GPSServer
{
    class Client
    {
        public TcpClient socket = null;

        public string clientName = null;

        public string clientIP = null;
        
        public string lastLat, lastLng;
    }
}
