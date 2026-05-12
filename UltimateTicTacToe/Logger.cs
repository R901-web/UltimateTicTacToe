using System;
using System.Diagnostics;
using System.IO;

namespace UltimateTTT
{
    public class Logger
    {
        Stopwatch clock = new Stopwatch();

        private string GetTime()
        {
            TimeSpan time = clock.Elapsed;
            double milliseconds = time.TotalMilliseconds; //get time
            time = TimeSpan.FromMilliseconds(Math.Round(milliseconds)); //round to nearest ms
            string timeString = $"[LOG {time.ToString(@"hh\:mm\:ss\.fff")}] ";
            return timeString;
        }

        private void append(string s) { File.AppendAllText("UltimateTTT-Log.txt", $"\n{GetTime() + s}"); }
        private void write(string s) { File.WriteAllText("UltimateTTT-Log.txt", s); }
        private void emptyLine() { File.AppendAllText("UltimateTTT-Log.txt", "\n"); }

        public Logger()
        {
            //Add fancy header
            write("==========[ Ultimate Tic-Tac-Toe v1.0.0 ]========== ");
            clock.Start();
            emptyLine();
            append("Logger : Log initiated");
        }

        public void Log(string s) { emptyLine(); append($"Logger : {s}"); }
        public void Log(string[] s) 
        { 
            emptyLine(); 
            foreach (string line in s) { append($"Logger : {line}"); }
        }

        public void LogInput(string s)
        {
            append($"Input  : User inputted {s}");
        }

        public void LogError(Exception e)
        {
            if (e is OverflowException) { append("Error  : Input not in range"); }
            else if (e is FormatException) { append($"Error  : Input in wrong format"); }
            else if (e is FullException) { append("Error  : Input cell/miniboard is full"); }
            else { append("Error  : An unexpected error occured"); }
        }

        public void LogMove(State player, Position boardPos, Position cellPos)
        {
            append($"Game   : {player} placed counter in {cellPos} in miniboard {boardPos}");
        }

        public void LogMiniWon(State s, Position mini)
        { append($"Game   : {s} won a miniboard at {mini}"); }

        public void LogGameStart(int numGames, State starter)
        {
            emptyLine();
            append($"----------| Game {numGames} |----------");
            append($"Game   : {starter} starts");
        }

        public void LogGameEnd(State winner, int numMoves, Position[] winPos)
        {
            if (winner == State.Empty) { append($"Game   : Game ended in a draw after {numMoves} moves"); }
            else
            {
                append($"Game   : {winner} won the game after {numMoves} moves");
                append($"Game   : Miniboards won at {winPos[0]}, {winPos[1]}, {winPos[2]}");
            }
        }

        public void LogEnd(int[] wins, int numGames)
        {
            emptyLine();
            append($"Logger : Wins by X = {wins[0]}");
            append($"Logger : Wins by O = {wins[1]}");
            append($"Logger : Draws = {wins[2]}");
            append($"Logger : Total games played = {numGames}");
            if (wins[0] > wins[1]) { append("Logger : X won the tournament"); }
            else if (wins[1] > wins[0]) { append("Logger : O won the tournament"); }
            else { append("Logger : Tournament ended in a draw"); }
            emptyLine();
            append("Logger : Log ended");
            clock.Stop();
        }


    }
}
