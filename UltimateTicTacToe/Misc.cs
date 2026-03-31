using System;

namespace UltimateTTT
{
    //Miscellaneous enums, delegates and small classes/structs
    enum State { Empty, X, O }

    internal struct Position
    {
        //Will use 2 Position structs to represent 1 cell in full board
        internal byte row { get; } //the row number 0-2
        internal byte col { get; } //the column number 0-2
        internal static Position Sentinel { get; } = new Position(255, 255);

        internal Position(byte r, byte c)
        {
            row = r;
            col = c;
        }

        //0-based, higher col = more right (0 to numCols-1); higher row = more down (0 at top, numRows-1 at bottom) 
        public override string ToString() { return $"[{col}, {row}]"; }
    }

    internal class FullException : Exception
    {
        internal FullException() : base("This square is occupied") { }
    }
}
