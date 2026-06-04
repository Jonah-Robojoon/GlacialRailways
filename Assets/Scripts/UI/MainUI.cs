using UnityEngine;

public class MainUI : MonoBehaviour
{
    public void TrackButtonClicked()
    {
        if (TrackBuilder.instance.Active == true)
        {
            TrackBuilder.instance.Active = false;
            return;
        }
        TrackBuilder.instance.Active = true;
    }

    public void RouteButtonClicked()
    {
        gameObject.SetActive(false);
        RouteUIManager.instance.EnableUI();
        TrackBuilder.instance.Active = false;
    }

    public void EnableMainUI()
    {
        gameObject.SetActive(true);
    }
}
