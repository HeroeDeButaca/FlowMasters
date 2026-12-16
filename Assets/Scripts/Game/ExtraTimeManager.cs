using UnityEngine;
using UnityEngine.UI;

public class ExtraTimeManager : MonoBehaviour
{
    [SerializeField] private Image _timeSquares;
    [SerializeField] private int _remainingTimeSquares = 10;
    [SerializeField] private GameObject[] _extraTimeTexts;

    private bool _timeRunning = false;
    public float MaxTime;
    private float _elapsedTime = 0f;

    [SerializeField] private TimeManager _timeManager;

    void OnEnable()
    {
        GameController.Instance.OnGameStateChanged += GameStateChanged;
        GameController.Instance.OnReset.AddListener(RestartBar);
    }

    void OnDisable()
    {
        GameController.Instance.OnGameStateChanged -= GameStateChanged;
        GameController.Instance.OnReset.RemoveListener(RestartBar);
    }

    public void Init(bool initScript)
    {
        if (!initScript)
        {
            _timeSquares.transform.parent.gameObject.SetActive(false);
            this.enabled = false;
        }
    }

    void Update()
    {
        if (!_timeRunning || _elapsedTime >= MaxTime)
            return;

        _elapsedTime += Time.deltaTime;
        float barPercentage = Mathf.Floor((_elapsedTime / MaxTime) * 10f) / 10f;
        _timeSquares.fillAmount = Mathf.Clamp01((1f - barPercentage));
        _remainingTimeSquares = Mathf.RoundToInt(_timeSquares.fillAmount * 10f);

        if (_extraTimeTexts[0].activeSelf && _remainingTimeSquares <= 7)
            _extraTimeTexts[0].SetActive(false);
        else if (_extraTimeTexts[1].activeSelf && _remainingTimeSquares <= 4)
            _extraTimeTexts[1].SetActive(false);
        else if (_extraTimeTexts[2] && _remainingTimeSquares <= 0)
            _extraTimeTexts[2].SetActive(false);
    }

    private void GameStateChanged(GameState gameState)
    {
        _timeRunning = gameState == GameState.InGame;
    }

    private void RestartBar()
    {
        if (_remainingTimeSquares >= 8)
            _timeManager.AddTime(3);
        else if (_remainingTimeSquares <= 7 && _remainingTimeSquares >= 5)
            _timeManager.AddTime(2);
        else if (_remainingTimeSquares <= 4 && _remainingTimeSquares >= 1)
            _timeManager.AddTime(1);

        foreach (GameObject go in _extraTimeTexts)
            go.SetActive(true);

        _elapsedTime = 0f;
        _remainingTimeSquares = 10;
    }
}
