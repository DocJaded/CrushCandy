using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public enum GameState
{
    wait,
    move
}

public class Board : MonoBehaviour
{
    public bool feet;
    public GameState currentState = GameState.move;

    public int width;
    public int height;
    public int offset;
    private Board[,] allTiles;
    public GameObject tilePrefab;
    public GameObject[,] allDots;
    public GameObject[] dots;
    public Dot currentDot;
    public bool hasValidMoves = true;

    public GameObject destroyEffect;
    public GameObject feetDestroyEffect;
    private FindMatches findMatches;
    private SpriteRenderer leftSideImage;
    private SpriteRenderer rightSideImage;
    private Camera mainCamera;

    // Start is called before the first frame update
    void Start()
    {
        findMatches = FindObjectOfType<FindMatches>();
        allTiles = new Board[width, height];
        allDots = new GameObject[width, height];
        PrepareSideImagesForWebGL();
        SetUp();
        StartCoroutine(CheckValidMovesCo(0f));
    }

    // Update is called once per frame
    void Update()
    {
        PositionSideImagesInCameraView();
    }

    private void SetUp()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                Vector2 tempPosition = new Vector2(i, j + offset);
                GameObject backgroundTile = Instantiate(tilePrefab, tempPosition, Quaternion.identity) as GameObject;
                backgroundTile.transform.parent = this.transform;
                backgroundTile.name = "( " + i + ", " + j + " )";
                int dotToUse = Random.Range(0, dots.Length);
                int maxIterations = 0;

                while (MatchesAt(i, j, dots[dotToUse]) && maxIterations < 100)
                {
                    dotToUse = Random.Range(0, dots.Length);
                    maxIterations++;
                }
                maxIterations = 0;

                GameObject dot = Instantiate(dots[dotToUse], tempPosition, Quaternion.identity);
                dot.GetComponent<Dot>().row = j;
                dot.GetComponent<Dot>().column = i;
                dot.transform.parent = this.transform;
                dot.name = "( " + i + ", " + j + " )";

