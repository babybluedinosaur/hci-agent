using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Convai.Domain.DomainEvents.Session;
using Convai.Domain.DomainEvents.Transcript;
using Convai.Domain.DomainEvents.Participant;
using Convai.Runtime.Components;
using Convai.Runtime.Facades;
using Convai.Domain.DomainEvents.Runtime;

public class ConvaiUnifiedStatusIndicator : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Image statusIndicator;
    [SerializeField] private TMP_Text statusText;

    [Header("Colors")]
    [SerializeField] private Color listeningColor = Color.cyan;
    [SerializeField] private Color thinkingColor  = Color.yellow;
    [SerializeField] private Color speakingColor  = Color.green;
    [SerializeField] private Color bufferingColor = new Color(1f, 0.5f, 0f);
    [SerializeField] private Color errorColor     = Color.red;

    [Header("Messages")]
    [SerializeField] private string listeningMsg = "Hört zu";
    [SerializeField] private string thinkingMsg  = "Denkt nach...";
    [SerializeField] private string speakingMsg  = "Spricht";
    [SerializeField] private string bufferingMsg = "Lädt...";
    [SerializeField] private string errorMsg     = "Fehler";

    private ConvaiEvents _events;
    private SessionState _sessionState = SessionState.Disconnected;
    private bool _isAISpeaking = false;
    private bool _isThinking   = false;

    private void Start()
    {
        Invoke(nameof(TrySubscribe), 1f);
        SetUI(bufferingMsg, bufferingColor);
    }

    private void TrySubscribe()
    {
        var manager = ConvaiManager.ActiveManager;
        if (manager == null) return;

        try { _events = manager.Events; }
        catch { return; }

        _events.OnSessionStateChanged          += OnSessionStateChanged;
        _events.OnConnected                    += OnConnected;
        _events.OnDisconnected                 += OnDisconnected;

        _events.OnCharacterSpeechStateChanged  += OnCharacterSpeech;
        _events.OnCharacterTurnCompleted       += OnCharacterTurnCompleted;
        _events.OnCharacterTranscriptReceived  += OnCharacterTranscript;

        _events.OnFinalUserTranscriptionReceived += OnFinalUserTranscription;
        _events.OnPlayerTranscriptReceived      += OnPlayerTranscript;
        _events.OnPlayerSpeakingStateChanged    += OnPlayerSpeaking;

        _events.OnVadSttStateChanged           += OnVadSttState;

        Refresh();
    }


    private void OnSessionStateChanged(SessionStateChanged e)
    {
        _sessionState = e.NewState;
        if (e.NewState == SessionState.Connected)
        {
            _isAISpeaking = false;
            _isThinking   = false;
        }
        Refresh();
    }

    private void OnConnected()
    {
        _sessionState = SessionState.Connected;
        _isAISpeaking = false;
        _isThinking   = false;
        Refresh();
    }

    private void OnDisconnected()
    {
        _sessionState = SessionState.Disconnected;
        _isAISpeaking = false;
        _isThinking   = false;
        Refresh();
    }

    private void OnCharacterSpeech(CharacterSpeechStateChanged e)
    {
        _isAISpeaking = e.IsSpeaking;
        if (e.IsSpeaking) _isThinking = false;
        Refresh();
    }

    private void OnCharacterTurnCompleted(CharacterTurnCompleted e)
    {
        _isAISpeaking = false;
        _isThinking   = false;
        Refresh();
    }

    private void OnCharacterTranscript(CharacterTranscriptReceived e)
    {
        _isAISpeaking = true;
        _isThinking   = false;
        Refresh();
    }

    private void OnFinalUserTranscription(FinalUserTranscriptionReceived e)
    {
        _isThinking   = true;
        _isAISpeaking = false;
        Refresh();
    }

    private void OnPlayerTranscript(PlayerTranscriptReceived e)
    {
        if (e.IsFinal)
        {
            _isThinking   = true;
            _isAISpeaking = false;
        }
        Refresh();
    }

    private void OnPlayerSpeaking(PlayerSpeakingStateChanged e)
    {
        if (e.IsSpeaking)
        {
            _isThinking   = false;
            _isAISpeaking = false;
        }
        Refresh();
    }

    private void OnVadSttState(VadSttStateChanged e)
    {
        // Wenn STT aktiv = AI verarbeitet/denkt
        _isThinking   = e.IsActive == false;
        _isAISpeaking = false;
        Refresh();
    }

    private void Refresh()
    {
        if (_sessionState == SessionState.Error)
        { SetUI(errorMsg, errorColor); return; }

        if (_sessionState == SessionState.Connecting ||
            _sessionState == SessionState.Reconnecting ||
            _sessionState == SessionState.Disconnected)
        { SetUI(bufferingMsg, bufferingColor); return; }

        if (_isAISpeaking)
        { SetUI(speakingMsg, speakingColor); return; }

        if (_isThinking)
        { SetUI(thinkingMsg, thinkingColor); return; }

        if (_sessionState == SessionState.Connected)
        { SetUI(listeningMsg, listeningColor); return; }

        SetUI(bufferingMsg, bufferingColor);
    }

    private void SetUI(string msg, Color col)
    {
        if (statusText      != null) statusText.text     = msg;
        if (statusIndicator != null) statusIndicator.color = col;
    }

    private void OnDestroy()
    {
        if (_events == null) return;
        _events.OnSessionStateChanged           -= OnSessionStateChanged;
        _events.OnConnected                     -= OnConnected;
        _events.OnDisconnected                  -= OnDisconnected;
        _events.OnCharacterSpeechStateChanged   -= OnCharacterSpeech;
        _events.OnCharacterTurnCompleted        -= OnCharacterTurnCompleted;
        _events.OnCharacterTranscriptReceived   -= OnCharacterTranscript;
        _events.OnFinalUserTranscriptionReceived -= OnFinalUserTranscription;
        _events.OnPlayerTranscriptReceived      -= OnPlayerTranscript;
        _events.OnPlayerSpeakingStateChanged    -= OnPlayerSpeaking;
        _events.OnVadSttStateChanged            -= OnVadSttState;
    }
}