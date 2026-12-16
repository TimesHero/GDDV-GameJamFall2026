using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathPopupHandler : MonoBehaviour // This is the death message that lets you restart the level
{
    GameObject deathPopupImage; // make sure it is the 1st child 

    bool isPopUpShown = false; // Does the death popup show?

    void Start()
    {
        deathPopupImage = this.transform.GetChild(0).gameObject; // gets the first child which should be the death popup image
        deathPopupImage.SetActive(false); // hide it
        isPopUpShown = false;
    }


    public void showDeathPopup()
    {
        deathPopupImage.SetActive(true); // show death popup
        isPopUpShown = true;
    }

    void Update()
    {
        if (InputManager.instance.jumpInput && isPopUpShown == true)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
