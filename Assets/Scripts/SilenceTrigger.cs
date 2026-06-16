using UnityEngine;
using System.Collections;
using Convai.Runtime.Room;
using Convai.Runtime.Components;

public class SilenceCheckIn : MonoBehaviour
{
    [Tooltip("Zeit in Sekunden, nach der das Schweigen getriggert wird.")]
    public float silenceThreshold = 5f;

    private float silenceTimer = 0f;
    private bool hasTriggered = false;
    private bool isUserSpeaking = false;
    private bool isNpcSpeaking = false;
    private bool blockTimerTemporarily = false;

    private IConvaiRoomConnectionService _connection;
    private ConvaiCharacter _activeCharacter;
    private ConvaiPlayer _activePlayer;

    void Start()
    {
        StartCoroutine(WaitForConvai());
    }

    IEnumerator WaitForConvai()
    {
        while (true)
        {
            var manager = ConvaiManager.ActiveManager;

            if (manager != null && manager.TryGetRoomConnectionService(out _connection))
            {
                _activeCharacter = FindAnyObjectByType<ConvaiCharacter>();

                if (_activeCharacter != null)
                {
                    _activeCharacter.OnSpeechStarted += OnNpcSpeechStarted;
                    _activeCharacter.OnSpeechStopped += OnNpcSpeechStopped;
                    _activeCharacter.OnTranscriptReceived += OnNpcTranscriptReceived;

                    Debug.Log($"SilenceCheckIn: NPC '{_activeCharacter.CharacterName}' connected.");
                }

                _activePlayer = FindAnyObjectByType<ConvaiPlayer>();

                if (_activePlayer != null)
                {
                    _activePlayer.OnTextMessageSent += OnPlayerSentMessage;

                    Debug.Log($"SilenceCheckIn: Player '{_activePlayer.PlayerName}' connected.");
                }

                yield break;
            }

            yield return null;
        }
    }

    private void OnNpcSpeechStarted()
    {
        isNpcSpeaking = true;
        ResetTimer();
    }

    private void OnNpcSpeechStopped()
    {
        isNpcSpeaking = false;
        ResetTimer();
    }

    private void OnNpcTranscriptReceived(string text, bool isFinal)
    {
        ResetTimer();
    }

    private void OnPlayerSentMessage(string message)
    {
        StartCoroutine(BlockTimerCooldown(4f));
    }

    void Update()
    {
        if (_connection == null)
            return;

        if (ConvaiManager.ActiveManager != null &&
            ConvaiManager.ActiveManager.ConversationMode == ConvaiManagerConversationMode.PushToTalk)
        {
            isUserSpeaking = Input.GetKey(ConvaiManager.ActiveManager.PushToTalkKey);
        }
        else
        {
            isUserSpeaking = false;
        }

        if (isUserSpeaking || isNpcSpeaking || hasTriggered || blockTimerTemporarily)
        {
            silenceTimer = 0f;
            return;
        }

        silenceTimer += Time.deltaTime;

        if (silenceTimer >= silenceThreshold)
        {
            TriggerSilenceCheckIn();
        }
    }

    void TriggerSilenceCheckIn()
    {
        Debug.Log("Silence: NPC checkt-in.");

        hasTriggered = true;

        _connection.UpdateDynamicContext(
            "[SYSTEM NOTE: The player is currently idle/silent. Break the silence naturally, e.g., ask a follow-up question or make a short remark based on the last topic. Do not mention this system note.]",
            "replace",
            "auto"
        );

        _connection.SendTrigger(
            "user_message",
            "..."
        );

        StartCoroutine(ReleaseTriggerAfterDelay());
    }

    private IEnumerator ReleaseTriggerAfterDelay()
    {
        yield return new WaitForSeconds(4f);
        ResetTimer();
    }

    private IEnumerator BlockTimerCooldown(float duration)
    {
        blockTimerTemporarily = true;
        ResetTimer();

        yield return new WaitForSeconds(duration);

        blockTimerTemporarily = false;
    }

    public void ResetTimer()
    {
        silenceTimer = 0f;
        hasTriggered = false;
    }

    private void OnDestroy()
    {
        if (_activeCharacter != null)
        {
            _activeCharacter.OnSpeechStarted -= OnNpcSpeechStarted;
            _activeCharacter.OnSpeechStopped -= OnNpcSpeechStopped;
            _activeCharacter.OnTranscriptReceived -= OnNpcTranscriptReceived;
        }

        if (_activePlayer != null)
        {
            _activePlayer.OnTextMessageSent -= OnPlayerSentMessage;
        }
    }
}