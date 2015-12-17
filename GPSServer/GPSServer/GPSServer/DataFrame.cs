using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Security.Cryptography;

namespace GPSServer
{
    class DataFrame
    {

        /*
         * Prepare SHA1 encrypted websocket handshake based on incomingdata provided by connecting client.
         */
        public static Byte[] prepareHandshakeResponse(string incomingData)
        {
            Byte[] response = Encoding.UTF8.GetBytes("HTTP/1.1 101 Switching Protocols" + Environment.NewLine
                + "Connection: Upgrade" + Environment.NewLine
                + "Upgrade: websocket" + Environment.NewLine
                + "Sec-WebSocket-Accept: " + Convert.ToBase64String(
                    SHA1.Create().ComputeHash(
                        Encoding.UTF8.GetBytes(
                            new Regex("Sec-WebSocket-Key: (.*)").Match(incomingData).Groups[1].Value.Trim() + "258EAFA5-E914-47DA-95CA-C5AB0DC85B11"
                        )
                    )
                ) + Environment.NewLine
                + Environment.NewLine);
            return response;
        }


        /*
        * Decode web socket data frame.
        */
        public static string decodeFrame(byte[] bytes)
        {
            int second = bytes[1] - 128; // AND 0111 1111
            int maskIndex = 2;
            second = second + 6;
            int bytesRec = second;

            if(Server.debug) System.Console.WriteLine("Incoming data length: " + second);

            if (second < 126)
            {
                // length fit in second byte
                maskIndex = 2;
            }
            else if (second == 126)
            {
                // next 2 bytes contain length
                maskIndex = 4;
            }
            else if (second == 127)
            {
                // next 8 bytes contain length
                maskIndex = 10;
            }
            //Get mask
            byte[] mask = { bytes[maskIndex], 
                            bytes[maskIndex+1], 
                            bytes[maskIndex+2], 
                            bytes[maskIndex+3]};
            int contentIndex = maskIndex + 4;

            //Decode data
            byte[] decoded = new byte[bytesRec - contentIndex];
            for (int i = contentIndex, k = 0; i < bytesRec; i++, k++)
            {
                //Decoded = byte XOR mask
                decoded[k] = (byte)(bytes[i] ^ mask[k % 4]);
            }

            string data = Encoding.UTF8.GetString(decoded, 0, decoded.Length);

            if (Server.debug) System.Console.WriteLine("Incoming data: " + data);

            return data;
        }
    }
}
