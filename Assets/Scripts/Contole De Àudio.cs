using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class ContoleDeÀudio : MonoBehaviour
{
    public int Volume;
    public int EfeitosSonoros;
    public bool Música;

    public Volume volumeSlider;
    public Efeitos  EfeitosSlider;
    public Toggle toggleMusica;
    public TextMeshPro textoMusica;

    void Start()
    {
        musica = toggleMusica.isOn;
        volume = (int)volumeSlider.value;
        efeitos sonoros = (int)efeitosSlider.value;


        if (musica == true)
        {
            textoMusica.text = "Ligado";
            textoMusica.color = Color.green;
            
        }
        else
        {
            textoMusica.text = "Desligado";
            textoMusica.color = Color.red;

        }
    
    }

}
