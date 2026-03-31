using System;

namespace UltimateTTT
{
    internal class Board
    {
        State[,,,] fullBoard = new State[3, 3, 3, 3]; //1st 2 is big board, last 2 is small board  in row, col, row, col

        internal bool compact { get; set; } //Print style

        //Indexers: 
        internal State[,] this[Position boardPos] //returns the entire miniboard
        {
            get
            {
                State[,] miniBoard = new State[3, 3];
                if (boardPos.row > 2 || boardPos.col > 2) { return miniBoard; }
                else
                {
                    for (byte r = 0; r < 3; r++)
                    { for (byte c = 0; c < 3; c++) { miniBoard[r, c] = fullBoard[boardPos.row, boardPos.col, r, c]; } }
                    return miniBoard;
                }
            }
        }

        internal State this[Position boardPos, Position cellPos]
        {
            get
            {
                if (boardPos.row > 2 || boardPos.col > 2 || cellPos.row > 2 || cellPos.col > 2) { return State.Empty; }
                else { return fullBoard[boardPos.row, boardPos.col, cellPos.row, cellPos.col]; }
            }
            set
            {
                if (boardPos.row < 3 && boardPos.col < 3 && cellPos.row < 3 && cellPos.col < 3)
                { fullBoard[boardPos.row, boardPos.col, cellPos.row, cellPos.col] = value; }
            }
        }

        internal void EmptyBoard()
        {
            for (byte bigR = 0; bigR < 3; bigR++)
            {
                for (byte bigC = 0; bigC < 3; bigC++)
                {
                    for (byte smallR = 0; smallR < 3; smallR++)
                    {
                        for (byte smallC = 0; smallC < 3; smallC++)
                        {
                            fullBoard[bigR, bigC, smallR, smallC] = State.Empty;
                        }
                    }
                }
            }
        }

        //Last move = green/dark green
        //won boards = all dark red/dark blue
        //board to play in = red/blue
        //other boards = dark red/dark blue
        internal void PrintBoard(Position cell, Position miniboard)
        {
            ConsoleColor defaultC = Console.ForegroundColor;
            for (byte bigR = 0; bigR < 3; bigR++) //each row of miniboard
            {
                if (!compact) { Console.WriteLine("                 |                 |                 "); } //Top padding for normal
                for (byte smallR = 0; smallR < 3; smallR++) //each row of cell
                {
                    for (byte bigC = 0; bigC < 3; bigC++) //each miniboard
                    {
                        Console.Write(compact ? " " : "   "); //left padding
                        for (byte smallC = 0; smallC < 3; smallC++) //each cell
                        {
                            State s = fullBoard[bigR, bigC, smallR, smallC];
                            State mini = GameState.CheckMini(this[new Position(bigR, bigC)]);
                            //Is first cell in won miniboard row
                            if (mini != State.Empty && smallC == 0)
                            {
                                Console.ForegroundColor = mini == State.X ? ConsoleColor.DarkRed : ConsoleColor.DarkBlue;
                                char[] miniRow = new char[3];
                                for (int i = 0; i < 3; i++)
                                {
                                    State nowCell = fullBoard[bigR, bigC, smallR, smallC + i];
                                    if (nowCell == State.X) { miniRow[i] = 'X'; }
                                    else if (nowCell == State.O) { miniRow[i] = 'O'; }
                                    else { miniRow[i] = '\u00B7'; }
                                }
                                Console.Write(compact ? $"{miniRow[0]} {miniRow[1]} {miniRow[2]}" : $" {miniRow[0]} | {miniRow[1]} | {miniRow[2]} ");
                                Console.ForegroundColor = defaultC;
                                smallC += 2;
                            }
                            else if (smallC == 0 && s == State.Empty && //is first in miniboard + row empty but miniboard not won
                                fullBoard[bigR, bigC, smallR, smallC + 1] == State.Empty &&
                                fullBoard[bigR, bigC, smallR, smallC + 2] == State.Empty)
                            {
                                Console.Write(compact ? "\u00B7 \u00B7 \u00B7" : " \u00B7 | \u00B7 | \u00B7 ");
                                smallC += 2; //skip next 2
                            }
                            else //row not all empty + miniboard not won
                            {
                                if (s == State.Empty) { Console.ForegroundColor = defaultC; }
                                else if (bigR == cell.row && bigC == cell.col) //smallboard the player will play in
                                { Console.ForegroundColor = (s == State.X) ? ConsoleColor.Red : ConsoleColor.Blue; }
                                else { Console.ForegroundColor = (s == State.X) ? ConsoleColor.DarkRed : ConsoleColor.DarkBlue; } //The other small boards
                                //if last move -> green if in board to play in, dark green otherwise
                                if (bigR == miniboard.row && bigC == miniboard.col && smallR == cell.row && smallC == cell.col)
                                {
                                    if (bigR == cell.row && bigC == cell.col) //in board to play in
                                    { Console.ForegroundColor = ConsoleColor.Green; }
                                    else { Console.ForegroundColor = ConsoleColor.DarkGreen; }
                                }

                                //Cell and divider
                                if (compact) { Console.Write((s == State.Empty) ? "\u00B7" : $"{s}"); }
                                else { Console.Write((s == State.Empty) ? " \u00B7 " : $" {s} "); }
                                Console.ForegroundColor = defaultC;
                                if (smallC < 2) { Console.Write(compact ? " " : "|"); }
                            }
                        }
                        if (bigC == 2) { Console.WriteLine(compact ? " " : "   "); } //right padding + newline
                        else { Console.Write((compact ? " " : "   ") + "|"); } //big divider
                    }
                    if (!compact && smallR < 2)
                    {
                        for (byte i = 0; i < 3; i++) //For each column
                        {
                            State mini = GameState.CheckMini(this[new Position(bigR, i)]);
                            if (mini == State.Empty) { Console.ForegroundColor = defaultC; }
                            else { Console.ForegroundColor = (mini == State.X) ? ConsoleColor.DarkRed : ConsoleColor.DarkBlue; }

                            Console.Write("   ---+---+---   ");
                            Console.ForegroundColor = defaultC;
                            if (i < 2) { Console.Write("|"); }
                        }
                        Console.WriteLine();
                        //Console.WriteLine("   ---+---+---   |   ---+---+---   |   ---+---+---   "); 
                    }
                }
                if (!compact) { Console.WriteLine("                 |                 |                 "); } //Bottom padding
                if (bigR < 2) //divider
                { Console.WriteLine(compact ? "-------+-------+-------" : "-----------------+-----------------+-----------------"); }
            }
            Console.WriteLine();
            Console.ForegroundColor = defaultC; //reset color
        }
    }
}
