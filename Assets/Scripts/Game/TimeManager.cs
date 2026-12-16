using UnityEngine;
using TMPro;
using UnityEngine.Events;

public class TimeManager : MonoBehaviour
{
    private bool _timeRunning = false;

    private float _currentTime;
    private float _maxTime;
    [SerializeField]
    private TMP_Text _timeText;
    [SerializeField]
    private TMP_Text _moreTimeText;

    private bool _tickingTimeStarted = false;
    [SerializeField]
    private AudioClip _tickingSfx;

    [HideInInspector]
    public UnityEvent OnTimesUp;

    void OnEnable()
    {
        GameController.Instance.OnGameStateChanged += GameStateChanged;
    }

    void OnDisable()
    {
        GameController.Instance.OnGameStateChanged -= GameStateChanged;
    }

    public void Init(float maxTime)
    {
        _maxTime = maxTime;
        _currentTime = maxTime;
        _timeText.text = maxTime.ToString("0");
    }

    void Update()
    {
        if (!_timeRunning)
            return;

        if(_currentTime > 0f)
        {
            _currentTime -= Time.deltaTime;
            _timeText.text = _currentTime.ToString("0");

            if(!_tickingTimeStarted && _currentTime <= 10f)
            {
                _tickingTimeStarted = true;
                _timeText.GetComponent<Animator>().SetBool("ticking", true);
                AudioManager.Instance.PlaySFX(_tickingSfx);
            }
        }
        else if(_currentTime <= 0f)
        {
            TimesUp();
        }
    }

    public void AddTime(float time)
    {
        _moreTimeText.text = time.ToString("+0");
        _moreTimeText.GetComponent<Animator>().SetTrigger("AddTime");

        _currentTime = Mathf.Min((_currentTime+time), _maxTime);
        _timeText.text = _currentTime.ToString("0");

        if (_tickingTimeStarted && _currentTime > 10f)
        {
            _tickingTimeStarted = false;
            _timeText.GetComponent<Animator>().SetBool("ticking", false);
            AudioManager.Instance.StopSFX(_tickingSfx);
        }
    }

    private void GameStateChanged(GameState gameState)
    {
        _timeRunning = gameState == GameState.InGame;
    }

    private void TimesUp()
    {
        _timeRunning = false;

        _timeText.GetComponent<Animator>().SetBool("ticking", false);
        _timeText.text = "0";

        OnTimesUp?.Invoke();
    }
}
