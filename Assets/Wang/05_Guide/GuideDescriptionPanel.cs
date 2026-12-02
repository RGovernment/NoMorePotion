using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;

[DisallowMultipleComponent]
public sealed class GuideDescriptionPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private SOEventText soEventText;

    private CancellationTokenSource revealCancellation;
    private InputAction nextTextAction;
    private LocalizedString activeTranslation;
    private AsyncOperationHandle<LocalizedStringDatabase.TableEntryResult> translationLoad;
    private int textIndex;
    private int characterCount;
    private bool isShowing;
    private bool isLineReady;

    public event Action Completed;

    private void Awake()
    {
        nextTextAction = new InputAction("NextGuideText", InputActionType.Button, "<Keyboard>/enter");
        nextTextAction.AddBinding("<Keyboard>/numpadEnter");
        nextTextAction.performed += OnNextText;
    }

    public void Show(SOEventText text, int lineIndex = 0, bool waitForInput = true)
    {
        Stop();
        soEventText = text;
        textIndex = lineIndex;
        isShowing = true;
        gameObject.SetActive(true);
       
        if (waitForInput)
            nextTextAction.Enable();
        else
            nextTextAction.Disable();
        ShowText();
    }

    private void ShowText()
    {
        UnbindTranslation();
        if (textIndex >= soEventText.Texts.Count)
        {
            Stop();
            Completed?.Invoke();
            return;
        }

        SOEventText.EventText line = soEventText.Texts[textIndex];
        if (line.localizedText == null || line.localizedText.IsEmpty)
        {
            SetLineText(line.text);
            return;
        }

        activeTranslation = line.localizedText;
        descriptionText.SetText(string.Empty);
        activeTranslation.StringChanged += SetLineText;
        if (isLineReady)
            return;

        translationLoad = activeTranslation.CurrentLoadingOperationHandle;
        if (translationLoad.IsValid())
            translationLoad.Completed += OnTranslationLoadCompleted;
        else
            SetLineText(line.text);
    }

    private void OnTranslationLoadCompleted(AsyncOperationHandle<LocalizedStringDatabase.TableEntryResult> operation)
    {
        if (!isLineReady && operation.Status == AsyncOperationStatus.Failed)
            SetLineText(null);
    }

    private void SetLineText(string value)
    {
        CancelReveal();
        SOEventText.EventText line = soEventText.Texts[textIndex];
        descriptionText.SetText(string.IsNullOrEmpty(value) ? line.text : value);
        descriptionText.maxVisibleCharacters = int.MaxValue;
        descriptionText.ForceMeshUpdate();
        characterCount = descriptionText.textInfo.characterCount;
        isLineReady = true;
        if (line.speed <= 0f)
            return;

        descriptionText.maxVisibleCharacters = 0;
        revealCancellation = new CancellationTokenSource();
        Reveal(line.speed, revealCancellation.Token).Forget();
    }

    private async UniTask Reveal(float speed, CancellationToken token)
    {
        while (descriptionText.maxVisibleCharacters < characterCount)
        {
            bool canceled = await UniTask.Delay(TimeSpan.FromSeconds(speed),
                ignoreTimeScale: true, cancellationToken: token).SuppressCancellationThrow();
            if (canceled)
                return;

            descriptionText.maxVisibleCharacters++;
        }
    }

    private void OnNextText(InputAction.CallbackContext context)
    {
        if (!isShowing || !isLineReady)
            return;

        CancelReveal();
        if (descriptionText.maxVisibleCharacters < characterCount)
        {
            descriptionText.maxVisibleCharacters = characterCount;
            return;
        }

        textIndex++;
        ShowText();
    }

    public void Stop()
    {
        CancelReveal();
        UnbindTranslation();
        if (!isShowing)
            return;

        isShowing = false;
        nextTextAction.Disable();
        gameObject.SetActive(false);
    }

    private void UnbindTranslation()
    {
        if (translationLoad.IsValid())
            translationLoad.Completed -= OnTranslationLoadCompleted;
        translationLoad = default;
        if (activeTranslation != null)
            activeTranslation.StringChanged -= SetLineText;
        activeTranslation = null;
        isLineReady = false;
    }

    private void CancelReveal()
    {
        revealCancellation?.Cancel();
        revealCancellation?.Dispose();
        revealCancellation = null;
    }

    private void OnDisable() => Stop();

    private void OnDestroy()
    {
        nextTextAction.performed -= OnNextText;
        nextTextAction.Dispose();
    }
}
