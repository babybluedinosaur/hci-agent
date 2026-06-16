using UnityEngine;
using System.Collections;
using Convai.Runtime.Room;
using Convai.Runtime.Components;

public class ConvaiLetterInjector : MonoBehaviour
{
    [TextArea(3, 10)]
    public string message = "Hello, this is a test letter.";
    public bool isActive = true;

    private IConvaiRoomConnectionService _connection;

    IEnumerator Start()
    {
        yield return WaitForConvaiFullyReady();

        yield return new WaitForSeconds(2f);

        SendMessageToConvai();
    }

    IEnumerator WaitForConvaiFullyReady()
    {
        float timeout = Time.realtimeSinceStartup + 30f;

        while (Time.realtimeSinceStartup < timeout)
        {
            var manager = ConvaiManager.ActiveManager;

            if (manager != null &&
                manager.TryGetRoomConnectionService(out _connection))
            {
                if (_connection != null && _connection.IsConnected)
                {
                    yield break;
                }
            }

            yield return null;
        }

        Debug.LogError("Convai: Room not ready after timeout.");
    }

    void SendMessageToConvai()
    {
        if (_connection == null)
        {
            Debug.LogError("Convai: No connection.");
            return;
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            Debug.LogWarning("Convai: Message empty.");
            return;
        }

        bool sent = _connection.UpdateDynamicContext(
            message,
            "replace",
            isActive ? "true" : "false"
        );

        Debug.Log("Convai Sent = " + sent);

        if (!sent)
        {
            Debug.LogWarning("Convai: Send failed even though connected.");
        }
    }
}