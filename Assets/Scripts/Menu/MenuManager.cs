using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("Scene settings")]
    public string cena;

    [Header("Extra screen")]
    public GameObject controlScreen;
    public GameObject ruleScreen;
    public GameObject characterSelectScreen;

    public void OpenCharacterSelect() // Ligue no botão Play principal
    {
        characterSelectScreen.SetActive(true);
    }

    public void CloseCharacterSelect() // Ligue no botão X dessa tela
    {
        characterSelectScreen.SetActive(false);
    }

    public void SelectCharacterAndPlay(int characterIndex) // 0 = Personagem 1, 1 = Personagem 2
    {
        PlayerPrefs.SetInt("SelectedCharacter", characterIndex);
        PlayerPrefs.Save();
        SceneManager.LoadScene(cena);
    }

    public void OpenControls()
    {
        controlScreen.SetActive(true);
    }

    public void CloseControls()
    {
        controlScreen.SetActive(false);
    }

    public void OpenRules()
    {
        ruleScreen.SetActive(true);
    }

    public void CloseRules()
    {
        ruleScreen.SetActive(false);
    }
}
