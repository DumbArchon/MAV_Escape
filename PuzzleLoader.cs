using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PuzzleLoader : MonoBehaviour
{

    [Header("Scene Ref")]
    public bool useBuildIndex = true; 
    public int puzzleSceneIndex = -1;       // Build Settings의 번호
    public string puzzleSceneName = "";      // 이름

    [Header("Anchor & Pose")]
    public Transform puzzleAnchor;
    public bool parentUnderAnchor = false;
    public Vector3 localOffset = Vector3.zero;
    public Vector3 localEuler = Vector3.zero;
    public Vector3 localScale = Vector3.one;
    public float uniformScale = 1f;

    Scene _puzzleScene;
    GameObject _puzzleRoot;
    bool _open;
    bool _rootMovedOut;

    public static PuzzleLoader Instance { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    public void ShowPuzzle()
    {
        if (_open) return;
        StartCoroutine(CoShow());
    }

    public void ClosePuzzle()
    {
        if (!_open) return;
        StartCoroutine(CoClose());
    }

    public void OnExternalPuzzleExit()
    {
        _open = false;
        _puzzleScene = default;
        _puzzleRoot = null;
        _rootMovedOut = false;
    }

    IEnumerator CoShow()
    {

        _puzzleScene = SceneManager.GetSceneByBuildIndex(puzzleSceneIndex);
        if (_puzzleScene == null) _puzzleScene = SceneManager.GetSceneByName(puzzleSceneName);

        if (!_puzzleScene.IsValid() || !_puzzleScene.isLoaded)
        {
            var ao = SceneManager.LoadSceneAsync(puzzleSceneIndex, LoadSceneMode.Additive);
            while (!ao.isDone) yield return null;

            _puzzleScene = SceneManager.GetSceneByBuildIndex(puzzleSceneIndex);
        }

        var roots = _puzzleScene.GetRootGameObjects();
        _puzzleRoot = roots.FirstOrDefault(go => go.name == "PuzzleRoot") ?? roots.FirstOrDefault();

        if (_puzzleRoot == null)
        {
            Debug.LogError("[PuzzleLoader] 퍼즐 루트를 찾을 수 없습니다.");
            yield break;
        }

        // 배치 적용
        _rootMovedOut = false;
        ApplyPose();

        _open = true;
    }

    IEnumerator CoClose()
    {
        if (_rootMovedOut && _puzzleRoot != null)
        {
            Destroy(_puzzleRoot);
            _puzzleRoot = null;
        }

        if (_puzzleScene.IsValid() && _puzzleScene.isLoaded)
        {
            var ao = SceneManager.UnloadSceneAsync(_puzzleScene);
            while (ao != null && !ao.isDone) yield return null;
        }

        _puzzleScene = default;
        _puzzleRoot = null;
        _open = false;
        _rootMovedOut = false;
    }
    void ApplyPose()
    {
        var t = _puzzleRoot.transform;

        var finalLocalScale = new Vector3(
            localScale.x * uniformScale,
            localScale.y * uniformScale,
            localScale.z * uniformScale
        );

        if (puzzleAnchor == null)
        {
            t.position = localOffset;
            t.rotation = Quaternion.Euler(localEuler);
            t.localScale = finalLocalScale;
            return;
        }

        if (parentUnderAnchor)
        {
            t.SetParent(puzzleAnchor, worldPositionStays: false);
            t.localPosition = localOffset;
            t.localRotation = Quaternion.Euler(localEuler);
            t.localScale = finalLocalScale;
            _rootMovedOut = (t.gameObject.scene != _puzzleScene);
        }
        else
        {
            t.position = puzzleAnchor.TransformPoint(localOffset);
            t.rotation = puzzleAnchor.rotation * Quaternion.Euler(localEuler);
            t.localScale = finalLocalScale;
        }
    }

}
