using System;
using System.IO;
using UnityEngine;

public static class SetCOMPort
{
    private const string COM_PORT_SETTING_FILE = "COMPort.txt"; // 設定ファイル名

    public static string selectedCOMPortName = "COM5"; // デフォルト値
    public static string selectedCOMPortDetail;
    public static int selectedCOMPortBitrate = 115200;

    public static void LoadCOMPortSetting()
    {
        // ビルド版では、通常はexeが置かれているフォルダーを指す
        string filePath = Path.Combine(
            Directory.GetParent(Application.dataPath).FullName,
            COM_PORT_SETTING_FILE
        );

#if UNITY_EDITOR
        // Unityエディター上で実行する場合は、
        // プロジェクトフォルダー直下のCOMPort.txtを読む
        filePath = Path.Combine(
            Directory.GetParent(Application.dataPath).FullName,
            COM_PORT_SETTING_FILE
        );
#endif

        if (!File.Exists(filePath))
        {
            Debug.LogWarning(
                $"COMポート設定ファイルがありません。既定値を使用します: " +
                $"{selectedCOMPortName}\n{filePath}"
            );
            return;
        }

        try
        {
            string portName = File.ReadAllText(filePath).Trim();

            if (string.IsNullOrWhiteSpace(portName))
            {
                Debug.LogWarning(
                    $"COMPort.txtが空です。既定値を使用します: " +
                    $"{selectedCOMPortName}"
                );
                return;
            }

            selectedCOMPortName = NormalizeCOMPortName(portName);

            Debug.Log(
                $"COMポート設定を読み込みました: {selectedCOMPortName}"
            );
        }
        catch (Exception e)
        {
            Debug.LogWarning(
                $"COMポート設定の読み込みに失敗しました。"
                + $"既定値を使用します: {selectedCOMPortName}\n"
                + e.Message
            );
        }
    }

    private static string NormalizeCOMPortName(string portName)
    {
        portName = portName.Trim();

        if (portName.StartsWith(@"\\.\"))
            return portName;

        if (portName.StartsWith("COM", StringComparison.OrdinalIgnoreCase))
            return @"\\.\" + portName;

        return portName;
    }
}