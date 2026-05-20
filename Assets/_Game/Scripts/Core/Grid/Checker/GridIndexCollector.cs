using System.Collections.Generic;

public class GridIndexCollector
{
    // ============ LOGIC ============

    public HashSet<int> Collect(Grid grid, List<int> completedRows, List<int> completedColumns, List<int> completedBoxes)
    {
        HashSet<int> indices = new HashSet<int>();
        int columns = grid.Columns;
        int rows    = grid.Rows;

        foreach (int row in completedRows)
        {
            for (int col = 0; col < columns; col++)
            {
                indices.Add(row * columns + col);
            }
        }

        foreach (int col in completedColumns)
        {
            for (int row = 0; row < rows; row++)
            {
                indices.Add(row * columns + col);
            }
        }

        foreach (int boxIndex in completedBoxes)
        {
            int boxRow = boxIndex / 3;
            int boxCol = boxIndex % 3;

            for (int localRow = 0; localRow < 3; localRow++)
            {
                for (int localCol = 0; localCol < 3; localCol++)
                {
                    indices.Add(((boxRow * 3) + localRow) * columns + ((boxCol * 3) + localCol));
                }
            }
        }

        return indices;
    }
}