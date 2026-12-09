namespace Snake {
    internal class SnakeHead : SnakePiece {
        public void SpawnSnakeTailPiece() {
            var piece = new SnakePiece();

            SnakePiece currentPiece = this;
            while (currentPiece.NextTailPiece != null) {
                currentPiece = currentPiece.NextTailPiece;
            }

            currentPiece.NextTailPiece = piece;
            piece.Position = currentPiece.Position;
        }

        // Override della testa che controlla di non effettuare movimenti non permessi
        public override void Move(Vector2 newPosition) {
            // non posso stare nella stessa cella.
            if (Position == newPosition) {
                return;
            }

            // non posso tornare indietro (dove sta il primo pezzo di coda).
            if (NextTailPiece != null) {
                if (NextTailPiece.Position == newPosition && NextTailPiece.Position == newPosition) {
                    return;
                }
            }

            base.Move(newPosition);
        }

        public int GetLenght() {
            int lenght = 1;

            SnakePiece currentPiece = this;
            while (currentPiece.NextTailPiece != null) {
                currentPiece = currentPiece.NextTailPiece;
                lenght++;
            }

            return lenght;
        }

   
    }
}