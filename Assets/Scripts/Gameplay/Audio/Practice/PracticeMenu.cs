using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Gameplay.Audio.Practice
{
    public class PracticeMenu : MonoBehaviour
    {
        [SerializeField] private GameplayData gameplayData;
        [SerializeField] private PracticeTimeline timeline;

        [Header("Speed")]
        [SerializeField] private SpeedSlider speedSlider;
        [SerializeField] private TMP_Text speedText;

        [Header("Repeat")]
        [SerializeField] private GameObject repeatOff;
        [SerializeField] private GameObject repeatOn;
        [SerializeField] private Button repeatOffButton;
        [SerializeField] private Button repeatOnButton;
        [SerializeField] private Button repeatFromButton;
        [SerializeField] private Button repeatToButton;
        
        [Header("Timing")]
        [SerializeField] private Button backButton;
        [SerializeField] private Button forwardButton;
        
        private int repeatToTiming;
        private int repeatFromTiming;
        private bool repeat;

        private void Awake()
        {
            gameplayData.AudioClip.OnValueChange += OnClipChange;
            if (gameplayData.AudioClip.Value != null)
            {
                OnClipChange(gameplayData.AudioClip.Value);
            }

            speedSlider.OnValueChanged += OnSpeedChange;
            repeatOffButton.onClick.AddListener(TurnRepeatOff);
            repeatOnButton.onClick.AddListener(TurnRepeatOn);
            repeatFromButton.onClick.AddListener(SetRepeatFrom);
            repeatToButton.onClick.AddListener(SetRepeatTo);
            backButton.onClick.AddListener(JumpBack);
            forwardButton.onClick.AddListener(JumpForward);
        }

        private void OnDestroy()
        {
            gameplayData.AudioClip.OnValueChange -= OnClipChange;
            gameplayData.OnGameplayUpdate -= CheckRepeat;
            speedSlider.OnValueChanged -= OnSpeedChange;
            repeatOffButton.onClick.RemoveListener(TurnRepeatOff);
            repeatOnButton.onClick.RemoveListener(TurnRepeatOn);
            repeatFromButton.onClick.RemoveListener(SetRepeatFrom);
            repeatToButton.onClick.RemoveListener(SetRepeatTo);
            backButton.onClick.RemoveListener(JumpBack);
            forwardButton.onClick.RemoveListener(JumpForward);
        }

        private void OnClipChange(AudioClip clip)
        {
            timeline.LoadWaveformFor(clip);
            repeatFromTiming = 0;
            repeatToTiming = Mathf.RoundToInt(clip.length * 1000);
            UpdateRepeatRange();
        }

        private void OnSpeedChange(float speed)
        {
            speedText.text = speed.ToString("f2") + "x";
            gameplayData.PlaybackSpeed.Value = speed;
        }

        private void TurnRepeatOff()
        {
            repeat = false;
            repeatOff.SetActive(true);
            repeatOn.SetActive(false);
            UpdateRepeatRange();
            gameplayData.OnGameplayUpdate -= CheckRepeat;
        }

        private void TurnRepeatOn()
        {
            repeat = true;
            repeatOff.SetActive(false);
            repeatOn.SetActive(true);
            UpdateRepeatRange();
            gameplayData.OnGameplayUpdate += CheckRepeat;
        }

        private void SetRepeatFrom()
        {
            repeatFromTiming = Services.Audio.AudioTiming;
            UpdateRepeatRange();
        }

        private void SetRepeatTo()
        {
            repeatToTiming = Services.Audio.AudioTiming;
            UpdateRepeatRange();
        }

        private void UpdateRepeatRange()
        {
            if (repeatFromTiming > repeatToTiming)
            {
                (repeatFromTiming, repeatToTiming) = (repeatToTiming, repeatFromTiming);
            }

            repeatToTiming = Mathf.Clamp(repeatToTiming, repeatFromTiming + 1000, Services.Audio.AudioLength);
            repeatFromTiming = Mathf.Clamp(repeatFromTiming, 0, repeatToTiming - 1000);
            timeline.SetRepeatRange(repeat, repeatFromTiming, repeatToTiming);
        }

        private void CheckRepeat(int chartTiming)
        {
            int timing = Services.Audio.AudioTiming;
            int length = Services.Audio.AudioLength;
            bool outsideRange = timing < repeatFromTiming - 200 * gameplayData.PlaybackSpeed.Value || timing > repeatToTiming;
            bool audioEnd = timing >= length - 100 && repeatToTiming >= length - 100;
            if ((Services.Audio.IsPlaying && outsideRange) || (audioEnd && !gameObject.activeInHierarchy))
            {
                Services.Audio.Pause();
                Services.Audio.PlayWithDelay(repeatFromTiming, 200);
            }
        }

        private void JumpBack()
        {
            int timing = Services.Audio.AudioTiming;
            int duration = JumpDuration(gameplayData.PlaybackSpeed.Value);
            int newTiming = Mathf.Clamp(timing - duration, 0, Services.Audio.AudioLength);
            Services.Audio.AudioTiming = newTiming;
            Services.Audio.SetResumeAt(newTiming);
        }

        private void JumpForward()
        {
            int timing = Services.Audio.AudioTiming;
            int duration = JumpDuration(gameplayData.PlaybackSpeed.Value);
            int newTiming = Mathf.Clamp(timing + duration, 0, Services.Audio.AudioLength);
            Services.Audio.AudioTiming = newTiming;
            Services.Audio.SetResumeAt(newTiming);
        }

        private int JumpDuration(float speed)
        {
            return Mathf.RoundToInt(5000 * speed);
        }
    }
}