using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class FindMatches : MonoBehaviour
{
    private Board board;
    public SpriteRenderer matchedImageArea;
    public List<GameObject> currentMatches = new List<GameObject>();
    private Vector2 matchedImageAreaSize;

    // Start is called before the first frame update
    void Start()
    {
        board = FindObjectOfType<Board>();
        if (matchedImageArea == null)
        {
            GameObject imageArea = GameObject.Find("ImageArea");
            if (imageArea != null)
            {
                matchedImageArea = imageArea.GetComponent<SpriteRenderer>();
            }
        }

        if (matchedImageArea != null)
        {
            matchedImageAreaSize = matchedImageArea.bounds.size;
        }
    }

    public void FindAllMatches()
    {
        StartCoroutine(FindAllMatchesCo());
    }

    private IEnumerator FindAllMatchesCo()
    {
        yield return new WaitForSeconds(0.2f);
        currentMatches.Clear();
        ClearMatchedFlags();
        for (int i = 0; i < board.width; i++)
        {
            for (int j = 0; j < board.height; j++)
            {
                GameObject currentDot = board.allDots[i, j];
                if (currentDot != null)
                {
                    if (!IsSettledAt(currentDot, i, j))
                    {
                        continue;
                    }
                    if (i > 0 && i < board.width - 1)
                    {
                        GameObject leftDot = board.allDots[i - 1, j];
                        GameObject rightDot = board.allDots[i + 1, j];
                        if (leftDot != null && rightDot != null)
                        {
                            if (IsSettledAt(leftDot, i - 1, j)
                                && IsSettledAt(rightDot, i + 1, j)
                                && leftDot.tag == currentDot.tag
                                && rightDot.tag == currentDot.tag)
                             //(upDot.tag   == currentDot.tag && downDot.tag  == currentDot.tag)
                            {
                                ShowMatchedImage(currentDot);
                                //Feet fuckery here

                                if (currentDot.tag == "Feetsies" || leftDot.tag == "Feetsies" || rightDot.tag == "Feetsies")
                                {
                                    board.feet = true;
                                }

                                //End feet fuckery

                                if (currentDot.GetComponent<Dot>().isRowBomb
                                   || leftDot.GetComponent<Dot>().isRowBomb
                                   || rightDot.GetComponent<Dot>().isRowBomb)
                                {
                                    AddToCurrentMatches(GetRowPieces(j));
                                }

                                //Column bombs
                                if (currentDot.GetComponent<Dot>().isColumnBomb)
                                {
                                    AddToCurrentMatches(GetColumnPieces(i));
                                }

                                if (leftDot.GetComponent<Dot>().isColumnBomb)
                                {
                                    AddToCurrentMatches(GetColumnPieces(i -1));
                                }

                                if (rightDot.GetComponent<Dot>().isColumnBomb)
                                {
                                    AddToCurrentMatches(GetColumnPieces(i + 1));
                                }

                                

                                //Stuff n things
                                if (!currentMatches.Contains(leftDot))
                                {
                                    currentMatches.Add(leftDot);
                                }
                                leftDot.GetComponent<Dot>().isMatched = true;

                                if (!currentMatches.Contains(rightDot))
                                {
                                    currentMatches.Add(rightDot);
                                }
                                rightDot.GetComponent<Dot>().isMatched = true;

                                if (!currentMatches.Contains(currentDot))
                                {
                                    currentMatches.Add(currentDot);
                                }
                                currentDot.GetComponent<Dot>().isMatched = true;
                            }
                        }


                    }
                    if (j > 0 && j < board.height - 1)
                    {
                        GameObject upDot = board.allDots[i, j + 1];
                        GameObject downDot = board.allDots[i, j - 1];
                        if (upDot != null && downDot != null)
                        {
                            if (IsSettledAt(upDot, i, j + 1)
                                && IsSettledAt(downDot, i, j - 1)
                                && upDot.tag == currentDot.tag
                                && downDot.tag == currentDot.tag)
                            {
                                ShowMatchedImage(currentDot);
                                //Feet fuckery here

                                if (currentDot.tag == "Feetsies")
                                {
                                    board.feet = true;
                                }

                                //End feet fuckery

                                if (currentDot.GetComponent<Dot>().isColumnBomb
                                   || upDot.GetComponent<Dot>().isColumnBomb
                                   || downDot.GetComponent<Dot>().isColumnBomb)
                                {
                                    AddToCurrentMatches(GetColumnPieces(i));
                                }

                                //row bombs

                                if (currentDot.GetComponent<Dot>().isRowBomb)
                                {
                                    AddToCurrentMatches(GetRowPieces(j));
                                }

                                if (upDot.GetComponent<Dot>().isRowBomb)
                                {
                                    AddToCurrentMatches(GetRowPieces(j + 1));
                                }

                                if (downDot.GetComponent<Dot>().isRowBomb)
                                {
                                    AddToCurrentMatches(GetRowPieces(j -1));
                                }

                                //Stuff n things

                                if (!currentMatches.Contains(upDot))
                                {
                                    currentMatches.Add(upDot);
                                }
                                upDot.GetComponent<Dot>().isMatched = true;

                                if (!currentMatches.Contains(downDot))
                                {
                                    currentMatches.Add(downDot);
                                }
                                downDot.GetComponent<Dot>().isMatched = true;

                                if (!currentMatches.Contains(currentDot))
                                {
                                    currentMatches.Add(currentDot);
                                }
                                currentDot.GetComponent<Dot>().isMatched = true;
                            }
                        }

                    }
                    
                }
                currentDot = null; //FUCK NO THIS PROBABLY BREAKS SHIT
            }
            
        }

    }

    private bool IsSettledAt(GameObject dot, int column, int row)
    {
        Vector2 position = dot.transform.position;
        return Mathf.Abs(position.x - column) <= 0.01f && Mathf.Abs(position.y - row) <= 0.01f;
    }

    private void ClearMatchedFlags()
    {
        for (int i = 0; i < board.width; i++)
        {
            for (int j = 0; j < board.height; j++)
            {
                if (board.allDots[i, j] != null)
                {
                    board.allDots[i, j].GetComponent<Dot>().isMatched = false;
                }
            }
        }
    }

    public void ActivateBomb(Dot bomb)
    {
        currentMatches.Clear();
        ClearMatchedFlags();
        ShowMatchedImage(bomb.gameObject);

        if (bomb.isRowBomb)
        {
            AddToCurrentMatches(GetRowPieces(bomb.row));
        }

        if (bomb.isColumnBomb)
        {
            AddToCurrentMatches(GetColumnPieces(bomb.column));
        }
    }

    private void ShowMatchedImage(GameObject matchedDot)
    {
        if (matchedImageArea == null)
        {
            return;
        }

        SpriteRenderer matchedDotRenderer = matchedDot.GetComponent<SpriteRenderer>();
        if (matchedDotRenderer == null || matchedDotRenderer.sprite == null)
        {
            return;
        }

        matchedImageArea.sprite = matchedDotRenderer.sprite;
        FitMatchedImageToArea();
    }

    private void FitMatchedImageToArea()
    {
        if (matchedImageAreaSize.x <= 0 || matchedImageAreaSize.y <= 0 || matchedImageArea.sprite == null)
        {
            return;
        }

        Vector2 spriteSize = matchedImageArea.sprite.bounds.size;
        float scale = Mathf.Min(matchedImageAreaSize.x / spriteSize.x, matchedImageAreaSize.y / spriteSize.y);
        matchedImageArea.transform.localScale = new Vector3(scale, scale, matchedImageArea.transform.localScale.z);
    }

    private void AddToCurrentMatches(List<GameObject> dots)
    {
        foreach (GameObject dot in dots)
        {
            if (!currentMatches.Contains(dot))
            {
                currentMatches.Add(dot);
            }
        }
    }

    List<GameObject> GetColumnPieces(int column)
    {
        List<GameObject> dots = new List<GameObject>();

        for (int i = 0; i < board.height; i++)
        {
            if (board.allDots[column, i] != null)
            {
                dots.Add(board.allDots[column, i]);
                board.allDots[column, i].GetComponent<Dot>().isMatched = true;
            }
        }


        return dots;
    }

    List<GameObject> GetRowPieces(int row)
    {
        List<GameObject> dots = new List<GameObject>();

        for (int i = 0; i < board.width; i++)
        {
            if (board.allDots[i, row] != null)
            {
                dots.Add(board.allDots[i, row]);
                board.allDots[i, row].GetComponent<Dot>().isMatched = true;
            }
        }


        return dots;
    }

    public void CheckBombs()
    {
        //Did the player move something?

        if (board.currentDot != null)
        {
            //Is the piece they moved currently matched?
            if (board.currentDot.isMatched)
            {
                //make it unmatched
                board.currentDot.isMatched = false;
                //decide what kind of bomb to make
                int typeOfBomb = Random.Range(0, 100);
                if (typeOfBomb < 50)
                {
                    //Make a row bomb
                    board.currentDot.MakeRowBomb();
                }
                else if (typeOfBomb >= 50)
                {
                    //Make a column bomb
                    board.currentDot.MakeColumnBomb();
                }


            }
            //Is the other piece matched?
            else if (board.currentDot.otherDot != null)
            {

            }
        }
    }
}
