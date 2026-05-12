using System;

namespace UltimateTTT
{
    public class Program
    {
        static void Main(string[] args)
        {
            //Create board
            Console.WriteLine("Ultimate Tic-Tac-Toe\n");
            Board board = new Board();
            Random rand = new Random();
            Logger logger = new Logger();

            //Decide print style
            bool? compact = null;
            Console.Write("Enter the printing style (compact or normal): ");
            logger.Log("Print style");
            while (compact == null)
            {
                try
                {
                    string input = Console.ReadLine();
                    logger.LogInput(input);
                    input = input.ToUpper();
                    if (input == "COMPACT" || input == "C") { compact = true; }
                    else if (input == "NORMAL" || input == "N") { compact = false; }
                    else { throw new FormatException(); }
                }
                catch (FormatException e) { Console.Write("Enter a valid printing style: "); logger.LogError(e); }
                catch (Exception e) { Console.Write("An unexpected error occured. Please try again: "); logger.LogError(e); }
            }
            
            board.compact = compact ?? false; //defaults to normal printing mode

            Console.WriteLine();
            board.PrintBoard(Position.Sentinel, Position.Sentinel);

            //log all important info
            logger.Log($"Print style = {(board.compact ? "Compact" : "Normal")}");

            /* Rules: 
             * 1. The 1st player starts in any cell
             * 2. The next player plays in any cell in the miniboard corresponding to the previous move
             * 3. If a player completes 3 in a row in a miniboard, they win the miniboard
             * 4. Any moves that are directed towards an already won miniboard can be moved anywhere on the big board (including other won miniboards)
             * 5. 3 miniboards in a row win the game
             */

            bool? again = null;
            int[] wins = new int[3] {0, 0, 0 }; //X wins, O wins, draws
            int numGames = 0;
            State starter = State.X; //X starts first game, then whoever lost

            //tournament loop
            while (again == true || again == null)
            {
                numGames++;
                int numMoves = 0;
                State winner = State.Empty;
                Position[] winPos = new Position[0];
                State nowPlayer = starter;
                Position cellPos = Position.Sentinel;
                logger.LogGameStart(numGames, starter);

                //game loop
                while (winner == State.Empty)
                {
                    numMoves++;
                    Position boardPos = cellPos; //assign boardPos to previous cellPos
                    Console.WriteLine($"Player {nowPlayer}'s turn");
                    if (numMoves == 1 || GameState.CheckMini(board[boardPos]).winner != State.Empty) //is first move or assigned to already won miniboard
                    {
                        //Get minniboard position
                        Console.Write("Enter the board position (row, column): ");
                        boardPos = Position.Sentinel;
                        while (boardPos.row == 255 && boardPos.col == 255)
                        {
                            try
                            {
                                string input = Console.ReadLine();
                                logger.LogInput(input);
                                string[] posString = input.Split(',');
                                if (posString.Length != 2) { throw new FormatException(); }
                                byte[] posByte = new byte[2] { Convert.ToByte(posString[0].Trim()), Convert.ToByte(posString[1].Trim()) };
                                posByte[0] -= 1; posByte[1] -= 1; //Convert to 0-based
                                boardPos = new Position(posByte[0], posByte[1]);
                                if (boardPos.row > 2 || boardPos.col > 2) { throw new OverflowException(); }
                                //if (GameState.CheckMini(board[boardPos]) != State.Empty) { throw new FullException(); }
                            }
                            catch (FullException e) { Console.Write("Choose a miniboard that has not been won: "); boardPos = Position.Sentinel; logger.LogError(e); }
                            catch (OverflowException e) { Console.Write("Enter numbers in range (1-3): "); boardPos = Position.Sentinel; logger.LogError(e); }
                            catch (FormatException e) { Console.Write("Enter 2 numbers seperated by a comma: "); logger.LogError(e); }
                            catch (Exception e) { Console.Write("An unexpected error occured. Please try again: "); logger.LogError(e); }
                        }
                    }
                    
                    //Get cell position within miniboard
                    Console.Write("Enter the cell position (row, column): ");
                    cellPos = Position.Sentinel;
                    while (cellPos.row == 255 && cellPos.col == 255)
                    {
                        try
                        {
                            string input = Console.ReadLine();
                            logger.LogInput(input);
                            string[] posString = input.Split(',');
                            if (posString.Length != 2) { throw new FormatException(); }
                            byte[] posByte = new byte[2] { Convert.ToByte(posString[0].Trim()), Convert.ToByte(posString[1].Trim()) };
                            posByte[0] -= 1; posByte[1] -= 1; //Convert to 0-based
                            cellPos = new Position(posByte[0], posByte[1]);
                            if (cellPos.row > 2 || cellPos.col > 2) { throw new OverflowException(); }
                            if (board[boardPos, cellPos] != State.Empty) { throw new FullException(); }
                        }
                        catch (FullException e) { Console.Write("Chose an unoccupied cell: "); cellPos = Position.Sentinel; logger.LogError(e); }
                        catch (OverflowException e) { Console.Write("Enter 2 numbers in range (1-3): "); cellPos = Position.Sentinel; logger.LogError(e); }
                        catch (FormatException e) { Console.Write("Enter 2 numbers seperated by a comma: "); logger.LogError(e); }
                        catch (Exception e) { Console.Write("An unexpected error occured. Please try again: "); logger.LogError(e); }
                    }
                    State prevBoard = GameState.CheckMini(board[boardPos]).winner; //get winner of miniboard before move
                    if (board[boardPos, cellPos] == State.Empty) 
                    { 
                        board[boardPos, cellPos] = nowPlayer;
                        logger.LogMove(nowPlayer, boardPos, cellPos);
                    }
                    State nowBoard = GameState.CheckMini(board[boardPos]).winner; //get winner of miniboard after move
                    //Check for winner + miniboard won
                    (winner, winPos) = GameState.CheckFullBoard(board);
                    //makes sure only print miniboard if won in this turn + only if is correct player
                    if (nowBoard == nowPlayer && nowBoard != prevBoard)
                    { 
                        Console.WriteLine($"Player {nowPlayer} won the miniboard");
                        logger.LogMiniWon(nowPlayer, boardPos);
                    }

                    //Print board
                    Console.WriteLine();
                    board.PrintBoard(cellPos, boardPos);

                    //Switch player
                    nowPlayer = (nowPlayer == State.X) ? State.O : State.X;
                    //Check for draw
                    if (winner == State.Empty && GameState.AllFull(board)) { break; }
                }
                if (winner == State.Empty) { 
                    Console.WriteLine("The game ended in a draw");
                    logger.LogGameEnd(winner, numMoves, winPos);
                    wins[2] += 1;
                }
                else
                {
                    if (winner == State.X) { Console.ForegroundColor = ConsoleColor.Red; wins[0] += 1; }
                    else if (winner == State.O) { Console.ForegroundColor = ConsoleColor.Blue; wins[1] += 1; }
                    Console.WriteLine($"Player {winner} wins the game! ");
                    logger.LogGameEnd(winner, numMoves, winPos);
                    Console.ResetColor();
                }

                //Play again?
                again = null;
                Console.Write("Play again? (yes/no): ");
                while (again == null)
                {
                    try
                    {
                        string input = Console.ReadLine();
                        logger.LogInput(input);
                        input = input.ToUpper();

                        if (input != "YES" && input != "Y" && input != "NO" && input != "N") { throw new FormatException(); }
                        else
                        {
                            if (input == "YES" || input == "Y") { again = true; }
                            else if (input == "NO" || input == "N") { again = false; }
                        }
                        
                    }
                    catch (FormatException e) { Console.Write("Enter yes or no: "); logger.LogError(e); }
                    catch (Exception e) { Console.Write("An unexpected error occured. Please try again: "); logger.LogError(e); }
                }
                if (again == true)
                {
                    //reset board + print board
                    board.EmptyBoard(); Console.WriteLine(); board.PrintBoard(Position.Sentinel, Position.Sentinel); 
                    if (winner == State.Empty) { starter = (rand.Next(0, 2) == 0) ? State.X : State.O; } //random start
                    else { starter = (winner == State.X) ? State.O : State.X; } //loser starts
                }
            }

            Console.WriteLine();
            Console.WriteLine("Statistics: ");
            Console.WriteLine($"Wins by X: {wins[0]}");
            Console.WriteLine($"Wins by O: {wins[1]}");
            Console.WriteLine($"Draws: {wins[2]} ");
            Console.WriteLine($"Total games played: {numGames} \n");
            if (wins[0] == wins[1]) { Console.WriteLine("The tournament ended in a draw"); }
            else if (wins[0] > wins[1])
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Player X wins the tournament!");
            }
            else if (wins[1] > wins[0])
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Player O wins the tournament!");
            }
            Console.ResetColor();

            logger.LogEnd(wins, numGames);

            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }
    }
}
