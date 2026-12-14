//Wiktoria Burniak, Paweł Gardzijewski
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

namespace Game023
{
    public class MainMenu : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        [SerializeField] private float menuAnimationSpeed = 0.5f;

    private void Start()
    {
        Time.timeScale = menuAnimationSpeed;
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }

        // Update is called once per frame
        void Update()
        {

        }
        public void OnLevel1ButtonPressed()
        {
            StartCoroutine(StartGame("Level1"));
        }

        public void OnLevel2ButtonPressed()
        {
            StartCoroutine(StartGame("Level2"));
        }

        public void OnExitToDesktopButtonPressed()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
            Application.Quit();
        }

        private IEnumerator StartGame(string levelName)
        {
            yield return new WaitForSeconds(0.1f);
            SceneManager.LoadScene(levelName);
        }
    }
}
