using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TabControl : MonoBehaviour
{
    public Image[] tabImages;
    public GameObject[] pages;

    void Start()
    {
      ActivateTab(0);  
    }

    

    public void ActivateTab(int tabNo)
{
    int count = Mathf.Min(pages.Length, tabImages.Length);

    for (int i = 0; i < count; i++)
    {
        if (pages[i] != null)
            pages[i].SetActive(false);

        if (tabImages[i] != null)
            tabImages[i].color = Color.grey;
    }

    if (tabNo < count)
    {
        if (pages[tabNo] != null)
            pages[tabNo].SetActive(true);

        if (tabImages[tabNo] != null)
            tabImages[tabNo].color = Color.white;
    }
    else
    {
        Debug.LogWarning("TabControl: Tried to activate tab " + tabNo + " but it's out of range.");
    }
}

}
