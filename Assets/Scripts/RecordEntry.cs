using System;

[System.Serializable]
public class RecordEntry
{
    public string nome;
    public int pontuacao;

    public RecordEntry(string nome, int pontuacao)
    {
        this.nome = nome;
        this.pontuacao = pontuacao;
    }
}
