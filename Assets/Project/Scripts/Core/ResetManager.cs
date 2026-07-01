using UnityEngine;
using System.IO;

// Garante que este script corre antes de todos os outros (incluindo o SaveManager)
[DefaultExecutionOrder(-100)]
public class ResetManager : MonoBehaviour
{
    [Header("Ferramentas de Developer")]
    [Tooltip("Ao ativar o jogo vai apagar o Save e o PlayerPrefs no arranque.")]
    [SerializeField] private bool hardResetOnPlay = false;

    private const string SAVE_FILE_NAME = "ecoclicker_save.json";

    private void Awake()
    {
        if (hardResetOnPlay)
        {
            ExecuteHardReset();
            
            // Desliga automaticamente para não apagares o save sem querer da próxima vez que deres Play
            hardResetOnPlay = false;
        }
    }

    // Este atributo cria um botão no menu de clique-direito do componente no Unity
    [ContextMenu("Fazer Hard Reset Agora (Limpar Tudo)")]
    public void ExecuteHardReset()
    {
        // 1. Limpar PlayerPrefs (Tutorial, Nome, Settings, etc.)
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        // 2. Apagar ficheiro JSON (Economia, Itens, Missões)
        string savePath = Path.Combine(Application.persistentDataPath, SAVE_FILE_NAME);
        if (File.Exists(savePath))
        {
            File.Delete(savePath);
            Debug.Log($"[ResetManager] Ficheiro de save apagado: {savePath}");
        }
        else
        {
            Debug.Log("[ResetManager] Nenhum ficheiro de save encontrado para apagar.");
        }

        Debug.Log("[ResetManager] INICIO COM HARD RESET!");
    }
}