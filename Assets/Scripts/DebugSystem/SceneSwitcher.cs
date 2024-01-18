using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Scripts.Environment
{
    public class SceneSwitcher : MonoBehaviour
    {
        private void Update()
        {
            if(Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Single);
            }

            if(Input.GetKeyDown(KeyCode.Alpha0))
            {
                SceneManager.LoadScene(0, LoadSceneMode.Single);
            }

            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                SceneManager.LoadScene(1, LoadSceneMode.Single);
            }
        }
    }
}