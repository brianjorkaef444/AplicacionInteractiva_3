using UnityEngine;

public class ControladorEnlaces : MonoBehaviour
{
    public void AbrirGoogle()
    {
        Application.OpenURL("https://www.google.com");
    }

    public void AbrirYoutube()
    {
        Application.OpenURL("https://www.youtube.com");
    }

    public void AbrirFacebook()
    {
        Application.OpenURL("https://www.facebook.com");
    }
}
