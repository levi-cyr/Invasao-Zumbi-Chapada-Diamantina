using UnityEngine;
using UnityEngine.UI;

public class PlayerAppearance : MonoBehaviour
{
    [Header("Configuração dos Personagens")]
    public RuntimeAnimatorController[] characterAnimators; // 0 = Personagem 1, 1 = Personagem 2
    public Sprite[] characterPortraits; // Sprites de rosto para o HUD

    [Header("Referência UI")]
    public Image portraitImage; // Arraste o objeto Portrait (ou Mask/Imagem do rosto) da UI

    private void Start()
    {
        int selectedIndex = PlayerPrefs.GetInt("SelectedCharacter", 0);

        Animator anim = GetComponent<Animator>();
        if (anim != null && selectedIndex < characterAnimators.Length)
        {
            anim.runtimeAnimatorController = characterAnimators[selectedIndex];
        }

        if (portraitImage != null && selectedIndex < characterPortraits.Length)
        {
            portraitImage.sprite = characterPortraits[selectedIndex];
        }
    }
}
