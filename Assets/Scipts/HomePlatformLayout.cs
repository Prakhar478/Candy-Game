using UnityEngine;

public class HomePlatformLayout : MonoBehaviour
{
    public GameObject mobileHome;
    public GameObject pcHome;

    void Start()
    {
        SetLayout();
    }

    void SetLayout()
    {
        bool isPortrait =
            Screen.height > Screen.width;

        if (isPortrait)
        {
            mobileHome.SetActive(true);
            pcHome.SetActive(false);
        }
        else
        {
            mobileHome.SetActive(false);
            pcHome.SetActive(true);
        }
    }
}