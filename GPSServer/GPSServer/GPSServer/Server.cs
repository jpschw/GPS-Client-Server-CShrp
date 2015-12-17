using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GPSServer
{
    public partial class Server : Form
    {
        public static bool debug = true;

        /* List of connected clients  */
        ConcurrentDictionary<string, Client> clients = new ConcurrentDictionary<string, Client>();

        /* Listens for TCP connections  */
        private TcpListener tcpListener;

        /* Name of connected client to keep map focus on */
        private string focusOn = ""; //TODO


        public Server()
        {
            InitializeComponent();
            SocketThread.RunWorkerAsync(); //Start TCP Listener Thread
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            //Add image icons for connected user listview
            listView_Users.SmallImageList = MarkerImage.getListViewIconsFromBase64();

            //Add load complete event to web view
            mapBrowser.DocumentCompleted +=new WebBrowserDocumentCompletedEventHandler(PageLoaded);

            //Set webview content to map.html
            mapBrowser.DocumentText = Properties.Resources.map;

            //Suppress javascript error popups
            if(!debug) mapBrowser.ScriptErrorsSuppressed = true;
        }


        /*
         * Wait for incoming TCP requests
         * Upon request, send data to HandleClientComm()
         */
        private void SocketThread_DoWork(object sender, DoWorkEventArgs e)
        {
            tcpListener = new TcpListener(IPAddress.Any, 9050);
            tcpListener.Start();

            while (true)
            {
                //Blocks until a client connects
                TcpClient client = this.tcpListener.AcceptTcpClient();

                //Creates a thread to handle communication with the newly connected client
                Thread clientThread = new Thread(new ParameterizedThreadStart(HandleClientComm));
                clientThread.Start(client);
            }
        }


        /*
         * Webview page load complete.
         * Add external javascript include(s) to <head> tag of html file.
         */
        private void PageLoaded(object sender, WebBrowserDocumentCompletedEventArgs e)
        {
            HtmlDocument doc = mapBrowser.Document;
            HtmlElement head = doc.GetElementsByTagName("head")[0];
            HtmlElement s    = doc.CreateElement("script");

            //Add init.js script from Resources
            s.SetAttribute("text", Properties.Resources.maputils); //Add init.js script from Resources
            head.AppendChild(s);

            //Add maputils.js script from Resources (This enables labels for markers)
            s.SetAttribute("text", Properties.Resources.init);
            head.AppendChild(s);

            //Run init() method inside init.js
            mapBrowser.Document.InvokeScript("init");

            statusLabel.Text = "Map loaded. Server started.";
        }


        /*
        * Process incoming data
        */
        private void HandleClientComm(object client)
        {
            TcpClient tcpClient        = (TcpClient)client;
            NetworkStream clientStream = tcpClient.GetStream();
            Client newClient           = null;

            byte[] message             = new byte[4096];
            int bytesRead;

            while (true)
            {
                bytesRead = 0;
                try
                {
                    //Blocks until a client sends a message
                    bytesRead = clientStream.Read(message, 0, 4096);
                }
                catch
                {
                    //Client has either disconnected or a socket error has occurred
                    //Break out of while loop and remove user
                    break;
                }

                if (bytesRead == 0) //The client has disconnected from the server
                {
                    //Break out of while loop and remove user
                    break;
                }

                ASCIIEncoding encoder = new ASCIIEncoding();
                string incomingData = encoder.GetString(message, 0, bytesRead);

                //Test if it's a handshake
                if (new Regex("^GET").IsMatch(incomingData))
                {
                    //Prepare handshake response
                    Byte[] response = DataFrame.prepareHandshakeResponse(incomingData);

                    //Send handshake reponse
                    send(clientStream, response);

                    //Add client to client list
                    newClient = new Client();
                    newClient.socket = tcpClient;
                    newClient.clientIP = tcpClient.Client.RemoteEndPoint.ToString();
                    
                    clients.TryAdd(newClient.clientIP, newClient);

                    continue;
                }

                //By this point, we know it's not a handshake so it must be a data frame
                //Decode the data and process it
                string data = DataFrame.decodeFrame(message);

                //Parse incoming data
                MatchCollection parsedData = parseJSON(data);

                //Select values from parsed data
                try
                {
                    string lat  = parsedData[1].ToString();
                    string lng  = parsedData[3].ToString();
                    string name = parsedData[5].ToString();

                    //Add marker to map
                    addMapMarker(lat, lng, name);

                    //Add client to UI listbox
                    if (newClient.clientName == null)
                    {
                        newClient.clientName = parsedData[5].ToString();
                        addUserToListBox(newClient.clientName);
                    }
                }
                catch (Exception e)
                {
                    //If an exception occurred here, it means there was a problem
                    //parsing incoming data from the user, so ignore it.
                    if (debug) System.Console.WriteLine(e.StackTrace);
                }
            }

            //User has disconnected. Remove him/her.
            removeClient(tcpClient);

            tcpClient.Close();    
        }
        
        /*
        * Adds a marker to the map
        */
        public void addMapMarker(string lat, string lng, string name)
        {
            mapBrowser.Invoke((Action)delegate
            {
                if (debug) System.Console.WriteLine("Adding map marker.");
                mapBrowser.Document.InvokeScript("placeMarker", new Object[] { lat, lng, name, MarkerImage.getFlag() });
            });
        }


        /*
         * Removes a marker from the map.
         * 
         */
        public void removeMapMarker(string name)
        {
            mapBrowser.Invoke((Action)delegate
            {
                if (debug) System.Console.WriteLine("Removing marker from map.");
                mapBrowser.Document.InvokeScript("removeMarker", new Object[] { name });
            });
        }


        /*
         * Parse values from data
         * Looks for numbers and characters
         * Valid:
         *    -89.59235
         *    123.5555
         *    Doug
         * Invalid:
         *    D oug6
         *    D'oug
         */
        private MatchCollection parseJSON(string data)
        {
            string pattern = @"(-*\d+.?\d+)|([A-Za-z]+)";
            return Regex.Matches(data, pattern);
        }


        /*
         * Remove client from server
         */
        private void removeClient(TcpClient tcpClient)
        {
            //Remove disconnected user
            foreach (var entry in clients)
            {
                if (entry.Value.socket == tcpClient)
                {
                    //Remove marker from map
                    removeMapMarker(entry.Value.clientName);

                    //Remove from connected client list
                    Client dummyClient;
                    clients.TryRemove(entry.Key, out dummyClient);

                    //Remove from ui
                    removeUserFromListBox(entry.Value.clientName);

                    if (debug) System.Console.WriteLine("User disconnected: " + entry.Value.clientName);
                }
            }
        }


        /*
         * Add user to UI listbox.
         */
        private void addUserToListBox(string userName)
        {
            if(debug) System.Console.Write("Adding user to UI listbox.");
            listView_Users.Invoke((Action)delegate
            {
                // add an item
                var listViewItem = listView_Users.Items.Add(userName);
                // and tell the item which image to use
                listViewItem.ImageKey = MarkerImage.currentFlag.ToString();
            });
        }


        /*
         * Remove user from UI listbox.
         */
        private void removeUserFromListBox(string userName)
        {
            if (debug) System.Console.WriteLine("Removing user from ui listbox");
            statusLabel.Text = "Client disconnected: " + userName;
            try
            {
                listView_Users.Invoke((Action)delegate
                {
                    for (int i = 0; i < listView_Users.Items.Count; i++)
                    {
                        if (listView_Users.Items[i].Text == userName)
                        {
                            listView_Users.Items.Remove(listView_Users.Items[i]);
                        }
                    }
                });
            }
            catch (Exception e)
            {
                  if (debug) System.Console.WriteLine(e.StackTrace);
            }
        }


        /*
         * Sends data to a connected client
         */
        private void send(NetworkStream clientStream, byte[] data)
        {
            clientStream.Write(data, 0, data.Length);
        }


        private void optionsToolStripMenuItem_Settings_Click(object sender, EventArgs e)
        {
            panel_Settings.Visible = !panel_Settings.Visible;
        }

        private void button_MinMaxSidebar_Click(object sender, EventArgs e)
        {
            if (button_MinMaxSidebar.Text == ">")
            {
                panel_Main.Width    = 985;
                mapBrowser.Width    = 985;
                panel_SideBar.Width = 30;
                panel_SideBar.Left  = 985;
                button_MinMaxSidebar.Text = "<";
            }
            else
            {
                panel_Main.Width    = 834;
                mapBrowser.Width    = 832;
                panel_SideBar.Width = 177;
                panel_SideBar.Left  = 836;
                button_MinMaxSidebar.Text = ">";
            }
        }

        private void button_CloseSettings_Click(object sender, EventArgs e)
        {
            panel_Settings.Visible = !panel_Settings.Visible;
        }

        private void listView_Users_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                contextMenuStrip_Users.Show(listView_Users, e.X, e.Y);
        }

        private void focusOn_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listView_Users.SelectedItems.Count == 1)
                focusOn = listView_Users.SelectedItems.ToString();
        }


    }
}
