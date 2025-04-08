using UnityEngine;
using UnityEngine.UI;

public class PageController : MonoBehaviour
{
    public Sprite[] pages;         // Array of page sprites
    public Image displayImage;     // UI Image where the page is shown

    private int currentPageIndex = 0;

    void Start()
    {
        ShowPage(currentPageIndex);
    }

    public void NextPage()
    {
        if (currentPageIndex < pages.Length - 1)
        {
            currentPageIndex++;
            ShowPage(currentPageIndex);
        }
    }

    public void PreviousPage()
    {
        if (currentPageIndex > 0)
        {
            currentPageIndex--;
            ShowPage(currentPageIndex);
        }
    }

    public void ResetToFirstPage()
    {
        currentPageIndex = 0;
        ShowPage(currentPageIndex);
    }

    private void ShowPage(int index)
    {
        displayImage.sprite = pages[index];
    }
}
