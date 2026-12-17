// Will be used when adding TryParse with invariant culture
using System;
using System.Globalization;
using Unity.VisualScripting;
using UnityEngine;

public class SerialHandler : MonoBehaviour
{
    private SafeSerial _serial;

    // Common default serial device on a Windows machine
    [SerializeField] private string serialPort;
    [SerializeField][Min(0)] private int baudrate;
    private const float OpenAttemptDelay = 5;
    private float _lastOpenAttemptTime = -OpenAttemptDelay;

    [SerializeField] private CameraManager cameraManager;
    [SerializeField] private float cameraSpeed;

    void Start()
    {
        _serial = new SafeSerial(serialPort, baudrate);
        // Guarantee that the newline is common across environments.
        _serial.NewLine = "\n";
        // Once configured, the serial communication must be opened.
        // Just like a file or a socket : the OS handles the hard work.
        OpenSerial();
    }

    // Try to open the configured serial port, rate limited by OpenAttemptDelay
    // Return if we successfully opened.
    private bool OpenSerial()
    {
        // Don't try to re-connect too often
        if (Time.time < _lastOpenAttemptTime + OpenAttemptDelay) return false;
        _lastOpenAttemptTime = Time.time;

        // Allow updating the port name in the inspector while running the game.
        _serial.PortName = serialPort;
        if (!_serial.Open())
        {
            return false;
        }

        Debug.Log($"Serial opened on {serialPort}");
        return true;
    }

    void Update()
    {
        // If the port is not open and could not be opened, we have nothing to do : return early.
        if (!_serial.IsOpen && !OpenSerial()) return;

        // Prevent blocking if no message is available as we are not doing anything else
        // Alternative solutions : set a timeout, read messages in another thread, coroutines, futures...
        if (_serial.BytesToRead <= 0) return;

        string message = _serial.ReadLine();
        if (message.Length == 0) return;

        // Trim leading and trailing whitespaces makes it easier to handle different line endings.
        // Arduino uses \r\n by default with `.println()`.
        message = message.Trim();
        // Split the message on spaces, so we can read the header and possible arguments.
        var messageParts = message.Split(' ');
        var header = messageParts[0];
        var arguments = messageParts[1..];

        switch (header)
        {
            case "StartLevel":
                if (arguments.Length != 1)
                {
                    Debug.LogError($"Expected 1 argument for \"StartLevel\", got {arguments.Length}");
                    return;
                }

                int enemy_count = int.Parse(arguments[0], CultureInfo.InvariantCulture);

                LevelManager.Instance.OnNextEventIoTSelected(EventGenerator.CreateIoTEvent(enemy_count));

                break;
            /*
             * FIXME: Partie 1 Question 2.c - ajouter un `case` pour le nouvel en-tête
             * correspondant au message pour changer la vitesse des compte à rebours.
             */
            case "Move":
                if (arguments.Length != 2)
                {
                    Debug.LogError($"Expected 2 argument for \"Move\", got {arguments.Length}");
                    return;
                }

                float moveX = float.Parse(arguments[0], CultureInfo.InvariantCulture);
                float moveY = float.Parse(arguments[1], CultureInfo.InvariantCulture);
                Vector2 movement = (new Vector2(moveX, moveY)).normalized * cameraSpeed * Time.deltaTime;
                cameraManager.SetCameraMouvement(movement);
                break;
            default:
                Debug.Log($"Unknown message: {message}");
                break;
        }
    }

    public void SetLed(bool newState)
    {
        _serial.WriteLine(newState ? "LED ON" : "LED OFF");
    }

    public void SetLedInfo(int nbEnnemyLeft)
    {
        _serial.WriteLine("ENEMIES_LEFT " + nbEnnemyLeft.ToString());
    }

    public void SetLevelFinished()
    {
        _serial.WriteLine("WAVE_OVER");
    }

    private void OnDestroy()
    {
        _serial.Close();
    }
}
