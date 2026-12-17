using System;
using System.Collections;
using Managers;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Systems
{
    public class SceneLoader : MonoBehaviour
    {
        [SerializeField] private SceneTransitionManager sceneTransitionManager;
        [SerializeField] private String baseLevelName;
        [SerializeField] private String levelName;
        [SerializeField] private String mainMenuLevelName;

        private int _currentSceneIndex;
        private int _previousSceneIndex;
        public void SwitchLevelEnv(int previousStageIndex, int stageIndex, int previousLevelIndex, int levelIndex, Action onCleanUp, Action onInitialization, bool isInitialBoot)
        {
     
            _currentSceneIndex = (stageIndex + 1) * 10 + levelIndex;
            _previousSceneIndex = (previousStageIndex + 1) * 10 + previousLevelIndex;
            StartCoroutine(LoadSequenceCoroutine(_currentSceneIndex, onCleanUp, onInitialization, isInitialBoot));
        }

        public void LoadMainMenuLevel()
        {
            StartCoroutine(LoadMainMenuSequence());
        }

        private IEnumerator LoadSequenceCoroutine(int index, Action onCleanUp, Action onInitialization, bool isInitialBoot)
        {
            if (!isInitialBoot)
            {
                yield return StartCoroutine(sceneTransitionManager.PlayFadeOut());
            }

            if (index-1 > 0 && !isInitialBoot)
            {
                onCleanUp?.Invoke();
                string sceneToUnload = levelName + _previousSceneIndex + "_Env";
                Debug.Log("Unloading scene: " + sceneToUnload + " | Previous Index: " + _previousSceneIndex + " | Current Index: " + index);
                AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(sceneToUnload);
                yield return unloadOp;
            }
            else
            {
                Debug.Log("No previous scene to unload, index: " + index + " IsInitialBoot: " + isInitialBoot + "");
            }
        
            string sceneToLoad = levelName + index + "_Env";
            AsyncOperation loadOp = SceneManager.LoadSceneAsync(sceneToLoad, LoadSceneMode.Additive);

            while (!loadOp.isDone)
            {
                yield return null;
            }
        
            onInitialization?.Invoke();
        
            yield return StartCoroutine(sceneTransitionManager.PlayFadeIn());
        }

        private IEnumerator LoadMainMenuSequence()
        {
            yield return StartCoroutine(sceneTransitionManager.PlayFadeOut());
        
            AsyncOperation loadOp = SceneManager.LoadSceneAsync(mainMenuLevelName, LoadSceneMode.Single);

            while (!loadOp.isDone)
            {
                yield return null;
            }
        
            yield return StartCoroutine(sceneTransitionManager.PlayFadeIn());
        }
  
    }
}
