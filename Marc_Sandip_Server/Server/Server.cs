// NumGuess Server Application
// Simple TCP server that plays a number guessing game with one client.
// Authors:  Sandip Bohara Chhetri / Marc Hannah

using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Text;
using test;

namespace Server
{
    public partial class Form1 : Form
    {
        // Socket used to wait for a client connection
        private Socket? listenerSocket;

        // Socket used once a client connects
        private Socket? clientSocket;

        // Controls whether the server keeps running
        private bool running = false;

        // Random number generator for the game
        private readonly Random rand = new Random();

        // The number the client is trying to guess
        private int secretNumber = 0;

        public Form1()
        {
            InitializeComponent();
        }

        // When the form loads, start the server automatically
        private async void Form1_Load(object sender, EventArgs e)
        {
            await StartListeningAsync();
        }

        // Sets up the server and waits for a connection
        private async Task StartListeningAsync()
        {
            try
            {
                // Create a TCP socket
                listenerSocket = new Socket(AddressFamily.InterNetwork,
                                            SocketType.Stream,
                                            ProtocolType.Tcp);

                // Bind it to port 1666 on this machine
                listenerSocket.Bind(new IPEndPoint(IPAddress.Any, 1666));

                // Start listening (only allowing one client at a time)
                listenerSocket.Listen(1);

                Log("Listening on port 1666...");
                running = true;

                while (running)
                {
                    // Wait for a client to connect
                    clientSocket = await listenerSocket.AcceptAsync();
                    Log($"Client connected: {clientSocket.RemoteEndPoint}");

                    // This server handles one client at a time
                    listenerSocket.Close();
                    listenerSocket = null;

                    // Start the guessing game
                    StartNewGame();

                    // Handle all communication with this client
                    await HandleClientAsync(clientSocket);

                    break;
                }
            }
            catch (SocketException ex)
            {
                // If binding fails (like port already in use), retry after a delay
                Log($"Bind error: {ex.Message}");
                Log("Retrying in 3 seconds...");
                await Task.Delay(3000);

                if (!running) return;

                await StartListeningAsync();
            }
        }

        // Handles receiving guesses from the client
        private async Task HandleClientAsync(Socket socket)
        {
            byte[] buffer = new byte[1024];

            try
            {
                while (socket.Connected)
                {
                    int bytes = await socket.ReceiveAsync(buffer, SocketFlags.None);

                    // If no bytes were received, the client disconnected
                    if (bytes <= 0)
                        break;

                    // Convert received bytes into text
                    string message = Encoding.UTF8.GetString(buffer, 0, bytes).Trim();

                    // Each message is separated by a newline
                    foreach (string line in message.Split('\n',
                             StringSplitOptions.RemoveEmptyEntries))
                    {
                        await ProcessGuessAsync(line, socket);
                    }
                }
            }
            catch (Exception ex)
            {
                Log($"Client error: {ex.Message}");
            }
            finally
            {
                socket.Close();
                Log("Client disconnected.");

                // After the client leaves, restart the server
                await RestartListenerAsync();
            }
        }

        // Checks the guess and sends back a response
        private async Task ProcessGuessAsync(string json, Socket socket)
        {
            try
            {
                // Convert JSON into a Message1 object
                var guessMsg = JsonSerializer.Deserialize<Message1>(json);
                if (guessMsg == null) return;

                int guess = guessMsg.guessOrResult;
                Log($"Received guess: {guess}");

                if (guess == secretNumber)
                {
                    // 0 means correct
                    await SendResponseAsync(socket, new Message1(0));
                    Log("Client guessed correctly!");

                    if (chkDisconnectOnWin.Checked)
                    {
                        try { clientSocket?.Close(); } catch { }
                        await StartListeningAsync();
                    }
                    else
                    {
                        // Start a new round without disconnecting
                        StartNewGame();
                    }
                }
                else if (guess < secretNumber)
                {
                    // -1 means too low
                    await SendResponseAsync(socket, new Message1(-1));
                    Log("Too low.");
                }
                else
                {
                    // 1 means too high
                    await SendResponseAsync(socket, new Message1(1));
                    Log("Too high.");
                }
            }
            catch (Exception ex)
            {
                Log($"Bad message: {ex.Message}");
            }
        }

        // Sends a JSON response back to the client
        private async Task SendResponseAsync(Socket socket, Message1 response)
        {
            try
            {
                string json = JsonSerializer.Serialize(response) + "\n";
                byte[] data = Encoding.UTF8.GetBytes(json);

                await socket.SendAsync(data, SocketFlags.None);
            }
            catch (Exception ex)
            {
                Log($"Send failed: {ex.Message}");
            }
        }

        // Starts listening again after a client disconnects
        private async Task RestartListenerAsync()
        {
            Log("Restarting listener...");
            await StartListeningAsync();
        }

        // Picks a new number between 0 and 1000
        private void StartNewGame()
        {
            secretNumber = rand.Next(0, 1001);

            Log($"New secret number: {secretNumber}");

            // Displayed on the form for testing
            if (UI_NumberLbl != null)
                UI_NumberLbl.Text = $"{secretNumber}";
        }

        // Adds text to the ListBox safely from any thread
        private void Log(string text)
        {
            if (InvokeRequired)
            {
                Invoke(() => Log(text));
                return;
            }

            txtMessages.Items.Add(text);
            txtMessages.TopIndex = txtMessages.Items.Count - 1;
        }

        // Cleanly close sockets when the form closes
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            running = false;

            try { clientSocket?.Shutdown(SocketShutdown.Both); } catch { }
            try { clientSocket?.Close(); } catch { }
            try { listenerSocket?.Close(); } catch { }
        }
    }
}