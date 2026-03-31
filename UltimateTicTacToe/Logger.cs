using System;
using System.Diagnostics;
using System.IO;

namespace UltimateTTT
{
    internal class Logger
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

        internal Logger()
        {
            //Add fancy header
            write("==========[ Ultimate Tic-Tac-Toe v1.0.0 ]========== ");
            clock.Start();
            emptyLine();
            append("Logger : Log initiated");
        }

        internal void LogError(Exception e)
        {
            if (e is OverflowException) { append("Error  : Input not in range"); }
            else if (e is FormatException) { append($"Error  : Input in wrong format"); }
            else if (e is FullException) { append("Error  : Input cell/miniboard is full"); }
            else { append("Error  : An unexpected error occured"); }
        }

        internal void LogInput(string s)
        { append($"Input  : User inputted {s}"); }

        internal void LogMiniWon()
        {

        }
    }
}
