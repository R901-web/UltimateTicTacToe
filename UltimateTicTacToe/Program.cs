using System;
namespace UltimateTTT
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Create board
            Console.WriteLine("Ultimate Tic-Tac-Toe v1.0.0 \n");
            Board board = new Board();

            //Decide print style
            bool? compact = null;
            Console.Write("Enter the printing style (compact or normal): ");
            while (compact == null)
            {
                try
                {
                    string input = Console.ReadLine();
                    input = input.ToUpper();
                    if (input == "COMPACT" || input == "C") { compact = true; }
                    else if (input == "NORMAL" || input == "N") { compact = false; }
                    else { throw new FormatException(); }
                }
                catch (FormatException) { Console.Write("Enter a valid printing style: "); }
                catch (Exception) { Console.Write("An unexpected error occured. Please try again: "); }
            }
            Console.WriteLine();
            board.compact = compact ?? false; //defaults to normal printing mode

            board.PrintBoard(Position.Sentinel, Position.Sentinel);

            /* Rules: 
             * 1. The 1st player starts in any cell
             * 2. The next player plays in any cell in the miniboard corresponding to the previous move
             * 3. If a player completes 3 in a row in a miniboard, they win the miniboard
             * 4. Any moves that are directed towards an already won miniboard can be moved anywhere on the big board (including other won miniboards)
             * 5. 3 miniboards in a row win the game
             */

            int numMoves = 0;
            State winner = State.Empty;
            State nowPlayer = State.X;
            Position cellPos = Position.Sentinel;

            while (winner == State.Empty)
            {
                numMoves++;
                Position boardPos = cellPos; //assign boardPos to previous cellPos
                Console.WriteLine($"Player {nowPlayer}'s turn");
                if (numMoves == 1 || GameState.CheckMini(board[boardPos]) != State.Empty) //is first move or assigned to already won miniboard
                {
                    //Get minniboard position
                    Console.Write("Enter the board position (row, column): ");
                    boardPos = Position.Sentinel;
                    while (boardPos.row == 255 && boardPos.col == 255)
                    {
                        try
                        {
                            string input = Console.ReadLine();
                            string[] posString = input.Split(',');
                            if (posString.Length != 2) { throw new FormatException(); }
                            byte[] posByte = new byte[2] { Convert.ToByte(posString[0].Trim()), Convert.ToByte(posString[1].Trim()) };
                            posByte[0] -= 1; posByte[1] -= 1; //Convert to 0-based
                            boardPos = new Position(posByte[0], posByte[1]);
                            if (boardPos.row > 2 || boardPos.col > 2) { throw new OverflowException(); }
                            //if (GameState.CheckMini(board[boardPos]) != State.Empty) { throw new FullException(); }
                        }
                        catch (FullException) { Console.Write("Choose a miniboard that has not been won: "); boardPos = Position.Sentinel; }
                        catch (OverflowException) { Console.Write("Enter numbers in range (1-3): "); boardPos = Position.Sentinel; }
                        catch (FormatException) { Console.Write("Enter 2 numbers seperated by a comma: "); }
                        catch (Exception) { Console.Write("An unexpected error occured. Please try again: "); }
                    }
                }
                Console.WriteLine();
                //Get cell position within miniboard
                Console.Write("Enter the cell position (row, column): ");
                cellPos = Position.Sentinel;
                while (cellPos.row == 255 && cellPos.col == 255)
                {
                    try
                    {
                        string input = Console.ReadLine();
                        string[] posString = input.Split(',');
                        if (posString.Length != 2) { throw new FormatException(); }
                        byte[] posByte = new byte[2] { Convert.ToByte(posString[0].Trim()), Convert.ToByte(posString[1].Trim()) };
                        posByte[0] -= 1; posByte[1] -= 1; //Convert to 0-based
                        cellPos = new Position(posByte[0], posByte[1]);
                        if (cellPos.row > 2 || cellPos.col > 2) { throw new OverflowException(); }
                        if (board[boardPos, cellPos] != State.Empty) { throw new FullException(); }
                    }
                    catch (FullException) { Console.Write("Chose an unoccupied cell: "); cellPos = Position.Sentinel; }
                    catch (OverflowException) { Console.Write("Enter 2 numbers in range (1-3): "); cellPos = Position.Sentinel; }
                    catch (FormatException) { Console.Write("Enter 2 numbers seperated by a comma: "); }
                    catch (Exception) { Console.Write("An unexpected error occured. Please try again: "); }
                }
                Console.WriteLine();
                State prevBoard = GameState.CheckMini(board[boardPos]); //get winner of miniboard before move
                if (board[boardPos, cellPos] == State.Empty) { board[boardPos, cellPos] = nowPlayer; }
                State nowBoard = GameState.CheckMini(board[boardPos]); //get winner of miniboard after move
                //Check for winner + miniboard won
                winner = GameState.CheckFull(board);
                //makes sure only print miniboard if won in this turn + only if is correct player
                if (nowBoard == nowPlayer && nowBoard != prevBoard) 
                { Console.WriteLine($"Player {nowPlayer} won the miniboard"); }

                //Print board
                board.PrintBoard(cellPos, boardPos);

                //Switch player
                nowPlayer = (nowPlayer == State.X) ? State.O : State.X;
                //Check for draw
                if (winner == State.Empty && GameState.AllFull(board)) { break; }
            }
            if (winner == State.Empty) { Console.WriteLine("The game ended in a draw"); }
            else
            {
                if (winner == State.X) { Console.ForegroundColor = ConsoleColor.Red; }
                else if (winner == State.O) { Console.ForegroundColor = ConsoleColor.Blue; }
                Console.WriteLine($"Player {winner} wins the game! ");
                Console.ResetColor();
            }
        }
    }
}
