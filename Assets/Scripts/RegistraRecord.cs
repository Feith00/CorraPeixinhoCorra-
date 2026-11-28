
using UnityEngine;

public class RegistrarRecorde : MonoBehaviour
{
    private PlayerScript player;
    private RecordManager leaderboard;

    private bool jaRegistrou = false;

    private void Awake()
    {
       player = GetComponentInParent<PlayerScript>();
    }

    public void RegistrarPontuacaoFinal()
    {
        if (jaRegistrou)
            return;

        if (player == null || player.minhaPontuacaoUI == null)
        {
            Debug.LogWarning("Pontuação do jogador não encontrada.");
            return;
        }

       // Procura mesmo se o objeto estiver desativado na cena
        leaderboard = FindFirstObjectByType<RecordManager>(FindObjectsInactive.Include);

        // Se não existir nenhum RecordManager na cena da partida, cria um na hora para salvar o arquivo
        if (leaderboard == null)
        {
            GameObject obj = new GameObject("RecordManager_Temp");
            leaderboard = obj.AddComponent<RecordManager>();
        }

        // Recupera o nome salvo antes da partida
        string nome = PlayerPrefs.GetString("NomeJogador", "JOGADOR");

        int pontuacao = player.minhaPontuacaoUI.PontuacaoTotal;

        leaderboard.AdicionarResultado(nome, pontuacao);

        jaRegistrou = true;

        Debug.Log("Recorde registrado: " + nome + " - " + pontuacao);
    }
}