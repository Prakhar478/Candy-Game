using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Board : MonoBehaviour
{
    public int width = 7;
    public int height = 7;

    public GameObject candyPrefab;
    public Sprite[] candySprites;

    public float swapDuration = 0.15f;
    public float fallDuration = 0.20f;

    private Candy[,] candies;
    private Candy selectedCandy;

    private bool isProcessing = false;

    private GameManager gameManager;

    void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        CreateBoard();
    }

    public bool CanTakeInput()
    {
        if (isProcessing)
            return false;

        if (gameManager == null)
            return false;

        if (gameManager.IsGameOver())
            return false;

        return true;
    }

    void CreateBoard()
    {
        candies = new Candy[width, height];

        for (int row = 0; row < height; row++)
        {
            for (int column = 0; column < width; column++)
            {
                CreateStartingCandy(row, column);
            }
        }
    }

    void CreateStartingCandy(int row, int column)
    {
        int randomType = GetSafeCandyType(row, column);

        Vector2 position = GetPosition(row, column);

        Candy candy = CreateCandyObject(
            row,
            column,
            randomType,
            position
        );

        candies[column, row] = candy;
    }

    Candy CreateCandyObject(
        int row,
        int column,
        int candyType,
        Vector2 position)
    {
        GameObject newCandy = Instantiate(
            candyPrefab,
            position,
            Quaternion.identity,
            transform
        );

        SpriteRenderer spriteRenderer =
            newCandy.GetComponent<SpriteRenderer>();

        spriteRenderer.sprite = candySprites[candyType];

        Candy candy = newCandy.GetComponent<Candy>();

        candy.Setup(
            row,
            column,
            candyType
        );

        newCandy.name = "Candy " + column + "," + row;

        return candy;
    }

    int GetSafeCandyType(int row, int column)
    {
        int randomType = Random.Range(
            0,
            candySprites.Length
        );

        bool validType = false;

        while (!validType)
        {
            validType = true;

            if (column >= 2)
            {
                Candy candy1 = candies[column - 1, row];
                Candy candy2 = candies[column - 2, row];

                if (candy1 != null &&
                    candy2 != null &&
                    candy1.candyType == randomType &&
                    candy2.candyType == randomType)
                {
                    validType = false;
                }
            }

            if (row >= 2)
            {
                Candy candy1 = candies[column, row - 1];
                Candy candy2 = candies[column, row - 2];

                if (candy1 != null &&
                    candy2 != null &&
                    candy1.candyType == randomType &&
                    candy2.candyType == randomType)
                {
                    validType = false;
                }
            }

            if (!validType)
            {
                randomType = Random.Range(
                    0,
                    candySprites.Length
                );
            }
        }

        return randomType;
    }

    Vector2 GetPosition(int row, int column)
    {
        float x = column - (width - 1) / 2f;
        float y = row - (height - 1) / 2f;

        return new Vector2(x, y);
    }

    Candy GetCandyFromScreenPosition(Vector2 screenPosition)
    {
        Vector3 worldPosition =
            Camera.main.ScreenToWorldPoint(
                new Vector3(
                    screenPosition.x,
                    screenPosition.y,
                    -Camera.main.transform.position.z
                )
            );

        int column = Mathf.RoundToInt(
            worldPosition.x + (width - 1) / 2f
        );

        int row = Mathf.RoundToInt(
            worldPosition.y + (height - 1) / 2f
        );

        if (column < 0 ||
            column >= width ||
            row < 0 ||
            row >= height)
        {
            return null;
        }

        return candies[column, row];
    }

    public void HandlePCInput(Vector2 screenPosition)
    {
        Candy clickedCandy =
            GetCandyFromScreenPosition(screenPosition);

        if (clickedCandy == null)
            return;

        SelectCandy(clickedCandy);
    }

    void SelectCandy(Candy clickedCandy)
    {
        if (selectedCandy == null)
        {
            selectedCandy = clickedCandy;

            selectedCandy.transform.localScale =
                Vector3.one * 0.30f;

            return;
        }

        if (selectedCandy == clickedCandy)
        {
            selectedCandy.transform.localScale =
                Vector3.one * 0.25f;

            selectedCandy = null;

            return;
        }

        if (AreAdjacent(selectedCandy, clickedCandy))
        {
            selectedCandy.transform.localScale =
                Vector3.one * 0.25f;

            Candy firstCandy = selectedCandy;

            selectedCandy = null;

            StartCoroutine(
                TrySwap(
                    firstCandy,
                    clickedCandy
                )
            );
        }
        else
        {
            selectedCandy.transform.localScale =
                Vector3.one * 0.25f;

            selectedCandy = clickedCandy;

            selectedCandy.transform.localScale =
                Vector3.one * 0.30f;
        }
    }

    public void HandleSwipeInput(
        Vector2 startPosition,
        Vector2 swipe)
    {
        Candy startCandy =
            GetCandyFromScreenPosition(startPosition);

        if (startCandy == null)
            return;

        int targetColumn = startCandy.column;
        int targetRow = startCandy.row;

        if (Mathf.Abs(swipe.x) > Mathf.Abs(swipe.y))
        {
            if (swipe.x > 0)
            {
                targetColumn++;
            }
            else
            {
                targetColumn--;
            }
        }
        else
        {
            if (swipe.y > 0)
            {
                targetRow++;
            }
            else
            {
                targetRow--;
            }
        }

        if (targetColumn < 0 ||
            targetColumn >= width ||
            targetRow < 0 ||
            targetRow >= height)
        {
            return;
        }

        Candy targetCandy =
            candies[targetColumn, targetRow];

        if (targetCandy == null)
            return;

        StartCoroutine(
            TrySwap(
                startCandy,
                targetCandy
            )
        );
    }

    bool AreAdjacent(Candy candy1, Candy candy2)
    {
        int columnDifference =
            Mathf.Abs(candy1.column - candy2.column);

        int rowDifference =
            Mathf.Abs(candy1.row - candy2.row);

        return columnDifference + rowDifference == 1;
    }

    IEnumerator TrySwap(Candy candy1, Candy candy2)
    {
        isProcessing = true;

        SwapCandyData(candy1, candy2);

        yield return StartCoroutine(
            AnimateSwap(
                candy1,
                candy2
            )
        );

        List<Candy> matches = FindAllMatches();

        if (matches.Count == 0)
        {
            SwapCandyData(candy1, candy2);

            yield return StartCoroutine(
                AnimateSwap(
                    candy1,
                    candy2
                )
            );

            isProcessing = false;

            yield break;
        }

        gameManager.UseMove();

        yield return StartCoroutine(
            ProcessBoard()
        );

        gameManager.CheckGameOver();

        isProcessing = false;
    }

    void SwapCandyData(Candy candy1, Candy candy2)
    {
        int row1 = candy1.row;
        int column1 = candy1.column;

        int row2 = candy2.row;
        int column2 = candy2.column;

        candies[column1, row1] = candy2;
        candies[column2, row2] = candy1;

        candy1.row = row2;
        candy1.column = column2;

        candy2.row = row1;
        candy2.column = column1;
    }

    IEnumerator AnimateSwap(Candy candy1, Candy candy2)
    {
        Vector3 position1 =
            GetPosition(
                candy1.row,
                candy1.column
            );

        Vector3 position2 =
            GetPosition(
                candy2.row,
                candy2.column
            );

        StartCoroutine(
            candy1.MoveTo(
                position1,
                swapDuration
            )
        );

        StartCoroutine(
            candy2.MoveTo(
                position2,
                swapDuration
            )
        );

        yield return new WaitForSeconds(swapDuration);
    }

    IEnumerator ProcessBoard()
    {
        while (true)
        {
            List<Candy> matches = FindAllMatches();

            if (matches.Count == 0)
            {
                break;
            }

            gameManager.AddScore(matches.Count);

            RemoveMatches(matches);

            yield return new WaitForSeconds(0.15f);

            yield return StartCoroutine(
                DropCandies()
            );

            yield return StartCoroutine(
                RefillBoard()
            );
        }
    }

    List<Candy> FindAllMatches()
    {
        List<Candy> matches = new List<Candy>();

        for (int row = 0; row < height; row++)
        {
            int column = 0;

            while (column < width)
            {
                Candy currentCandy = candies[column, row];

                if (currentCandy == null)
                {
                    column++;
                    continue;
                }

                int matchLength = 1;

                while (
                    column + matchLength < width &&
                    candies[column + matchLength, row] != null &&
                    candies[column + matchLength, row].candyType ==
                    currentCandy.candyType)
                {
                    matchLength++;
                }

                if (matchLength >= 3)
                {
                    for (int i = 0; i < matchLength; i++)
                    {
                        Candy match =
                            candies[column + i, row];

                        if (!matches.Contains(match))
                        {
                            matches.Add(match);
                        }
                    }
                }

                column += matchLength;
            }
        }

        for (int column = 0; column < width; column++)
        {
            int row = 0;

            while (row < height)
            {
                Candy currentCandy = candies[column, row];

                if (currentCandy == null)
                {
                    row++;
                    continue;
                }

                int matchLength = 1;

                while (
                    row + matchLength < height &&
                    candies[column, row + matchLength] != null &&
                    candies[column, row + matchLength].candyType ==
                    currentCandy.candyType)
                {
                    matchLength++;
                }

                if (matchLength >= 3)
                {
                    for (int i = 0; i < matchLength; i++)
                    {
                        Candy match =
                            candies[column, row + i];

                        if (!matches.Contains(match))
                        {
                            matches.Add(match);
                        }
                    }
                }

                row += matchLength;
            }
        }

        return matches;
    }

    void RemoveMatches(List<Candy> matches)
    {
        foreach (Candy candy in matches)
        {
            if (candy == null)
                continue;

            candies[candy.column, candy.row] = null;

            Destroy(candy.gameObject);
        }
    }

    IEnumerator DropCandies()
    {
        bool candyMoved = false;

        for (int column = 0; column < width; column++)
        {
            int emptyRow = 0;

            for (int row = 0; row < height; row++)
            {
                Candy candy = candies[column, row];

                if (candy != null)
                {
                    if (row != emptyRow)
                    {
                        candies[column, emptyRow] = candy;
                        candies[column, row] = null;

                        candy.row = emptyRow;
                        candy.column = column;

                        Vector3 targetPosition =
                            GetPosition(
                                emptyRow,
                                column
                            );

                        StartCoroutine(
                            candy.MoveTo(
                                targetPosition,
                                fallDuration
                            )
                        );

                        candyMoved = true;
                    }

                    emptyRow++;
                }
            }
        }

        if (candyMoved)
        {
            yield return new WaitForSeconds(fallDuration);
        }
    }

    IEnumerator RefillBoard()
    {
        bool createdCandy = false;

        for (int column = 0; column < width; column++)
        {
            int spawnNumber = 0;

            for (int row = 0; row < height; row++)
            {
                if (candies[column, row] == null)
                {
                    int randomType =
                        Random.Range(
                            0,
                            candySprites.Length
                        );

                    Vector2 targetPosition =
                        GetPosition(
                            row,
                            column
                        );

                    Vector2 spawnPosition =
                        GetPosition(
                            height + spawnNumber,
                            column
                        );

                    Candy newCandy =
                        CreateCandyObject(
                            row,
                            column,
                            randomType,
                            spawnPosition
                        );

                    candies[column, row] = newCandy;

                    StartCoroutine(
                        newCandy.MoveTo(
                            targetPosition,
                            fallDuration
                        )
                    );

                    spawnNumber++;
                    createdCandy = true;
                }
            }
        }

        if (createdCandy)
        {
            yield return new WaitForSeconds(fallDuration);
        }
    }
}