# NumGuess using Sockets
# Sandip Bohara Chhetri

import socket
import json
import threading
import queue
from tabulate import tabulate

# for class
DEFAULT_ADDR = "192.168.119.1"
DEFAULT_PORT = 1666

# field to get from the server
FIELD = "guessOrResult"


# helper to show default input prompt
def prompt_with_default(message, default):
    """
    Displays an input prompt with a default value.
    If the user presses Enter, the default value is returned.

    :param message: Prompt message to display
    :param default: Default value if input is empty
    :return: User input or default value
    """
    text = input(f"{message} [{default}]: ").strip()
    return text if text else default


# prompt user for address and port, reuse last values
def prompt_addr_port(last_addr, last_port):
    """
    Prompts the user for a server address and port.
    If the user presses Enter, the previous values are reused.

    :param last_addr: Last used server address
    :param last_port: Last used server port
    :return: Tuple containing selected address and port
    """
    addr = prompt_with_default("Server address", last_addr)

    port_str = prompt_with_default("Server port", str(last_port))
    try:
        port = int(port_str)
    except:
        port = last_port

    return addr, port


# connect to the game server
def connect_socket(addr, port):
    """
    Creates and connects a TCP socket to the specified server.

    :param addr: Server IP address or hostname
    :param port: Server port number
    :return: Connected socket and address/port values
    """
    s = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    try:
        s.connect((addr, port))
        print(f"\nConnected to {addr} : {port}\n")
        return s, addr, port
    except Exception as e:
        print(f"Connection failed: {e}")
        try:
            s.shutdown(socket.SHUT_RDWR)
        except:
            pass
        s.close()
        return None, addr, port


# background thread to receive server messages
def rx_thread(sock, q):
    """
    Background receiver thread.
    Continuously receives data from the server, recreates
    JSON messages, and places them into a thread-safe queue.

    :param sock: Connected socket
    :param q: Queue used to pass messages to the main thread
    """
    buffer = ""  # collects partial JSON packets

    try:
        while True:
            data = sock.recv(4096)
            if not data:     # server closed connection
                q.put(None)
                break

            buffer += data.decode("utf-8")

            # try to decode JSON when complete
            try:
                msg = json.loads(buffer)
                q.put(msg)
                buffer = ""
            except json.JSONDecodeError:
                continue

    except Exception as e:
        print(f"RX error: {e}")
        q.put(None)

    finally:
        try:
            sock.shutdown(socket.SHUT_RDWR)
        except:
            pass
        sock.close()


# helper to print a small table for frames and stats
def print_table(title, dictionary):
    """
    Prints a dictionary in a formatted table using tabulate.

    :param title: Title to display above the table
    :param dictionary: Dictionary containing key-value pairs
    """
    headers = ["Field", "Value"]
    rows = [[k, v] for k, v in dictionary.items()]
    print("\n" + title)
    print(tabulate(rows, headers=headers, tablefmt="grid"))
    print()


# main game logic loop
def play_hilo(sock):
    """
    Executes one round of the HiLo game.
    Handles user input, sends guesses, receives responses,
    and updates the guessing range accordingly.

    :param sock: Connected socket to the game server
    :return: Number of guesses taken in the game
    """
    q = queue.Queue()
    rx = threading.Thread(target=rx_thread, args=(sock, q), daemon=True)
    rx.start()

    low = 1
    high = 1000
    guesses = []
    win = False

    while True:
        if not win:
            # Use midpoint as default guess
            default_guess = (low + high) // 2

            guess_str = prompt_with_default(
                f"Enter guess ({low}-{high})",
                str(default_guess)
            )

            try:
                guess = int(guess_str)
            except:
                print("Invalid number.\n")
                continue

            guesses.append(guess)

            send_obj = {FIELD: guess}

            try:
                sock.sendall(json.dumps(send_obj).encode("utf-8"))
            except:
                print("Send failed — disconnected.")
                break

            print_table("FRAME SENT", {"Guess": guess})

        # wait for server reply
        msg = q.get()
        if msg is None:
            print("Server disconnected.\n")
            break

        print_table("FRAME RECEIVED", msg)

        code = msg.get(FIELD)

        # Process server data
        if code == -1:
            low = guess + 1
            print(f"Too LOW : new range {low}-{high}")

        elif code == 1:
            high = guess - 1
            print(f"Too HIGH : new range {low}-{high}")

        elif code == 0:
            print(f"\nCorrect! You won in {len(guesses)} guesses!\n")
            win = True
            break

        else:
            print(f"Unexpected value from server: {code}")

    return len(guesses)

# Main
if __name__ == "__main__":
    last_addr = DEFAULT_ADDR
    last_port = DEFAULT_PORT
    all_games = []

    while True:
        # prompt for address/port or reuse previous ones
        last_addr, last_port = prompt_addr_port(last_addr, last_port)

        sock, last_addr, last_port = connect_socket(last_addr, last_port)
        if sock is None:
            break

        guesses = play_hilo(sock)
        if guesses > 0:
            all_games.append(guesses)

        # show stats table after each game
        if all_games:
            avg = sum(all_games) / len(all_games)
            stats = {
                "Games Played": len(all_games),
                "Avg Guesses": f"{avg:.2f}"
            }
            print_table("OVERALL RESULTS", stats)

        again = prompt_with_default("Play again? (Y/n)", "Y").lower()
        if again.startswith("n"):
            print("Goodbye.")
            break
