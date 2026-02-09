using UnityEngine;

public class OpenURL : MonoBehaviour
{
    public string url;

    public void AbrirLink()
    {
        Application.OpenURL(url);
    }
}
