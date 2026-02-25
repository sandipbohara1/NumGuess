// NumGuess Client Application
// TCP client that connects to a NumGuess server and sends guesses as JSON.
// Authors:  Sandip Bohara Chhetri / Marc Hannah 

using MHannah_ConnectLib;
using System.Net.Sockets;
using generic_connection_dialog;
using System.Text;
using System.Text.Json;
using test;

namespace Marc_Sandip_Client
{
    public partial class Form1 : Form
    {
        // Main socket used once we connect to the server
        private Socket? _connectedSocket = null;

        // Used to keep the receive loop running in the background
        private volatile bool _rxRunning = false;

        // Current range the client is narrowing down based on server feedback
        private int _min = 0;
        private int _max = 1000;

        // Current guess is just whatever the trackbar is set to
        private int CurrentGuess => trackBar1.Value;

        public Form1()
        {
            InitializeComponent();
        }

        // Connect using Marc's connection library
        private async void Connect_With_Marc_Btn_Click(object sender, EventArgs e)
        {
            UI_Connect_Sandip_Btn.Enabled = false;
            Connect_With_Marc_Btn.Enabled = false;

            UI_Con_Status_Tbx.Text = "Connecting (Marc)...";

            try
            {
                // This dialog handles getting an IP/port and building the socket for us
                connnectLib connection = new connnectLib();

                // Grab the socket from the library after the dialog finishes
                _connectedSocket = connection.ActiveSocket;

                // If we didn't get a valid connected socket, bail out
                if (_connectedSocket == null || !_connectedSocket.Connected)
                {
                    Connect_With_Marc_Btn.Enabled = true;
                    UI_Connect_Sandip_Btn.Enabled = true;
                    UI_Con_Status_Tbx.Text = "Connection failed (Marc)";
                    return;
                }

                UI_Con_Status_Tbx.Text = "Connected with Marc!";
                _rxRunning = true;

                // Start listening in the background so the UI stays responsive
                _ = ReceiveLoopAsync();

                UI_GuessBtn.Enabled = true;
            }
            catch
            {
                UI_Con_Status_Tbx.Text = "Connection failed (Marc)";
                UI_Connect_Sandip_Btn.Enabled = true;
                Connect_With_Marc_Btn.Enabled = true;
            }
        }

        // Connect using Sandip's generic connection dialog
        private async void UI_Connect_Sandip_Btn_Click(object sender, EventArgs e)
        {
            UI_Connect_Sandip_Btn.Enabled = false;
            Connect_With_Marc_Btn.Enabled = false;

            UI_Con_Status_Tbx.Text = "Connecting (Sandip)...";

            try
            {
                // Show the connection dialog (IP/port entry)
                dialogWin dialog = new dialogWin();

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    Connect_With_Marc_Btn.Enabled = true;
                    UI_Connect_Sandip_Btn.Enabled = true;
                    UI_Con_Status_Tbx.Text = "Connection cancelled.";
                    return;
                }

                // Socket created by the dialog
                _connectedSocket = dialog.ConnectedSocket;

                if (_connectedSocket == null || !_connectedSocket.Connected)
                {
                    UI_Con_Status_Tbx.Text = "Connection failed (Sandip)";
                    UI_Connect_Sandip_Btn.Enabled = true;
                    Connect_With_Marc_Btn.Enabled = true;
                    return;
                }

                UI_Con_Status_Tbx.Text = "Connected with Sandip!";
                _rxRunning = true;

                _ = ReceiveLoopAsync();
                UI_GuessBtn.Enabled = true;
            }
            catch
            {
                UI_Con_Status_Tbx.Text = "Connection failed (Sandip)";
                UI_Connect_Sandip_Btn.Enabled = true;
                Connect_With_Marc_Btn.Enabled = true;
            }
        }

