using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Scripts.Environment
{
    public class SceneReloader : MonoBehaviour
    {
        private void Update()
        {
            if(Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Single);
            }
        }
    }
}