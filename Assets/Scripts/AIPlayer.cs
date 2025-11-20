using UnityEngine;
using System.Collections;

public class AIPlayer : MonoBehaviour
{
    public enum Difficulty { Easy, Medium, Hard }
    public Difficulty difficulty = Difficulty.Medium;
    
    public IEnumerator MakeMove(string[] board, System.Action<int> onMoveComplete)
    {
        yield return new WaitForSeconds(0.5f); // Thinking delay
        
        int move = -1;
        
        switch (difficulty)
        {
            case Difficulty.Easy:
                move = GetRandomMove(board);
                break;
            case Difficulty.Medium:
                move = Random.value > 0.5f ? GetBestMove(board) : GetRandomMove(board);
                break;
            case Difficulty.Hard:
                move = GetBestMove(board);
                break;
        }
        
        onMoveComplete?.Invoke(move);
    }
    
    int GetRandomMove(string[] board)
    {
        var availableMoves = new System.Collections.Generic.List<int>();
        for (int i = 0; i < board.Length; i++)
        {
            if (board[i] == "") availableMoves.Add(i);
        }
        return availableMoves.Count > 0 ? availableMoves[Random.Range(0, availableMoves.Count)] : -1;
    }
    
    int GetBestMove(string[] board)
    {
        // Check for winning move
        int winMove = FindWinningMove(board, "O");
        if (winMove != -1) return winMove;
        
        // Block player's winning move
        int blockMove = FindWinningMove(board, "X");
        if (blockMove != -1) return blockMove;
        
        // Take center if available
        if (board[4] == "") return 4;
        
        // Take corners
        int[] corners = { 0, 2, 6, 8 };
        foreach (int corner in corners)
        {
            if (board[corner] == "") return corner;
        }
        
        // Take any available
        return GetRandomMove(board);
    }
    
    int FindWinningMove(string[] board, string player)
    {
        int[,] winConditions = new int[,]
        {
            {0, 1, 2}, {3, 4, 5}, {6, 7, 8},
            {0, 3, 6}, {1, 4, 7}, {2, 5, 8},
            {0, 4, 8}, {2, 4, 6}
        };
        
        for (int i = 0; i < winConditions.GetLength(0); i++)
        {
            int a = winConditions[i, 0];
            int b = winConditions[i, 1];
            int c = winConditions[i, 2];
            
            if (board[a] == player && board[b] == player && board[c] == "") return c;
            if (board[a] == player && board[c] == player && board[b] == "") return b;
            if (board[b] == player && board[c] == player && board[a] == "") return a;
        }
        
        return -1;
    }
}
