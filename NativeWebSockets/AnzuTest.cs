using UnityEngine;
using NativeWebSocket;
using System;
using System.Text;

public class ConnectionManager : MonoBehaviour
{
    private WebSocket _websocket;
    [SerializeField] private Camera mainCamera;

    private async void Start()
    {
        _websocket = new WebSocket("ws://localhost:8080");

        _websocket.OnOpen += () => Debug.Log("<color=green>CONNECTION: Established!</color>");
        _websocket.OnError += (e) => Debug.LogError($"CONNECTION ERROR: {e}");
        _websocket.OnClose += (e) => Debug.Log("CONNECTION: Closed");

        _websocket.OnMessage += (bytes) =>
        {
            string message = Encoding.UTF8.GetString(bytes);
            var response = JsonUtility.FromJson<ServerResponse>(message);

            if (response != null && response.type == "HANDSHAKE_SUCCESS")
            {
                mainCamera.backgroundColor = new Color(response.data.color.r, response.data.color.g, response.data.color.b);
                Debug.Log("Action: Camera color updated!");
            }
        };

        await _websocket.Connect();
    }

    private void Update()
    {
#if !UNITY_WEBGL || UNITY_EDITOR
        _websocket?.DispatchMessageQueue();
#endif
    }

    private async void OnApplicationQuit()
    {
        if (_websocket != null) await _websocket.Close();
    }
}

[Serializable]
public class ColorData { public float r; public float g; public float b; }
[Serializable]
public class ResponseData { public ColorData color; public string displayText; }
[Serializable]
public class ServerResponse { public string type; public ResponseData data; }