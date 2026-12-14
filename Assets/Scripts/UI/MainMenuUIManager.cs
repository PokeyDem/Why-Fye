using System.Collections.Generic;
using Managers;
using UnityEngine;

namespace UI
{
    public class MainMenuUIManager : MonoBehaviour
    {
        [Tooltip("Parent object of the each sub menu UI")]
        [SerializeField] private CanvasGroup levelMenuElements;
        [SerializeField] private CanvasGroup mainManuElements;
        [SerializeField] private CanvasGroup creditsMenuElements;
        [SerializeField] private CanvasGroup controlsMenuElements;
        [SerializeField] private CanvasGroup settingMenuElements;
        [SerializeField] private CanvasGroup stagesMenuElements;
    
        [SerializeField] private List<LevelButtonBehaviour> levelButtons = new List<LevelButtonBehaviour>();
    
        [Tooltip("Colors and alphas for the level buttons")]
        [SerializeField] private Color unlockedTextColor;
        [SerializeField] private Color lockedTextColor;
        [SerializeField] private Color unlockedLevelButtonColor;
        [SerializeField] private Color lockedLevelButtonColor;
        [SerializeField] private Color completedLevelButtonColor;
    
        [SerializeField] private List<StageButtonBehaviour> stageButtons = new List<StageButtonBehaviour>();
   
        private List<StageLevelsData> _stagesAndLevelsData;
        private bool _buttonsInitialized = false;

        public void ValidateStageButtons(List<StageLevelsData> completedStages)
        {
            if (!_buttonsInitialized)
            {
                InitializeButtons();
                _buttonsInitialized = true;
            }
        
            _stagesAndLevelsData = completedStages;
            for (int i = 0; i < completedStages.Count; i++)
            {
                if (completedStages[i].completedLevels[^1])
                {
                    var stage = completedStages[i];
                    stage.isStageCompleted = true;
                    completedStages[i] = stage;
                }
                if (i > 0 && completedStages[i - 1].isStageCompleted)
                {
                    var stage = completedStages[i];
                    stage.isStageUnlocked = true;
                    completedStages[i] = stage;
                }
                
                if (completedStages[i].isStageUnlocked)
                {
                    Debug.Log("Stage " + i + " is unlocked");
                    stageButtons[i].UnlockButton();
                }
                else
                {
                    Debug.Log("Stage " + i + " is locked");
                    stageButtons[i].LockButton();
                }
            }
        }

        private void InitializeButtons()
        {
            foreach (var levelButtonBehaviour in levelButtons)
            {
                levelButtonBehaviour.Initialize(unlockedTextColor, lockedTextColor, unlockedLevelButtonColor, lockedLevelButtonColor, completedLevelButtonColor);
            }
        }

        public void ValidateLevelButtons(int stageNum)
        {
            for (int i = 0; i < levelButtons.Count; i++)
            {
                levelButtons[i].gameObject.SetActive(true);

                if (!_stagesAndLevelsData[stageNum].unlockedLevels[i])
                {
                    levelButtons[i].LockButton();
                    continue;
                }

                if (_stagesAndLevelsData[stageNum].unlockedLevels[i] || i == 0)
                {
                    levelButtons[i].UnlockButton();
                }

                if (_stagesAndLevelsData[stageNum].completedLevels[i])
                {
                    levelButtons[i].SetCompleted();
                }
            }
        }
    
        public void EnableMainMenuElements()
        {
            mainManuElements.alpha = 1;
            mainManuElements.interactable = true;
            mainManuElements.blocksRaycasts = true;
        }

        public void DisableMainMenuElements()
        {
            mainManuElements.alpha = 0;
            mainManuElements.interactable = false;
            mainManuElements.blocksRaycasts = false;
        }
    
        public void EnableLevelMenuElements()
        {
            levelMenuElements.alpha = 1;
            levelMenuElements.interactable = true;
            levelMenuElements.blocksRaycasts = true;
        }

        private void DisableLevelMenuElements()
        {
            levelMenuElements.alpha = 0;
            levelMenuElements.interactable = false;
            levelMenuElements.blocksRaycasts = false;
        }

        public void EnableCreditsMenuElements()
        {
            creditsMenuElements.alpha = 1;
            creditsMenuElements.interactable = true;
            creditsMenuElements.blocksRaycasts = true;
        }

        private void DisableCreditsMenuElements()
        {
            creditsMenuElements.alpha = 0;
            creditsMenuElements.interactable = false;
            creditsMenuElements.blocksRaycasts = false;
        }

        public void EnableControlsMenuElements()
        {
            controlsMenuElements.alpha = 1;
            controlsMenuElements.interactable = true;
            controlsMenuElements.blocksRaycasts = true;
        }

        private void DisableControlsMenuElements()
        {
            controlsMenuElements.alpha = 0;
            controlsMenuElements.interactable = false;
            controlsMenuElements.blocksRaycasts = false;
        }

        public void EnableSettingsMenuElements()
        {
            settingMenuElements.alpha = 1;
            settingMenuElements.interactable = true;
            settingMenuElements.blocksRaycasts = true;
        }

        private void DisableSettingsMenuElements()
        {
            settingMenuElements.alpha = 0;
            settingMenuElements.interactable = false;
            settingMenuElements.blocksRaycasts = false;
        }

        public void EnableStagesMenuElements()
        {
            stagesMenuElements.alpha = 1;
            stagesMenuElements.interactable = true;
            stagesMenuElements.blocksRaycasts = true;
        }

        private void DisableStagesMenuElements()
        {
            stagesMenuElements.alpha = 0;
            stagesMenuElements.interactable = false;
            stagesMenuElements.blocksRaycasts = false;
        }

        public void DisableAllSubMenus()
        {
            DisableLevelMenuElements();
            DisableCreditsMenuElements();
            DisableControlsMenuElements();
            DisableSettingsMenuElements();
            DisableStagesMenuElements();
        }
    }
}