                allDots[i, j] = dot;
            }
        }

    }

    private bool MatchesAt(int column, int row, GameObject piece)
    {
        if (column > 1 && row > 1)  //Check for matches
        {
            if (allDots[column - 1, row].tag == piece.tag && allDots[column - 2, row].tag == piece.tag)
            {
                return true;
            }
            if (allDots[column, row - 1].tag == piece.tag && allDots[column, row - 2].tag == piece.tag)
            {
                return true;
            }

        }
        else if (column <= 1 || row <= 1)  //Check for matches
        {
            if (row > 1)
            {
                if (allDots[column, row - 1].tag == piece.tag && allDots[column, row - 2].tag == piece.tag)
                {
                    return true;
                }
            }
            if (column > 1)
            {
                if (allDots[column - 1, row].tag == piece.tag && allDots[column - 2, row].tag == piece.tag)
                {
                    return true;
                }
            }
        }
        return false;
    }

    private void DestroyMatchesAt(int column, int row)
    {
        if (allDots[column, row].GetComponent<Dot>().isMatched)
        {

            //How many elements are in the matched pieces list from findmatches?
            //if (findMatches.currentMatches.Count == 4 || findMatches.currentMatches.Count == 7)  //Change this to >4 because fuck you that's why
            if (findMatches.currentMatches.Count >= 4)
            {
                findMatches.CheckBombs();

            }
            findMatches.currentMatches.Remove(allDots[column, row]);
            
            //foreach (GameObject item in findMatches.currentMatches)
            //{
            //    if (item.tag == "Feetsies")
            //    {
            //        feet = true;
            //    }
            //    //else
            //    //{
            //    //    feet = false;
            //    //}
            //}
            if (feet == false)
            //else if (findMatches.GetComponent<Dot>().tag != "Feetsies")
            {
                GameObject particle = Instantiate(destroyEffect, allDots[column, row].transform.position, Quaternion.identity);
                Destroy(particle, 1f);
            }
            else if (feet == true)
            //if (findMatches.GetComponent<Dot>().tag == "Feetsies")
            {
                GameObject particle = Instantiate(feetDestroyEffect, allDots[column, row].transform.position, Quaternion.identity);
                Destroy(particle, 1f);
                Debug.Log("FUCK YEAH FEET");
                feet = false;

            }


            //Destroy(particle, .5f);
            Destroy(allDots[column, row]);
            allDots[column, row] = null;
            
        }
    }

    public void DestroyMatches()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (allDots[i, j] != null)
                {
                    DestroyMatchesAt(i, j);
                }
            }
        }
        StartCoroutine(DecreaseRowCo());
    }

    private IEnumerator DecreaseRowCo()
    {
        int nullCount = 0;
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (allDots[i, j] == null)
                {
                    nullCount++;
                }
                else if (nullCount > 0)
                {
                    allDots[i, j].GetComponent<Dot>().row -= nullCount;
                    allDots[i, j] = null;
                }
            }
            nullCount = 0;
        }
        yield return new WaitForSeconds(0.4f);
        StartCoroutine(FillBoardCo()); //--//
    }

    private void RefillBoard()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (allDots[i, j] == null)
                {
                    Vector2 tempPosition = new Vector2(i, j + offset);
                    int dotToUse = Random.Range(0, dots.Length);
                    GameObject piece = Instantiate(dots[dotToUse], tempPosition, Quaternion.identity);
                    allDots[i, j] = piece;
                    piece.GetComponent<Dot>().row = j;
                    piece.GetComponent<Dot>().column = i;
                }
            }
        }
    }

    private bool MatchesOnBoard()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (allDots[i, j] != null)
                {
                    if (allDots[i, j].GetComponent<Dot>().isMatched)
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }

    private IEnumerator FillBoardCo()
    {
        RefillBoard();
        yield return new WaitForSeconds(0.5f);
        findMatches.FindAllMatches();
        yield return new WaitForSeconds(0.25f);
        while (MatchesOnBoard())
        {
            yield return new WaitForSeconds(0.5f);
            DestroyMatches();
        }

        yield return new WaitForSeconds(0.5f);
        currentState = GameState.move;
        StartCoroutine(CheckValidMovesCo(0f));


    }

    private IEnumerator CheckValidMovesCo(float delay)
    {
        yield return new WaitForSeconds(delay);
        while (!BoardIsSettled())
        {
            yield return null;
        }
        CheckValidMoves();
    }

    private void CheckValidMoves()
    {
        hasValidMoves = HasValidMoves() || HasClickableBombs();
        if (!hasValidMoves)
        {
            SpawnRandomBombs(3);
            hasValidMoves = HasClickableBombs();
            Debug.Log("No valid moves. Spawned bombs.");
        }
    }

    private void PrepareSideImagesForWebGL()
    {
        mainCamera = Camera.main;
        if (mainCamera == null || !mainCamera.orthographic)
        {
            return;
        }

        leftSideImage = GetSpriteRenderer("ImageArea");
        rightSideImage = GetSpriteRenderer("CrushCandy");
        if (leftSideImage == null || rightSideImage == null)
        {
            return;
        }

        PrepareSideImage(leftSideImage);
        PrepareSideImage(rightSideImage);
        PositionSideImagesInCameraView();
    }

    private void PositionSideImagesInCameraView()
    {
        if (mainCamera == null || leftSideImage == null || rightSideImage == null)
        {
            return;
        }

        PositionSideImage(leftSideImage, 0.14f, 0.75f, 0.22f);
        PositionSideImage(rightSideImage, 0.86f, 0.75f, 0.22f);
    }

    private void PrepareSideImage(SpriteRenderer sideImage)
    {
        sideImage.enabled = true;
        sideImage.sortingOrder = 100;

        Vector3 position = sideImage.transform.position;
        position.z = -1f;
        sideImage.transform.position = position;
    }

    private void PositionSideImage(SpriteRenderer sideImage, float viewportX, float viewportY, float viewportHeight)
    {
        Vector3 viewportPosition = new Vector3(viewportX, viewportY, Mathf.Abs(mainCamera.transform.position.z - sideImage.transform.position.z));
        Vector3 worldPosition = mainCamera.ViewportToWorldPoint(viewportPosition);
        sideImage.transform.position = worldPosition;

        if (sideImage.sprite == null)
        {
            return;
        }

        float targetHeight = mainCamera.orthographicSize * 2f * viewportHeight;
        float spriteHeight = sideImage.sprite.bounds.size.y;
        if (spriteHeight <= 0)
        {
            return;
        }

        float scale = targetHeight / spriteHeight;
        sideImage.transform.localScale = new Vector3(scale, scale, sideImage.transform.localScale.z);
    }

    private SpriteRenderer GetSpriteRenderer(string objectName)
    {
        GameObject sceneObject = GameObject.Find(objectName);
        if (sceneObject == null)
        {
            return null;
        }

        return sceneObject.GetComponent<SpriteRenderer>();
    }

    private void SpawnRandomBombs(int bombCount)
    {
        List<Dot> availableDots = GetBombSpawnCandidates();

        for (int i = 0; i < bombCount && availableDots.Count > 0; i++)
        {
            int randomIndex = Random.Range(0, availableDots.Count);
            Dot dot = availableDots[randomIndex];
            availableDots.RemoveAt(randomIndex);

            if (Random.Range(0, 2) == 0)
            {
                dot.MakeRowBomb();
            }
            else
            {
                dot.MakeColumnBomb();
            }
        }
    }

    private List<Dot> GetBombSpawnCandidates()
    {
        List<Dot> candidates = new List<Dot>();

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (allDots[i, j] == null || !IsDotSettledAt(i, j))
                {
                    continue;
                }

                Dot dot = allDots[i, j].GetComponent<Dot>();
                if (!dot.isRowBomb && !dot.isColumnBomb)
                {
                    candidates.Add(dot);
                }
            }
        }

        return candidates;
    }

    private bool HasClickableBombs()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (allDots[i, j] == null || !IsDotSettledAt(i, j))
                {
                    continue;
                }

                Dot dot = allDots[i, j].GetComponent<Dot>();
                if (dot.isRowBomb || dot.isColumnBomb)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private bool HasValidMoves()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (allDots[i, j] == null || !IsDotSettledAt(i, j))
                {
                    continue;
                }

                if (i < width - 1 && allDots[i + 1, j] != null && IsDotSettledAt(i + 1, j))
                {
                    if (SwapCreatesMatch(i, j, i + 1, j))
                    {
                        return true;
                    }
                }

                if (j < height - 1 && allDots[i, j + 1] != null && IsDotSettledAt(i, j + 1))
                {
                    if (SwapCreatesMatch(i, j, i, j + 1))
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    private bool BoardIsSettled()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (allDots[i, j] == null || !IsDotSettledAt(i, j))
                {
                    return false;
                }
            }
        }

        return true;
    }

    private bool SwapCreatesMatch(int columnA, int rowA, int columnB, int rowB)
    {
        string tagA = allDots[columnA, rowA].tag;
        string tagB = allDots[columnB, rowB].tag;

        if (tagA == tagB)
        {
            return false;
        }

        return HasMatchAtAfterSwap(columnA, rowA, tagB, columnA, rowA, tagA, columnB, rowB, tagB)
            || HasMatchAtAfterSwap(columnB, rowB, tagA, columnA, rowA, tagA, columnB, rowB, tagB);
    }

    private bool HasMatchAtAfterSwap(
        int column,
        int row,
        string targetTag,
        int columnA,
        int rowA,
        string tagA,
        int columnB,
        int rowB,
        string tagB)
    {
        int horizontalCount = 1
            + CountMatchingInDirection(column, row, -1, 0, targetTag, columnA, rowA, tagA, columnB, rowB, tagB)
            + CountMatchingInDirection(column, row, 1, 0, targetTag, columnA, rowA, tagA, columnB, rowB, tagB);

        if (horizontalCount >= 3)
        {
            return true;
        }

        int verticalCount = 1
            + CountMatchingInDirection(column, row, 0, -1, targetTag, columnA, rowA, tagA, columnB, rowB, tagB)
            + CountMatchingInDirection(column, row, 0, 1, targetTag, columnA, rowA, tagA, columnB, rowB, tagB);

        return verticalCount >= 3;
    }

    private int CountMatchingInDirection(
        int column,
        int row,
        int columnStep,
        int rowStep,
        string targetTag,
        int columnA,
        int rowA,
        string tagA,
        int columnB,
        int rowB,
        string tagB)
    {
        int count = 0;
        int nextColumn = column + columnStep;
        int nextRow = row + rowStep;

        while (nextColumn >= 0 && nextColumn < width && nextRow >= 0 && nextRow < height)
        {
            string nextTag = GetTagAfterSwap(nextColumn, nextRow, columnA, rowA, tagA, columnB, rowB, tagB);
            if (nextTag != targetTag)
            {
                break;
            }

            count++;
            nextColumn += columnStep;
            nextRow += rowStep;
        }

        return count;
    }

    private string GetTagAfterSwap(int column, int row, int columnA, int rowA, string tagA, int columnB, int rowB, string tagB)
    {
        if (column == columnA && row == rowA)
        {
            return tagB;
        }

        if (column == columnB && row == rowB)
        {
            return tagA;
        }

        if (allDots[column, row] == null)
        {
            return null;
        }

        return allDots[column, row].tag;
    }

    private bool IsDotSettledAt(int column, int row)
    {
        Vector2 position = allDots[column, row].transform.position;
        return Mathf.Abs(position.x - column) <= 0.01f && Mathf.Abs(position.y - row) <= 0.01f;
    }

}