        // Background receive loop:
        // Keeps reading from the socket and handling server responses.
        private async Task ReceiveLoopAsync()
        {
            byte[] buffer = new byte[1024];

            while (_rxRunning && _connectedSocket != null && _connectedSocket.Connected)
            {
                try
                {
                    int received = await _connectedSocket.ReceiveAsync(buffer, SocketFlags.None);

                    // 0 bytes means the server closed the connection
                    if (received <= 0)
                    {
                        UI_Con_Status_Tbx.Text = "Server disconnected.";
                        UI_Connect_Sandip_Btn.Enabled = true;
                        Connect_With_Marc_Btn.Enabled = true;
                        break;
                    }

                    // Convert bytes to text
                    string msg = Encoding.UTF8.GetString(buffer, 0, received).Trim();

                    // Messages are newline-delimited JSON, so split them up
                    foreach (string line in msg.Split('\n', StringSplitOptions.RemoveEmptyEntries))
                    {
                        HandleServerMessage(line);
                    }
                }
                catch
                {
                    UI_Con_Status_Tbx.Text = "Receive error.";
                    break;
                }
            }

            _rxRunning = false;
            UI_GuessBtn.Enabled = false;
        }

        // Takes a JSON response from the server and runs the game logic
        private void HandleServerMessage(string json)
        {
            try
            {
                // Server sends back Message1 where guessOrResult is:
                // -1 = too low, 1 = too high, 0 = correct
                var response = JsonSerializer.Deserialize<Message1>(json);
                if (response == null) return;

                ProcessResponse(response.guessOrResult);

                // Useful during debugging just to see what came back
                Text = $"{response.guessOrResult}";
            }
            catch
            {
                // If JSON is corrupted/partial, just ignore it
            }
        }

        // Updates the min/max range based on server feedback
        private void ProcessResponse(int code)
        {
            int guess = CurrentGuess;

            switch (code)
            {
                case -1: // too low
                    _min = Math.Min(_max, guess + 1);
                    ApplyRange(_min, _max);
                    UI_Con_Status_Tbx.Text = $"Too Low! Range: [{_min} - {_max}]";
                    break;

                case 1: // too high
                    _max = Math.Max(_min, guess - 1);
                    ApplyRange(_min, _max);
                    UI_Con_Status_Tbx.Text = $"Too High! Range: [{_min} - {_max}]";
                    break;

                case 0: // correct
                    UI_Con_Status_Tbx.Text = "Correct! You win! Starting new game...";
                    _min = 0;
                    _max = 1000;
                    ApplyRange(_min, _max, true);
                    FlashWin();
                    break;
            }
        }

        // Trackbar label update (shows the current selected guess)
        private void TrackBar1_ValueChanged(object sender, EventArgs e)
        {
            UI_CurrentLbl.Text = $"{trackBar1.Value}";
        }

        // Applies the new min/max bounds to the trackbar after feedback
        private void ApplyRange(int min, int max, bool center = false)
        {
            if (min < 0) min = 0;
            if (max < min) max = min;

            trackBar1.Minimum = min;
            trackBar1.Maximum = max;

            UI_minLbl.Text = $"min: {min}";
            UI_maxlbl.Text = $"max: {max}";

            // Either recenter after a win, or clamp the value into the new range
            int newValue = center ? (min + max) / 2 : Math.Clamp(trackBar1.Value, min, max);
            trackBar1.Value = newValue;

            UI_CurrentLbl.Text = $"{newValue}";
        }

        // Quick little win animation on the guess button
        private async void FlashWin()
        {
            UI_GuessBtn.Text = "WIN!";
            UI_GuessBtn.BackColor = Color.LightGreen;

            await Task.Delay(1000);

            UI_GuessBtn.Text = "Guess!";
            UI_GuessBtn.BackColor = SystemColors.Control;
        }

        // Sends the current guess to the server as newline-delimited JSON
        private async void UI_GuessBtn_Click(object sender, EventArgs e)
        {
            if (_connectedSocket == null || !_connectedSocket.Connected)
            {
                UI_Con_Status_Tbx.Text = "Not connected";
                return;
            }

            try
            {
                int guess = CurrentGuess;

                // Message1 is the agreed message format between client and server
                var message = new Message1(guess);

                // Newline acts as a message delimiter
                string json = JsonSerializer.Serialize(message) + "\n";
                byte[] data = Encoding.UTF8.GetBytes(json);

                await _connectedSocket.SendAsync(data, SocketFlags.None);

                UI_Con_Status_Tbx.Text = $"Sent guess: {guess}";
            }
            catch (Exception ex)
            {
                UI_Con_Status_Tbx.Text = $"Send failed: {ex.Message}";
            }
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            UI_CurrentLbl.Text = $"{trackBar1.Value}";
        }
    }
}