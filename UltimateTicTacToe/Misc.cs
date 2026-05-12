using System;

namespace UltimateTTT
{
    //Miscellaneous enums, delegates and small classes/structs
    public enum State { Empty, X, O }

    public struct Position
    {
        //Will use 2 Position structs to represent 1 cell in full board
        public byte row { get; } //the row number 0-2
        public byte col { get; } //the column number 0-2
        public static Position Sentinel { get; } = new Position(255, 255);

        public Position(byte r, byte c)
        {
            row = r;
            col = c;
        }

        //0-based, higher col = more right (0 to numCols-1); higher row = more down (0 at top, numRows-1 at bottom) 
        public override string ToString() { return $"[{col}, {row}]"; }
    }

    public class FullException : Exception
    {
        public FullException() : base("This square is occupied") { }
    }
}
