using UnityEngine;
using UnityEngine.SceneManagement;
public class GameOver : MonoBehaviour
{
  public void ReloadScene()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
