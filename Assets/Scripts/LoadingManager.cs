using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoadingManager : MonoBehaviour
{
    public float loadingTime = 3.5f;

    IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(loadingTime);

        SceneManager.LoadScene("MainMenu");
    }
}