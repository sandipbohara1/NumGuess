namespace test
{
    // Simple message class shared between client and server.
    // The same property is used for:
    // - sending a guess from client to server
    // - sending a result (-1, 0, 1) from server to client
    public class Message1
    {
        // Holds either the guess value (client side)
        // or the result code (server side)
        public int guessOrResult { get; set; }

        // Constructor used when creating a message to send
        public Message1(int guessOrResult)
        {
            this.guessOrResult = guessOrResult;
        }
    }
}