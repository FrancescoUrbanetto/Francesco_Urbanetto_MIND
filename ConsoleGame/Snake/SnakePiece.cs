namespace Snake {
    internal class SnakePiece {
        public Vector2 Position { get; set; }

        public SnakePiece NextTailPiece { get; set; }
        
        public virtual void Move(Vector2 newPosition) {
            Vector2 oldPosition = Position;
            Position = newPosition;

            if (NextTailPiece != null) {
                NextTailPiece.Move(oldPosition);
            }
        }

        public bool TryDrawPiece(Vector2 drawPosition) {
            // Se il pezzo si trova alle coordinate richieste, lo disegno.
            if (Position == drawPosition) {
                Console.Write(" o");
                return true;
            }

            // Altrimenti se ci sono altri pezzi collegati a questo, provo a fare la stessa cosa con gli altri.
            if (NextTailPiece != null) {
                return NextTailPiece.TryDrawPiece(Position);
            }

            // Se non ci sono altri pezzi, non ho disegnato nulla.
            return false;
        }
        public bool HasPieceOnCell(Vector2 cell) {
            if (cell == Position) return true;
            if (NextTailPiece != null) return NextTailPiece.HasPieceOnCell(cell);

            return false;
        }
    }
}