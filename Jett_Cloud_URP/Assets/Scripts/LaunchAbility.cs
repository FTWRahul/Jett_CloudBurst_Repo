using UnityEngine;

[RequireComponent(typeof(InputHandler))]
public class LaunchAbility : MonoBehaviour
{
    private InputHandler _inputHandler;
    private Camera _fpsCam;

    [SerializeField] private GameObject launchablePrefab;
    [SerializeField] private Transform spawnPosition;
    [SerializeField] private float launchForce;

    private ILaunchable _current;

    private void Awake()
    {
        _inputHandler = GetComponent<InputHandler>();
        _fpsCam = GetComponentInChildren<Camera>();
        _inputHandler.abilityDelegate += HandleAbility;
    }

    private void HandleAbility(bool pressed, bool held, bool released)
    {
        if (pressed) StartAbility();
        if (held) ContinueAbility();
        if (released) ReleaseAbility();
    }

    private void StartAbility()
    {
        if (_current != null) return;

        _current = Instantiate(launchablePrefab, spawnPosition.position, Quaternion.identity)
            .GetComponent<ILaunchable>();
        _current.Launch(_fpsCam.transform.forward.normalized, launchForce);
        _current.Ended += Reset;
    }

    private void ContinueAbility()
    {
        _current?.Launch(_fpsCam.transform.forward.normalized, launchForce);
    }

    private void ReleaseAbility()
    {
        _current?.SetGravity(true);
    }

    private void Reset()
    {
        if (_current == null) return;
        _current.Ended -= Reset;
        _current = null;
    }
}

