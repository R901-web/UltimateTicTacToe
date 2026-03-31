namespace UltimateTTT
{
    internal static class GameState
    {
        internal static State CheckMini(State[,] miniboard) //Checks 3x3 boards
        {
            State[] values = new State[3];
            //Check rows
            for (byte r = 0; r < 3; r++)
            {
                values[0] = miniboard[r, 0];
                values[1] = miniboard[r, 1];
                values[2] = miniboard[r, 2];
                if (values[0] != State.Empty && values[0] == values[1] && values[1] == values[2])
                { return values[0]; }
            }
            //Check columns
            for (byte c = 0; c < 3; c++)
            {
                values[0] = miniboard[0, c];
                values[1] = miniboard[1, c];
                values[2] = miniboard[2, c];
                if (values[0] != State.Empty && values[0] == values[1] && values[1] == values[2])
                { return values[0]; }
            }
            //Check / diagonal
            values[0] = miniboard[0, 2];
            values[1] = miniboard[1, 1];
            values[2] = miniboard[2, 0];
            if (values[0] != State.Empty && values[0] == values[1] && values[1] == values[2])
            { return values[0]; }
            //Check \ diagonal
            values[0] = miniboard[0, 0];
            values[1] = miniboard[1, 1];
            values[2] = miniboard[2, 2];
            if (values[0] != State.Empty && values[0] == values[1] && values[1] == values[2])
            { return values[0]; }

            return State.Empty; //If no 3 in row found
        }

        internal static State CheckFull(Board board)
        {
            State[,] bigBoard = new State[3, 3];
            //Fill bigBoard with miniboard results
            for (byte bigR = 0; bigR < 3; bigR++)
            {
                for (byte bigC = 0; bigC < 3; bigC++)
                { bigBoard[bigR, bigC] = CheckMini(board[new Position(bigR, bigC)]); }
            }
            return CheckMini(bigBoard);
        }

        //Check if all cells are full
        //All miniboard won but not all cells filled -> not full, those directed to won miniboard can be placed anywhere
        //BUT if all miniboard won is still a draw
        internal static bool AllFull(Board board)
        {
            for (byte bigR = 0; bigR < 3; bigR++)
            {
                for (byte bigC = 0; bigC < 3; bigC++)
                {
                    if (CheckMini(board[new Position(bigR, bigC)]) == State.Empty) { return false; }
                }
            }
            return true;
        }
    }
}
