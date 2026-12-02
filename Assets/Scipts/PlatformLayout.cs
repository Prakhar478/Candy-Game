using UnityEngine;

public class PlatformLayout : MonoBehaviour
{
    public GameObject mobileBackground;
    public GameObject pcBackground;

    public GameObject mobileHUD;
    public GameObject pcHUD;

    void Start()
    {
        ApplyLayout();
    }

    void ApplyLayout()
    {
        bool portrait =
            Screen.height > Screen.width;

        if (portrait)
        {
            mobileBackground.SetActive(true);
            pcBackground.SetActive(false);

            mobileHUD.SetActive(true);
            pcHUD.SetActive(false);
        }
        else
        {
            mobileBackground.SetActive(false);
            pcBackground.SetActive(true);

            mobileHUD.SetActive(false);
            pcHUD.SetActive(true);
        }
    }
}