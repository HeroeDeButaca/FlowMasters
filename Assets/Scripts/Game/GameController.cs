using UnityEngine;
using UnityEngine.Events;
using TMPro;

public enum GameState { LoadingMap, InGame, Finished }

public class GameController : MonoBehaviour
{
    private GameState _gameState = GameState.LoadingMap;

    public event System.Action<GameState> OnGameStateChanged;
    public GameState CurrentGameState
    {
        get => _gameState;
        set
        {
            if (_gameState == value)
                return;

            _gameState = value;

            OnGameStateChanged?.Invoke(_gameState);
        }
    }

    [SerializeField]
    private TimeManager _timeManager;

    [SerializeField]
    private ExtraTimeManager _extraTimeManager;

    private int _maxNodes;

    private int _completedBoards;
    [SerializeField]
    private TMP_Text _completedBoardsText;

    public UnityEvent OnReset;

    [SerializeField]
    private AudioClip[] _bgmMusics;

    [SerializeField]
    private CanvasGroup _leaveGamePanel;

    public static GameController Instance;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        NodesGenerator.Instance.OnBoardReady.AddListener(delegate
        {
            CurrentGameState = GameState.InGame;
        });

        _leaveGamePanel.SetVisible(false);
        TouchDetector.Instance.OnTableFilled.AddListener(TableFilled);
        _timeManager.OnTimesUp.AddListener(OnTimesUp);

        SetGame();

        SetMusic();
    }

    private void SetGame()
    {
        CompetitiveMode mode = PlayerData.Instance.SelectedMode;
        int width = mode.TableWidth;
        int height = mode.TableHeight;
        _maxNodes = mode.NodesPerBoard;

        _timeManager.Init(mode.TotalTime);
        _extraTimeManager.Init(mode.HasExtraTime);

        BoardGenerator.Instance.GenerateBoard(width, height, _maxNodes);
    }

    private void OnTimesUp()
    {
        AntiCheat.Instance.CreateCheckpoint(CheckpointType.GameFinished);
        TouchDetector.Instance.CanTouch = false;
        CurrentGameState = GameState.Finished;
        _leaveGamePanel.SetVisible(false);
        TimesOutManager.Instance.ShowPanel(_completedBoards);
    }

    private void TableFilled()
    {
        PlayerData.Instance.UserData.BoardsCompleted++;
        CurrentGameState = GameState.LoadingMap;
        _completedBoards++;
        OnReset?.Invoke();
        _completedBoardsText.text = _completedBoards.ToString("0");

        NodesGenerator.Instance.CreateCorrectBoard(_maxNodes);
    }

    private void SetMusic()
    {
        int randMusic = Random.Range(0, _bgmMusics.Length);
        AudioManager.Instance.PlayBGM(_bgmMusics[randMusic], true);
    }

    public void ReturnToMenu()
    {
        Destroy(PlayerData.Instance.gameObject);
        AudioManager.Instance.StopAllSFX();
        AudioManager.Instance.StopBGM();
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

    public int GetBoardsCompleted()
    {
        return _completedBoards;
    }
}
